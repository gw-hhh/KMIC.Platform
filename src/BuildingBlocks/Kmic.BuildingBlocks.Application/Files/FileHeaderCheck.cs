namespace Kmic.BuildingBlocks.Application.Files;

/// <summary>校验文件头特征字节，切片长度不超过 <see cref="FileTypes.HeaderLength" /></summary>
public delegate bool FileHeaderCheck(ReadOnlySpan<byte> header);
