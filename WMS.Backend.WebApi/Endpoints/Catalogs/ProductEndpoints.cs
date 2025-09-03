using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.WebApi.Endpoints.Catalogs;

public static class ProductEndpoints
{
    private static readonly string apiUri = $"/api/{nameof(Dto.Product)}";
    private static readonly string integrationUri = $"{AppSettings.INTEGRATION_URI}{apiUri}";

    public static void MapProductEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var apiGroup = routeBuilder.MapGroup(apiUri)
            .WithTags(nameof(Dto.Product))
            .WithOpenApi()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            //.ProducesValidationProblem(StatusCodes.Status400BadRequest)
            //.RequireAuthorization()
            ;
        apiGroup.MapPost("/", CreateProduct).WithName(nameof(CreateProduct));
        apiGroup.MapPut("/{id}", UpdateProduct).WithName(nameof(UpdateProduct));
        apiGroup.MapDelete("/{id}", DeleteProduct).WithName(nameof(DeleteProduct));
        apiGroup.MapGet("/{id}", GetProduct).WithName(nameof(GetProduct));
        apiGroup.MapGet("/", GetListProduct).WithName(nameof(GetListProduct));

        var integrationGroup = routeBuilder.MapGroup(integrationUri)
            .WithTags($"{nameof(Dto.Product)}{AppSettings.INTEGRATION_URI}")
            .WithOpenApi()
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            //.ProducesProblem(StatusCodes.Status500InternalServerError)
            //.RequireAuthorization()
            ;
        integrationGroup.MapPost("/", CreateProduct);
        integrationGroup.MapPut("/{id}", UpdateProduct);
        integrationGroup.MapDelete("/{id}", DeleteProduct);
    }

    private static async Task<Results<Created<Dto.Product>, BadRequest<ProblemDetails>>> CreateProduct(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Product> service,
        [FromBody] Dto.Product dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        var result = await service.CreateAsync(dto);

        return TypedResults.Created($"{httpContext.Request.Path}/{result.Id}", result);
    }

    private static async Task<Results<NoContent, BadRequest<ProblemDetails>, NotFound>> UpdateProduct(
        HttpContext httpContext,
        [FromServices] ICatalogDtoService<Dto.Product> service,
        [FromRoute] Guid id,
        [FromBody] Dto.Product dto)
    {
        if (DtoValidator.Validate(dto, httpContext) is ProblemDetails problemDetails)
            return TypedResults.BadRequest(problemDetails);

        await service.UpdateAsync(dto);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProduct(
        [FromServices] ICatalogDtoService<Dto.Product> service,
        [FromRoute] Guid id)
    {
        await service.DeleteAsync(id);

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Dto.Product>, NotFound<Guid>>> GetProduct(
        [FromServices] ICatalogDtoService<Dto.Product> service,
        [FromRoute] Guid id)
    {
        var result = await service.GetAsync(id);

        return result is Dto.Product dto ? TypedResults.Ok(dto) : TypedResults.NotFound(id);
    }

    private static async Task<Results<Ok<DtoList<Dto.Product>>, NotFound<CatalogQuery>>> GetListProduct(
        [FromServices] ICatalogDtoService<Dto.Product> service,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] int? skip = AppSettings.DEFAULT_SKIP,
        [FromQuery] int? take = AppSettings.DEFAULT_TAKE)
    {
        var catalogQuery = new CatalogQuery(searchTerm, orderBy, skip, take);

        var result = await service.GetListAsync(catalogQuery);

        return result is DtoList<Dto.Product> dto ? TypedResults.Ok(dto) : TypedResults.NotFound(catalogQuery);
    }
}
