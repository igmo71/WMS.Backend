using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.WebApi.Endpoints.Storage;

public static class InventoryItemEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.InventoryItem)}";

    public static void MapInventoryItemEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.InventoryItem))
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;

        apiGroup.MapPost("/", CreateInventoryItem).WithName(nameof(CreateInventoryItem));
        apiGroup.MapPut("/{id}", UpdateInventoryItem).WithName(nameof(UpdateInventoryItem));
        apiGroup.MapDelete("/{id}", DeleteInventoryItem).WithName(nameof(DeleteInventoryItem));
        apiGroup.MapGet("/{id}", GetInventoryItem).WithName(nameof(GetInventoryItem));
        apiGroup.MapGet("/", GetListInventoryItem).WithName(nameof(GetListInventoryItem));
    }

    private static async Task<Results<Created<Dto.InventoryItem>, BadRequest<ProblemDetails>>> CreateInventoryItem(
    HttpContext httpContext,
    [FromServices] IInventoryItemDtoService service,
    [FromBody] Dto.InventoryItem dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateInventoryItem(
        HttpContext httpContext,
        [FromServices] IInventoryItemDtoService service,
        [FromRoute] Guid id,
        [FromBody] Dto.InventoryItem dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteInventoryItem(
        [FromServices] IInventoryItemDtoService service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.InventoryItem>, NotFound<Guid>>> GetInventoryItem(
        [FromServices] IInventoryItemDtoService service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.InventoryItem dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.InventoryItem>>, NotFound<InventoryItemQuery>>> GetListInventoryItem(
        [FromServices] IInventoryItemDtoService service,
        [FromQuery] Guid? locationId,
        [FromQuery] Guid? productId,
        [FromQuery] string? batch,
        [FromQuery] Dto.InventoryItemStatus? status,
        [FromQuery] DateTime? expiryDateBegin,
        [FromQuery] DateTime? expiryDateEnd,
        [FromQuery] string? orderBy,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var query = new InventoryItemQuery(locationId, productId, batch, status, expiryDateBegin, expiryDateEnd, orderBy, skip, take);

        var result = await service.GetListAsync(query);

        return result is DtoList<Dto.InventoryItem> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(query);
    }
}
