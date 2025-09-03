using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.WebApi.Endpoints.Catalogs;

public static class ZoneEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.Zone)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapZoneEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.Zone))
            .WithOpenApi()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            //.ProducesValidationProblem(StatusCodes.Status400BadRequest)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateZone).WithName(nameof(CreateZone));
        apiGroup.MapPut("/{id}", UpdateZone).WithName(nameof(UpdateZone));
        apiGroup.MapDelete("/{id}", DeleteZone).WithName(nameof(DeleteZone));
        apiGroup.MapGet("/{id}", GetZone).WithName(nameof(GetZone));
        apiGroup.MapGet("/", GetListZone).WithName(nameof(GetListZone));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.Zone)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateZone);
        integrationGroup.MapPut("/{id}", UpdateZone);
        integrationGroup.MapDelete("/{id}", DeleteZone);
    }

    private static async Task<Results<Created<Dto.Zone>, BadRequest<ProblemDetails>>> CreateZone(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Zone> service,
        [FromBody] Dto.Zone dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateZone(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Zone> service,
        [FromRoute] Guid id,
        [FromBody] Dto.Zone dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteZone(
        [FromServices] ICatalogDtoService<Dto.Zone> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.Zone>, NotFound<Guid>>> GetZone(
        [FromServices] ICatalogDtoService<Dto.Zone> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.Zone dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.Zone>>, NotFound<CatalogQuery>>> GetListZone(
        [FromServices] ICatalogDtoService<Dto.Zone> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var catalogQuery = new CatalogQuery(searchTerm, orderBy, skip, take);

        var result = await service.GetListAsync(catalogQuery);

        return result is DtoList<Dto.Zone> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(catalogQuery);
    }
}
