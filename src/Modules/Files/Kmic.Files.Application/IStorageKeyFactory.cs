namespace Kmic.Files.Application;

/// <summary>生成文件对象存储键，基于文件 ID 与时间生成而不使用原始文件名以防路径穿越</summary>
public interface IStorageKeyFactory
{
    string KeyFor(Guid fileId, DateTimeOffset at);
}
