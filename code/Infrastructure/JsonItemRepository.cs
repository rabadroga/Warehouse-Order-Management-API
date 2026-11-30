using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Domain;
using System.Text.Json;

namespace WarehouseAndOrderManagementAPI.Infrastructure;

public sealed class JsonItemRepository : IItemRepository
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };

    public JsonItemRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _filePath = filePath;
    }

    public async Task CreateAsync(Item item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(item);

        var models = await LoadFromFileAsync(ct);

        if (models.Any(m => string.Equals(m.Sku, item.Sku, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("SKU already exists");
        }

        var currentModel = MapToStorageModel(item);

        models.Add(currentModel);

        await SaveToFileAsync(models, ct);
    }

    public async Task<Item?> FindItemBySkuAsync(string sku, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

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
            throw new InvalidDataException("Innvalid item params");
        }

        return item;
    }

    private async Task<List<ItemStorageModel>> LoadFromFileAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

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
            throw new InvalidDataException("List have null items");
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