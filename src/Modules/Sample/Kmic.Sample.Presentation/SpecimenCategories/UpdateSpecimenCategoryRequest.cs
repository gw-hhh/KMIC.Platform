namespace Kmic.Sample.Presentation.SpecimenCategories;

public sealed record UpdateSpecimenCategoryRequest(string Name, bool IsEnabled, long ExpectedVersion);
