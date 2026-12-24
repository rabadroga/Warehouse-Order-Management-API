namespace WarehouseAndOrderManagementAPI.Test.Application;

using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Domain;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

public sealed class FakeItemRepository : IItemRepository
{
    private readonly Dictionary<string, Item> _repository = [];

    public IReadOnlyDictionary<string, Item> Repository => _repository.AsReadOnly();

    public int CallsCount { get; private set; }

    public Task<CreateItemRepoOutcome> CreateAsync(Item item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (_repository.Keys.Any(i => string.Equals(i, item.Sku, StringComparison.OrdinalIgnoreCase)))
        {
            CallsCount += 1;
            return Task.FromResult<CreateItemRepoOutcome>(new CreateItemRepoOutcome.DuplicateSku(item.Sku));
        }
        
        _repository.Add(item.Sku, item);
        CallsCount += 1;

        return Task.FromResult<CreateItemRepoOutcome>(new CreateItemRepoOutcome.Success(item));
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