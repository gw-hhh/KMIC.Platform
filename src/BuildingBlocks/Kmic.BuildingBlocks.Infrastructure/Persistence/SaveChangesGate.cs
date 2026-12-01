namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>保存入口门禁，仅在命令事务打开后允许保存</summary>
public sealed class SaveChangesGate
{
    // 使用计数支持嵌套开闸
    private int _openCount;

    internal IDisposable Open()
    {
        _openCount++;
        return new Closer(this);
    }

    internal void EnsureOpen()
    {
        if (_openCount == 0)
        {
            throw new InvalidOperationException("处理器不能自己保存，返回结果后由命令事务统一保存。");
        }
    }

    private sealed class Closer(SaveChangesGate gate) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                gate._openCount--;
            }
        }
    }
}
