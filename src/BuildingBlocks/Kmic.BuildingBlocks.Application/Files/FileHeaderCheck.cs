namespace Kmic.BuildingBlocks.Application.Files;

/// <summary>基于文件头部魔数与特征字节校验文件类型</summary>
/// <remarks>传入头部切片长度不超过 <see cref="FileTypes.HeaderLength" /> 字节。</remarks>
public delegate bool FileHeaderCheck(ReadOnlySpan<byte> header);
