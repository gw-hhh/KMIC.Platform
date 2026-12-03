namespace Kmic.BuildingBlocks.Application.Authorization;

/// <summary>用例以外的权限点引用，如资源动作、系统设置、后台作业与上传配置</summary>
public sealed record PermissionReference(string Permission, string Source);
