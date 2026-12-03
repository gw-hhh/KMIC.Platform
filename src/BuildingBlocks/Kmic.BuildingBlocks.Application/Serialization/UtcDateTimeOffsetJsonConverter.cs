using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kmic.BuildingBlocks.Application.Serialization;

// 统一输出为 UTC，反序列化输入须包含时区偏移
internal sealed class UtcDateTimeOffsetJsonConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // TryGetDateTimeOffset 会把无时区偏移的字符串静默补全为服务器本地时区
        // 联合检查 TryGetDateTime 的 Kind，可显式拦截缺失偏移量的输入
        if (reader.TokenType != JsonTokenType.String
            || !reader.TryGetDateTimeOffset(out var value)
            || !reader.TryGetDateTime(out var dateTime)
            || dateTime.Kind == DateTimeKind.Unspecified)
        {
            throw new JsonException("时间须为带时区偏移的 ISO 8601 格式，如 2026-11-04T08:30:00Z。");
        }

        return value.ToUniversalTime();
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        // DateTimeOffset 直接写入会带 +00:00 后缀，转为 UtcDateTime 后统一输出标准 Z 结尾
        writer.WriteStringValue(value.UtcDateTime);
    }
}
