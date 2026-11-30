using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Messaging;

/// <summary>无返回值命令处理器</summary>
/// <remarks>仅负责业务流程编排，不直接执行数据库持久化或手动开启事务。</remarks>
public interface ICommandHandler<in TCommand> : Mediator.ICommandHandler<TCommand, Result>
    where TCommand : ICommand;
