namespace Kmic.Files.Application;

/// <summary>生成对象存储键，基于文件 ID 与时间，不用原始文件名防路径穿越</summary>
public interface IStorageKeyFactory
{
    string KeyFor(Guid fileId, DateTimeOffset at);
}
