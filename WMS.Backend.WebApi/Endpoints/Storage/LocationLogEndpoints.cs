using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.WebApi.Endpoints.Storage;

public static class LocationLogEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.LocationLog)}";
    public static void MapLocationLogEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.LocationLog))
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;

        apiGroup.MapPost("/", CreateLocationLog).WithName(nameof(CreateLocationLog));
        apiGroup.MapPut("/{id}", UpdateLocationLog).WithName(nameof(UpdateLocationLog));
        apiGroup.MapDelete("/{id}", DeleteLocationLog).WithName(nameof(DeleteLocationLog));
        apiGroup.MapGet("/{id}", GetLocationLog).WithName(nameof(GetLocationLog));
        apiGroup.MapGet("/", GetListLocationLog).WithName(nameof(GetListLocationLog));
    }

    private static async Task<Results<Created<Dto.LocationLog>, BadRequest<ProblemDetails>>> CreateLocationLog(
    HttpContext httpContext,
    [FromServices] ILocationLogDtoService service,
    [FromBody] Dto.LocationLog dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateLocationLog(
    HttpContext httpContext,
        [FromServices] ILocationLogDtoService service,
        [FromRoute] Guid id,
        [FromBody] Dto.LocationLog dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteLocationLog(
        [FromServices] ILocationLogDtoService service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.LocationLog>, NotFound<Guid>>> GetLocationLog(
        [FromServices] ILocationLogDtoService service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.LocationLog dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.LocationLog>>, NotFound<LocationLogQuery>>> GetListLocationLog(
        [FromServices] ILocationLogDtoService service,
        [FromQuery] Guid? locationId,
        [FromQuery] Guid? productId,
        [FromQuery] Dto.LocationOperation? operation,
        [FromQuery] string? userId,
        [FromQuery] DateTime? dateBegin,
        [FromQuery] DateTime? DateEnd,
        [FromQuery] string? orderBy,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var query = new LocationLogQuery(locationId, productId, operation, userId, dateBegin, DateEnd, orderBy, skip, take);

        var result = await service.GetListAsync(query);

        return result is DtoList<Dto.LocationLog> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(query);
    }
}
