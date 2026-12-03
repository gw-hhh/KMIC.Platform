namespace Kmic.BuildingBlocks.Domain.StateMachines;

/// <summary>状态流转记录</summary>
/// <param name="FromCode">原状态编码，初始创建时为 null</param>
public sealed record StateTransition(
    string StateName,
    string? FromCode,
    string ToCode,
    string ActionCode,
    string? Reason,
    int? Revision)
{
    /// <summary>初始创建时的默认动作编码</summary>
    public const string CreateActionCode = "Create";
}
