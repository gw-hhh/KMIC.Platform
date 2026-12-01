namespace Kmic.Files.Presentation.Administration;

public sealed record PurgeFileRequest(string Reason, long ExpectedVersion);
