using WarehouseAndOrderManagementAPI.Domain;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

namespace WarehouseAndOrderManagementAPI.Application;

public sealed class ItemService
{
    private readonly IItemRepository _repo;

    public ItemService(IItemRepository repo)
    {
        ArgumentNullException.ThrowIfNull(repo);

        _repo = repo;
    }

    public async Task<CreateItemOutcome> CreateAsync(string? sku, string? name, string? unit, CancellationToken ct = default)
    {
        if (!Item.TryCreate(sku, name, unit, out var item, out var invalidParams))
        {
            return new CreateItemOutcome.InvalidParams(invalidParams);
        }

        var checkedItem = await _repo.FindItemBySkuAsync(item.Sku, ct);
        if (checkedItem is not null)
        {
            return new CreateItemOutcome.AlreadyExists(item.Sku);
        }

        await _repo.CreateAsync(item, ct);
        return new CreateItemOutcome.Success(item);
    }

    public async Task<FindItemBySkuOutcome> FindItemBySkuAsync(string? sku, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return new FindItemBySkuOutcome.InvalidSku();
        }

        string normalizedSku = Item.NormalizeSku(sku);

        var foundItem = await _repo.FindItemBySkuAsync(normalizedSku, ct);
        if (foundItem is null)
        {
            return new FindItemBySkuOutcome.NotFound(normalizedSku);
        }

        return new FindItemBySkuOutcome.Success(foundItem);
    }
}