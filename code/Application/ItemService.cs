using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application;

public class ItemService
{
    private readonly IItemRepository _repo;

    public ItemService(IItemRepository repo)
    {
        _repo = repo;
    }

    public async Task<AddItemOutcome> AddItemAsync(string sku, string name, string unit, CancellationToken ct = default)
    {
        if (!Item.TryCreate(sku, name, unit, out var item, out var invalidParams))
        {
            return new AddItemOutcome.InvalidParams(invalidParams);
        }

        var checkedItem = await _repo.FindItemBySkuAsync(item.Sku, ct);
        if (checkedItem is not null)
        {
            return new AddItemOutcome.ExistedSku(item.Sku);
        }

        await _repo.CreateAsync(item!, ct);
        return new AddItemOutcome.Success(item);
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

    //надо все тестами покрыть
    //тут надо будет понять, как создаются пустышки и как это все проверяется. Но сначала создам логику БД
}