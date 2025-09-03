using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.WebApi.Endpoints.Documents;

public static class OrderInEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.OrderIn)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapOrderInEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.OrderIn))
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateOrderIn).WithName(nameof(CreateOrderIn));
        apiGroup.MapPut("/{id}", UpdateOrderIn).WithName(nameof(UpdateOrderIn));
        apiGroup.MapDelete("/{id}", DeleteOrderIn).WithName(nameof(DeleteOrderIn));
        apiGroup.MapGet("/{id}", GetOrderIn).WithName(nameof(GetOrderIn));
        apiGroup.MapGet("/", GetListOrderIn).WithName(nameof(GetListOrderIn));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.OrderIn)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateOrderIn);
        integrationGroup.MapPut("/{id}", UpdateOrderIn);
        integrationGroup.MapDelete("/{id}", DeleteOrderIn);
    }

    private static async Task<Results<Created<Dto.OrderIn>, BadRequest<ProblemDetails>>> CreateOrderIn(
        HttpContext httpContext,
        [FromServices] IDocumentDtoService<Dto.OrderIn> service,
        [FromBody] Dto.OrderIn dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateOrderIn(
        HttpContext httpContext,
        [FromServices] IDocumentDtoService<Dto.OrderIn> service,
        [FromRoute] Guid id,
        [FromBody] Dto.OrderIn dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteOrderIn(
        [FromServices] IDocumentDtoService<Dto.OrderIn> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.OrderIn>, NotFound<Guid>>> GetOrderIn(
        [FromServices] IDocumentDtoService<Dto.OrderIn> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.OrderIn dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.OrderIn>>, NotFound<DocumentQuery>>> GetListOrderIn(
        [FromServices] IDocumentDtoService<Dto.OrderIn> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] DateTime? dateBegin = null,
        [FromQuery] DateTime? dateEnd = null,
        [FromQuery] Dto.DocumentStatus? status = null,
        [FromQuery] Guid? warehouseId = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var query = new DocumentQuery(searchTerm, dateBegin, dateEnd, status, warehouseId, orderBy, skip, take);

        var result = await service.GetListAsync(query);

        return result is DtoList<Dto.OrderIn> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(query);
    }
}
