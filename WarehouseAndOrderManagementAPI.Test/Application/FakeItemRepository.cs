namespace WarehouseAndOrderManagementAPI.Test.Application;

using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Domain;

public sealed class FakeItemRepository : IItemRepository
{
    private readonly Dictionary<string, Item> _repository = [];

    public IReadOnlyDictionary<string, Item> Repository => _repository.AsReadOnly();

    public int CallsCount { get; private set; }

    public Task CreateAsync(Item item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        
        _repository.Add(item.Sku, item);
        CallsCount += 1;

        return Task.CompletedTask;
    }

    public Task<Item?> FindItemBySkuAsync(string sku, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        _repository.TryGetValue(sku, out var item);
        CallsCount += 1;

        return Task.FromResult(item);
    }

    public void Seed(Item item)
    {
        _repository.Add(item.Sku, item);
    }
}