using System.Threading.Channels;
using Microsoft.Extensions.Options;

namespace Kmic.BuildingBlocks.Infrastructure.SecurityEvents;

internal sealed class SecurityEventQueue
{
    private readonly Channel<SecurityEventRecord> _channel;
    private long _dropped;

    public SecurityEventQueue(IOptions<SecurityEventOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // 用 Wait 模式仅调 TryWrite，队满返回 false；DropWrite 无法感知丢弃
        _channel = Channel.CreateBounded<SecurityEventRecord>(new BoundedChannelOptions(options.Value.QueueCapacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
        });
    }

    public long Dropped => Interlocked.Read(ref _dropped);

    public ChannelReader<SecurityEventRecord> Reader => _channel.Reader;

    public bool TryWrite(SecurityEventRecord record)
    {
        if (_channel.Writer.TryWrite(record))
        {
            return true;
        }

        Interlocked.Increment(ref _dropped);
        return false;
    }
}
