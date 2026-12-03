namespace Kmic.Sample.Presentation.Specimens;

// 属性名须与对应命令保持一致，以确保校验错误路径准确映射
public sealed record CreateSpecimenRequest(string Title, IReadOnlyList<CreateSpecimenItemRequest> Items);
