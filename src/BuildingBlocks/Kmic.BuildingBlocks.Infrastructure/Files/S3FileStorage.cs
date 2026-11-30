using System.Net;
using System.Runtime.CompilerServices;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace Kmic.BuildingBlocks.Infrastructure.Files;

/// <summary>S3 兼容对象存储，生产环境对接阿里云 OSS，开发与测试环境对接 MinIO</summary>
public sealed class S3FileStorage : IFileStorage, IDisposable
{
    private readonly AmazonS3Client _client;
    private readonly string _bucket;
    private readonly int _partSize;
    private readonly TimeProvider _time;
    private readonly bool _plainHttp;

    public S3FileStorage(S3FileStorageOptions options, TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(time);

        _bucket = options.Bucket;
        _partSize = options.PartSizeBytes;
        _time = time;
        _plainHttp = options.ServiceUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
        _client = new AmazonS3Client(
            new BasicAWSCredentials(options.AccessKeyId, options.SecretAccessKey),
            new AmazonS3Config
            {
                ServiceURL = options.ServiceUrl,
                AuthenticationRegion = options.Region,
                ForcePathStyle = options.ForcePathStyle,
                UseHttp = _plainHttp,
                // 仅在接口明确要求时计算或校验请求摘要，兼容 MinIO 与阿里云 OSS 的 S3 协议实现
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
            });
    }

    public async Task<StoredObject> WriteAsync(string key, Stream content, string contentType, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(content);

        // 预读一片以探测流长度：不足单片大小直接单次上传，否则进入分段上传
        var first = new byte[_partSize];
        var firstLength = await ReadFullAsync(content, first, ct);
        if (firstLength < _partSize)
        {
            using var whole = new MemoryStream(first, 0, firstLength, writable: false);
            var put = await _client.PutObjectAsync(new PutObjectRequest { BucketName = _bucket, Key = key, InputStream = whole, ContentType = contentType }, ct);
            return new StoredObject(key, NullIfEmpty(put.VersionId));
        }

        return await WriteMultipartAsync(key, content, contentType, first, ct);
    }

    public async Task<Stream> OpenReadAsync(string key, CancellationToken ct)
    {
        try
        {
            var response = await _client.GetObjectAsync(_bucket, key, ct);
            return new ResponseStream(response);
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            throw new FileNotFoundException($"存储中不存在对象 {key}。", key, exception);
        }
    }

    public async Task DeleteAsync(string key, CancellationToken ct) =>
        await _client.DeleteObjectAsync(_bucket, key, ct);

    public async Task<bool> ExistsAsync(string key, string? versionId, CancellationToken ct)
    {
        try
        {
            await _client.GetObjectMetadataAsync(new GetObjectMetadataRequest { BucketName = _bucket, Key = key, VersionId = versionId }, ct);
            return true;
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public async Task<Uri> GetDownloadUrlAsync(string key, TimeSpan validFor, string downloadName, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(downloadName);

        var url = await _client.GetPreSignedURLAsync(new GetPreSignedUrlRequest
        {
            BucketName = _bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Protocol = _plainHttp ? Protocol.HTTP : Protocol.HTTPS,
            Expires = _time.GetUtcNow().UtcDateTime + validFor,
            ResponseHeaderOverrides = new ResponseHeaderOverrides
            {
                // 强制以附件形式下载并按 RFC 5987 编码文件名，避免浏览器直接内联渲染不可信内容
                ContentDisposition = $"attachment; filename*=UTF-8''{Uri.EscapeDataString(downloadName)}",
            },
        });
        return new Uri(url);
    }

    public async IAsyncEnumerable<string> ListAsync(string prefix, [EnumeratorCancellation] CancellationToken ct)
    {
        string? token = null;
        do
        {
            var page = await _client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _bucket, Prefix = prefix, ContinuationToken = token }, ct);
            foreach (var item in page.S3Objects ?? [])
            {
                yield return item.Key;
            }

            token = page.IsTruncated == true ? page.NextContinuationToken : null;
        }
        while (token is not null);
    }

    public void Dispose() => _client.Dispose();

    // 读满缓冲区或读到流结束，返回读到的字节数
    private static async Task<int> ReadFullAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        var total = 0;
        while (total < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(total), ct);
            if (read == 0)
            {
                break;
            }

            total += read;
        }

        return total;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private async Task<StoredObject> WriteMultipartAsync(string key, Stream content, string contentType, byte[] first, CancellationToken ct)
    {
        var initiated = await _client.InitiateMultipartUploadAsync(new InitiateMultipartUploadRequest { BucketName = _bucket, Key = key, ContentType = contentType }, ct);
        try
        {
            var parts = new List<PartETag>();
            var buffer = first;
            var length = first.Length;
            for (var number = 1; length > 0; number++)
            {
                using var part = new MemoryStream(buffer, 0, length, writable: false);
                var uploaded = await _client.UploadPartAsync(
                    new UploadPartRequest { BucketName = _bucket, Key = key, UploadId = initiated.UploadId, PartNumber = number, InputStream = part, PartSize = length },
                    ct);
                parts.Add(new PartETag(number, uploaded.ETag));

                buffer = new byte[_partSize];
                length = await ReadFullAsync(content, buffer, ct);
            }

            var completed = await _client.CompleteMultipartUploadAsync(
                new CompleteMultipartUploadRequest { BucketName = _bucket, Key = key, UploadId = initiated.UploadId, PartETags = parts },
                ct);
            return new StoredObject(key, NullIfEmpty(completed.VersionId));
        }
        catch
        {
            // 出错或取消时中止分段上传，释放未完成分片
            await _client.AbortMultipartUploadAsync(new AbortMultipartUploadRequest { BucketName = _bucket, Key = key, UploadId = initiated.UploadId }, CancellationToken.None);
            throw;
        }
    }

    // 释放读取流时同步释放 HTTP 响应，确保网络连接及时归还
    private sealed class ResponseStream(GetObjectResponse response) : Stream
    {
        private readonly Stream _inner = response.ResponseStream;

        public override bool CanRead => _inner.CanRead;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => response.ContentLength;

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => _inner.ReadAsync(buffer, cancellationToken);

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                response.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
