namespace WMS.Backend.Application.Abstractions.Services.Catalogs
{
    public record CatalogQuery(
        string? SearchTerm,
        string? OrderBy,
        int? Skip,
        int? Take);
}