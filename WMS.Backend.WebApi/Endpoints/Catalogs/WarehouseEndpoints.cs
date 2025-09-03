using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.WebApi.Endpoints.Catalogs;

public static class WarehouseEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.Warehouse)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapWarehouseEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.Warehouse))
            .WithOpenApi()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            //.ProducesValidationProblem(StatusCodes.Status400BadRequest)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateWarehouse).WithName(nameof(CreateWarehouse));
        apiGroup.MapPut("/{id}", UpdateWarehouse).WithName(nameof(UpdateWarehouse));
        apiGroup.MapDelete("/{id}", DeleteWarehouse).WithName(nameof(DeleteWarehouse));
        apiGroup.MapGet("/{id}", GetWarehouse).WithName(nameof(GetWarehouse));
        apiGroup.MapGet("/", GetListWarehouse).WithName(nameof(GetListWarehouse));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.Warehouse)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateWarehouse);
        integrationGroup.MapPut("/{id}", UpdateWarehouse);
        integrationGroup.MapDelete("/{id}", DeleteWarehouse);
    }

    private static async Task<Results<Created<Dto.Warehouse>, BadRequest<ProblemDetails>>> CreateWarehouse(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Warehouse> service,
        [FromBody] Dto.Warehouse dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateWarehouse(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Warehouse> service,
        [FromRoute] Guid id,
        [FromBody] Dto.Warehouse dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteWarehouse(
        [FromServices] ICatalogDtoService<Dto.Warehouse> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.Warehouse>, NotFound<Guid>>> GetWarehouse(
        [FromServices] ICatalogDtoService<Dto.Warehouse> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.Warehouse dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.Warehouse>>, NotFound<CatalogQuery>>> GetListWarehouse(
        [FromServices] ICatalogDtoService<Dto.Warehouse> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var catalogQuery = new CatalogQuery(searchTerm, orderBy, skip, take);

        var result = await service.GetListAsync(catalogQuery);

        return result is DtoList<Dto.Warehouse> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(catalogQuery);
    }
}

