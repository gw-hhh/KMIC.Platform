using System.Collections.Frozen;
using FluentValidation;
using FluentValidation.Results;
using Kmic.BuildingBlocks.Domain.Errors;
using Kmic.BuildingBlocks.Domain.Results;
using Mediator;

namespace Kmic.BuildingBlocks.Application.Behaviors;

/// <summary>请求参数校验管道，聚合全部字段错误并返回统一校验失败结果</summary>
public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> validators) : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
    where TResponse : Result, IResultFactory<TResponse>
{
    // 将 FluentValidation 默认校验器名归一化为简短错误码，便于前后端统一识别错误类型；自定义规则通过 WithErrorCode 显式指定
    private static readonly FrozenDictionary<string, string> _builtInCodes = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["NotNullValidator"] = "Required",
        ["NotEmptyValidator"] = "Required",
        ["MaximumLengthValidator"] = "MaxLength",
        ["MinimumLengthValidator"] = "MinLength",
        ["LengthValidator"] = "Length",
        ["ExactLengthValidator"] = "Length",
        ["GreaterThanValidator"] = "Range",
        ["GreaterThanOrEqualValidator"] = "Range",
        ["LessThanValidator"] = "Range",
        ["LessThanOrEqualValidator"] = "Range",
        ["InclusiveBetweenValidator"] = "Range",
        ["ExclusiveBetweenValidator"] = "Range",
        ["EmailValidator"] = "Format",
        ["RegularExpressionValidator"] = "Format",
        ["EnumValidator"] = "Format",
        ["EmptyValidator"] = "MustBeEmpty",
        ["NullValidator"] = "MustBeEmpty",
        ["EqualValidator"] = "Equal",
        ["NotEqualValidator"] = "NotEqual",
        ["ScalePrecisionValidator"] = "Precision",
        ["PrecisionScaleValidator"] = "Precision",
    }.ToFrozenDictionary(StringComparer.Ordinal);

    private readonly IValidator<TMessage>[] _validators = [.. validators];

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (_validators.Length == 0)
        {
            return await next(message, cancellationToken);
        }

        // 跑完所有校验器并汇总全部失败项，方便前端一次性标出所有非法字段
        var failures = new List<ValidationFailure>();
        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(new ValidationContext<TMessage>(message), cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
        {
            return await next(message, cancellationToken);
        }

        FieldError[] fieldErrors = [.. failures.Select(f => new FieldError(ToJsonPath(f.PropertyName), ToCode(f.ErrorCode), f.ErrorMessage))];
        return TResponse.Fail(CommonErrors.ValidationFailedWith(fieldErrors));
    }

    // 逐段将帕斯卡命名转为小驼峰（如 Items[2].Quantity -> items[2].quantity），与 JSON 序列化后的请求体字段路径一致
    internal static string ToJsonPath(string propertyName) =>
        string.Join('.', propertyName.Split('.').Select(segment => segment.Length == 0 ? segment : char.ToLowerInvariant(segment[0]) + segment[1..]));

    private static string ToCode(string errorCode) =>
        _builtInCodes.TryGetValue(errorCode, out var code) ? code : TrimValidatorSuffix(errorCode);

    // 未映射短码的内置规则移除 Validator 后缀，自定义规则保持原样
    private static string TrimValidatorSuffix(string errorCode) =>
        errorCode.EndsWith("Validator", StringComparison.Ordinal) ? errorCode[..^"Validator".Length] : errorCode;
}
