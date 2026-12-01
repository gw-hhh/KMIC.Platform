namespace Kmic.Sample.Presentation.SpecimenCategories;

public sealed record ListSpecimenCategoriesRequest(string? Q, int Page = 1, int PageSize = 20, string? Sort = null);
