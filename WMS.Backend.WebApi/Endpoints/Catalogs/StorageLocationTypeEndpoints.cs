using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.WebApi.Endpoints.Catalogs;

public static class StorageLocationTypeEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.StorageLocationType)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapStorageLocationTypeEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.StorageLocationType))
            .WithOpenApi()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            //.ProducesValidationProblem(StatusCodes.Status400BadRequest)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateStorageLocationType).WithName(nameof(CreateStorageLocationType));
        apiGroup.MapPut("/{id}", UpdateStorageLocationType).WithName(nameof(UpdateStorageLocationType));
        apiGroup.MapDelete("/{id}", DeleteStorageLocationType).WithName(nameof(DeleteStorageLocationType));
        apiGroup.MapGet("/{id}", GetStorageLocationType).WithName(nameof(GetStorageLocationType));
        apiGroup.MapGet("/", GetListStorageLocationType).WithName(nameof(GetListStorageLocationType));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.StorageLocationType)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateStorageLocationType);
        integrationGroup.MapPut("/{id}", UpdateStorageLocationType);
        integrationGroup.MapDelete("/{id}", DeleteStorageLocationType);
    }

    private static async Task<Results<Created<Dto.StorageLocationType>, BadRequest<ProblemDetails>>> CreateStorageLocationType(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.StorageLocationType> service,
        [FromBody] Dto.StorageLocationType dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateStorageLocationType(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.StorageLocationType> service,
        [FromRoute] Guid id,
        [FromBody] Dto.StorageLocationType dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteStorageLocationType(
        [FromServices] ICatalogDtoService<Dto.StorageLocationType> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.StorageLocationType>, NotFound<Guid>>> GetStorageLocationType(
        [FromServices] ICatalogDtoService<Dto.StorageLocationType> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.StorageLocationType dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.StorageLocationType>>, NotFound<CatalogQuery>>> GetListStorageLocationType(
        [FromServices] ICatalogDtoService<Dto.StorageLocationType> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var catalogQuery = new CatalogQuery(searchTerm, orderBy, skip, take);

        var result = await service.GetListAsync(catalogQuery);

        return result is DtoList<Dto.StorageLocationType> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(catalogQuery);
    }
}
