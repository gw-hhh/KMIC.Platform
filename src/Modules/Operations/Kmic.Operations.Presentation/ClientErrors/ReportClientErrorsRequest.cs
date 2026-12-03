using Kmic.Operations.Application.ClientErrors;

namespace Kmic.Operations.Presentation.ClientErrors;

public sealed record ReportClientErrorsRequest(IReadOnlyList<ClientErrorReport> Errors);
