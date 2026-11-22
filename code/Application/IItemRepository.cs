using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application;

public interface IItemRepository
{
    Task CreateAsync(Item item, CancellationToken ct = default);
    Task<Item?> FindItemBySkuAsync(string sku, CancellationToken ct = default);
}