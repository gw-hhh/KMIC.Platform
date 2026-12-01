namespace Kmic.Operations.Application.Audit.Export;

/// <summary>审计导出结果摘要</summary>
public sealed record AuditExportSummary(long Rows, string FileName);
