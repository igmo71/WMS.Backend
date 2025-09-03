using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.WebApi.Endpoints.Catalogs;

public static class StorageLocationEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.StorageLocation)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapStorageLocationEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.StorageLocation))
            .WithOpenApi()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            //.ProducesValidationProblem(StatusCodes.Status400BadRequest)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateStorageLocation).WithName(nameof(CreateStorageLocation));
        apiGroup.MapPut("/{id}", UpdateStorageLocation).WithName(nameof(UpdateStorageLocation));
        apiGroup.MapDelete("/{id}", DeleteStorageLocation).WithName(nameof(DeleteStorageLocation));
        apiGroup.MapGet("/{id}", GetStorageLocation).WithName(nameof(GetStorageLocation));
        apiGroup.MapGet("/", GetListStorageLocation).WithName(nameof(GetListStorageLocation));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.StorageLocation)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateStorageLocation);
        integrationGroup.MapPut("/{id}", UpdateStorageLocation);
        integrationGroup.MapDelete("/{id}", DeleteStorageLocation);
    }

    private static async Task<Results<Created<Dto.StorageLocation>, BadRequest<ProblemDetails>>> CreateStorageLocation(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.StorageLocation> service,
        [FromBody] Dto.StorageLocation dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateStorageLocation(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.StorageLocation> service,
        [FromRoute] Guid id,
        [FromBody] Dto.StorageLocation dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteStorageLocation(
        [FromServices] ICatalogDtoService<Dto.StorageLocation> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.StorageLocation>, NotFound<Guid>>> GetStorageLocation(
        [FromServices] ICatalogDtoService<Dto.StorageLocation> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.StorageLocation dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.StorageLocation>>, NotFound<CatalogQuery>>> GetListStorageLocation(
        [FromServices] ICatalogDtoService<Dto.StorageLocation> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var catalogQuery = new CatalogQuery(searchTerm, orderBy, skip, take);

        var result = await service.GetListAsync(catalogQuery);

        return result is DtoList<Dto.StorageLocation> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(catalogQuery);
    }
}
