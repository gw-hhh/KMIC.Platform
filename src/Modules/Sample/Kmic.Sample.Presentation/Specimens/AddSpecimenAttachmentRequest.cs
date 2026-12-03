namespace Kmic.Sample.Presentation.Specimens;

public sealed record AddSpecimenAttachmentRequest(Guid FileId, long ExpectedVersion);
