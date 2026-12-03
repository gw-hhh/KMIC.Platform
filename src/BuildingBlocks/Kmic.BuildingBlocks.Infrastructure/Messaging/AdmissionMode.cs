namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

internal enum AdmissionMode
{
    // 软线、硬线均拒绝
    Enforce,

    // 豁免软线，仅硬线拒绝
    ExemptFromSoftLine,

    // 豁免软线，仅在硬线时静默跳过写入而非抛异常，适用于可丢失的通知类消息
    SkipWhenSuspended,
}
