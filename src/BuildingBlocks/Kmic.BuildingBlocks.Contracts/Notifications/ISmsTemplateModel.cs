namespace Kmic.BuildingBlocks.Contracts.Notifications;

/// <summary>短信模板模型，提供短信服务商参数转换</summary>
public interface ISmsTemplateModel
{
    /// <summary>转换为短信模板参数字典</summary>
    IReadOnlyDictionary<string, string> ToSmsParameters();
}
