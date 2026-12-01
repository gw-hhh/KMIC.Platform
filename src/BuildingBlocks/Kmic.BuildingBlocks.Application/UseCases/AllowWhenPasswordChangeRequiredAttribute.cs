namespace Kmic.BuildingBlocks.Application.UseCases;

/// <summary>允许强制改密状态下执行（如改密、登出），仅限与 [AllowAuthenticated] 叠加</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class AllowWhenPasswordChangeRequiredAttribute : Attribute;
