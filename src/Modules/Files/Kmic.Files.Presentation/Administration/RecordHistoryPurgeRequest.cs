namespace Kmic.Files.Presentation.Administration;

public sealed record RecordHistoryPurgeRequest(string Note, long ExpectedVersion);
