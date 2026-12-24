namespace WarehouseAndOrderManagementAPI.Api.Dtos;

public sealed record CreateItemRequest(string? Sku, string? Name, string? Unit);