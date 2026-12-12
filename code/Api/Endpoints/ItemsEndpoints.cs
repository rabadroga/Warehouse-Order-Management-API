using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using WarehouseAndOrderManagementAPI.Api.Dtos;
using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Application.Outcomes;
using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Api.Endpoints;

public static class ItemsEndpoints
{
    private const string GetItemBySkuEndpointName = "GetItemBySku";

    public static IEndpointRouteBuilder MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/items")
            .WithTags("Items")
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        group.MapPost("", CreateItemAsync)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapGet("/{sku}", FindItemBySkuAsync)
            .WithName(GetItemBySkuEndpointName)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<Results<CreatedAtRoute<ItemResponse>, ValidationProblem, ProblemHttpResult>> CreateItemAsync(
        CreateItemRequest itemRequest,
        ItemService service,
        CancellationToken ct
    )
    {
        var outcome = await service.CreateAsync(itemRequest.Sku, itemRequest.Name, itemRequest.Unit, ct);

        return outcome switch
        {
            CreateItemOutcome.Success success => CreateSuccessResponse(success.Item),

            CreateItemOutcome.InvalidParams invalid => TypedResults.ValidationProblem(
                invalid.InvalidParameters.ToDictionary(
                    field => field,
                    _ => new[] { "Field is invalid" })),

            CreateItemOutcome.AlreadyExists exists => TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Item already exists",
                detail: $"Item with SKU '{exists.Sku}' already exists"
            ),

            _ => throw new UnreachableException($"Unhandled outcome: {outcome.GetType().Name}")
        };
    }

    private static async Task<Results<Ok<ItemResponse>, ProblemHttpResult>> FindItemBySkuAsync(
        string sku,
        ItemService service,
        CancellationToken ct
    )
    {
        var outcome = await service.FindItemBySkuAsync(sku, ct);

        return outcome switch
        {
            FindItemBySkuOutcome.Success success => TypedResults.Ok(
                ToResponse(success.Item)
            ),

            FindItemBySkuOutcome.InvalidSku => TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid SKU",
                detail: "SKU cannot be empty or whitespace"
            ),

            FindItemBySkuOutcome.NotFound notFound => TypedResults.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Item not found",
                detail: $"Item with SKU '{notFound.Sku}' was not found"
            ),

            _ => throw new UnreachableException($"Unhandled outcome: {outcome.GetType().Name}")
        };
    }

    private static CreatedAtRoute<ItemResponse> CreateSuccessResponse(Item item)
    {
        var response = ToResponse(item);

        return TypedResults.CreatedAtRoute(
            response,
            routeName: GetItemBySkuEndpointName,
            routeValues: new { sku = item.Sku }
        );
    }

    private static ItemResponse ToResponse(Item item) =>
        new(item.Sku, item.Name, item.Unit);
}