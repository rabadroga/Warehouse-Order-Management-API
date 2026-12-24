using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Domain;
using System.Text.Json;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

namespace WarehouseAndOrderManagementAPI.Infrastructure;

public sealed class JsonItemRepository : IItemRepository, IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly string _filePath;

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };

    public void Dispose()
    {
        _semaphore.Dispose();
    }

    public JsonItemRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _filePath = filePath;
    }

    public async Task<CreateItemRepoOutcome> CreateAsync(Item item, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(item);

        await _semaphore.WaitAsync(ct);

        try
        {
            var models = await LoadFromFileAsync(ct);

            if (models.Any(m => string.Equals(m.Sku, item.Sku, StringComparison.OrdinalIgnoreCase)))
            {
                return new CreateItemRepoOutcome.DuplicateSku(item.Sku);
            }

            var currentModel = MapToStorageModel(item);

            models.Add(currentModel);

            await SaveToFileAsync(models, ct);

            return new CreateItemRepoOutcome.Success(item);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Item?> FindItemBySkuAsync(string sku, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        await _semaphore.WaitAsync(ct);

        try
        {
            var models = await LoadFromFileAsync(ct);
            if (models.Count == 0)
            {
                return null;
            }

            var currentModel = models.FirstOrDefault(sm => string.Equals(sm.Sku, sku, StringComparison.OrdinalIgnoreCase));

            if (currentModel is null)
            {
                return null;
            }

            if (!Item.TryCreate(currentModel.Sku, currentModel.Name, currentModel.Unit, out var item, out _))
            {
                throw new InvalidDataException("Invalid item params");
            }

            return item;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<List<ItemStorageModel>> LoadFromFileAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath))
            return [];

        await using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
        if (stream.Length == 0)
            return [];

        var loaded = await JsonSerializer.DeserializeAsync<List<ItemStorageModel>>(stream, _options, ct);

        if (loaded is null)
        {
            throw new JsonException("JSON has null list");
        }

        if (loaded.Any(m => m == null))
        {
            throw new InvalidDataException("List has null items");
        }

        return loaded;
    }

    private async Task SaveToFileAsync(List<ItemStorageModel> models, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var path = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrEmpty(path))
        {
            Directory.CreateDirectory(path);
        }

        await using var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);

        await JsonSerializer.SerializeAsync(stream, models, _options, ct);
    }

    private static ItemStorageModel MapToStorageModel(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return new(item.Sku, item.Name, item.Unit);
    }
}