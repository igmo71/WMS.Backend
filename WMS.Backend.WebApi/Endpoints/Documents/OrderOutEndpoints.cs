using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.WebApi.Endpoints.Documents;

public static class OrderOutEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.OrderOut)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapOrderOutEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.OrderOut))
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateOrderOut).WithName(nameof(CreateOrderOut));
        apiGroup.MapPut("/{id}", UpdateOrderOut).WithName(nameof(UpdateOrderOut));
        apiGroup.MapDelete("/{id}", DeleteOrderOut).WithName(nameof(DeleteOrderOut));
        apiGroup.MapGet("/{id}", GetOrderOut).WithName(nameof(GetOrderOut));
        apiGroup.MapGet("/", GetListOrderOut).WithName(nameof(GetListOrderOut));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.OrderOut)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateOrderOut);
        integrationGroup.MapPut("/{id}", UpdateOrderOut);
        integrationGroup.MapDelete("/{id}", DeleteOrderOut);
    }

    private static async Task<Results<Created<Dto.OrderOut>, BadRequest<ProblemDetails>>> CreateOrderOut(
        HttpContext httpContext,
        [FromServices] IDocumentDtoService<Dto.OrderOut> service,
        [FromBody] Dto.OrderOut dto)
    {
        var problemDetails = DtoValidator.Validate(dto, httpContext);

        if (problemDetails is not null)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateOrderOut(
        HttpContext httpContext,
        [FromServices] IDocumentDtoService<Dto.OrderOut> service,
        [FromRoute] Guid id,
        [FromBody] Dto.OrderOut dto)
    {
        var problemDetails = DtoValidator.Validate(id, dto, httpContext);

        if (problemDetails is not null)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteOrderOut(
        [FromServices] IDocumentDtoService<Dto.OrderOut> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.OrderOut>, NotFound<Guid>>> GetOrderOut(
        [FromServices] IDocumentDtoService<Dto.OrderOut> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.OrderOut dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.OrderOut>>, NotFound<DocumentQuery>>> GetListOrderOut(
        [FromServices] IDocumentDtoService<Dto.OrderOut> service,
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

        return result is DtoList<Dto.OrderOut> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(query);
    }
}
