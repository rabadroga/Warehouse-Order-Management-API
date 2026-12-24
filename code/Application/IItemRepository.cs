using WarehouseAndOrderManagementAPI.Domain;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

namespace WarehouseAndOrderManagementAPI.Application;

public interface IItemRepository
{
    Task<CreateItemRepoOutcome> CreateAsync(Item item, CancellationToken ct);

    Task<Item?> FindItemBySkuAsync(string sku, CancellationToken ct);
}