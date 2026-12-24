namespace WarehouseAndOrderManagementAPI.Test.Infrastructure;

using System.Text.Json;
using WarehouseAndOrderManagementAPI.Domain;
using WarehouseAndOrderManagementAPI.Infrastructure;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

public sealed class JsonItemRepositoryTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _filePath;

    public JsonItemRepositoryTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        _filePath = Path.Combine(_tempDir, "items.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private static Item CreateValidItem(string sku = "ABC", string name = "Handle", string unit = "pcs")
    {
        var created = Item.TryCreate(sku, name, unit, out var item, out var invalidParams);
        Assert.True(created);
        return item!;
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void JsonItemRepository_WhenPathIsNullOrWhiteSpace_ThrowsArgumentException(string? filePath)
    {
        //When & Then
        Assert.ThrowsAny<ArgumentException>(() => new JsonItemRepository(filePath!));
    }

    [Fact]
    public async Task CreateAsync_WhenFileDoesNotExist_CreatesFileAndSavesItem()
    {
        // Given
        using var writerRepo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;

        // When
        await writerRepo.CreateAsync(item!, ct);

        // Then
        Assert.True(File.Exists(_filePath));
        using var readerRepo = new JsonItemRepository(_filePath);
        var foundItem = await readerRepo.FindItemBySkuAsync("abc", ct);

        Assert.NotNull(foundItem);
        Assert.NotNull(item);
        Assert.Equal(item.Sku, foundItem.Sku);
        Assert.Equal(item.Name, foundItem.Name);
        Assert.Equal(item.Unit, foundItem.Unit);
    }

    [Fact]
    public async Task CreateAsync_WhenFileIsEmpty_SavesItemOnFile()
    {
        // Given
        using var writerRepo = new JsonItemRepository(_filePath);
        await File.WriteAllBytesAsync(_filePath, []);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;

        // When
        await writerRepo.CreateAsync(item!, ct);

        // Then
        Assert.True(File.Exists(_filePath));
        using var readerRepo = new JsonItemRepository(_filePath);
        var foundItem = await readerRepo.FindItemBySkuAsync("abc", ct);

        Assert.NotNull(foundItem);
    }

    [Fact]
    public async Task CreateAsync_WhenFileAlreadyHasItems_AppendsNewItemWithoutOverwriting()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;
        await repo.CreateAsync(item!, ct);

        Item.TryCreate("111", "Knob", "pcs", out var newItem, out _);

        // When
        await repo.CreateAsync(newItem!, ct);

        // Then
        using var readerRepo = new JsonItemRepository(_filePath);
        var foundItem = await readerRepo.FindItemBySkuAsync("abc", ct);
        var foundNewItem = await readerRepo.FindItemBySkuAsync("111", ct);

        Assert.NotNull(foundItem);
        Assert.NotNull(foundNewItem);
    }

    [Fact]
    public async Task CreateAsync_WhenParentDirectoriesDoNotExist_CreatesDirectoriesAndFile()
    {
        // Given
        var newFilePath = Path.Combine(_tempDir, "nested", "folder", "items.json");
        using var writerRepo = new JsonItemRepository(newFilePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;

        // When
        await writerRepo.CreateAsync(item!, ct);

        // Then
        Assert.True(File.Exists(newFilePath));
        using var readerRepo = new JsonItemRepository(newFilePath);
        var foundItem = await readerRepo.FindItemBySkuAsync("abc", ct);
        Assert.NotNull(foundItem);
    }

    [Fact]
    public async Task CreateAsync_WhenItemIsNull_ThrowsArgumentNullException()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;

        // When & Then
        await Assert.ThrowsAsync<ArgumentNullException>(() => repo.CreateAsync(null!, ct));
    }

    [Fact]
    public async Task CreateAsync_WhenSkuAlreadyExists_ReturnsDuplicateSkuOutcome()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;
        var item = CreateValidItem();
        await repo.CreateAsync(item, ct);

        var item2 = CreateValidItem(name: "knob");

        // When
        var outcome = await repo.CreateAsync(item2, ct);

        // Then
        Assert.IsType<CreateItemRepoOutcome.DuplicateSku>(outcome);

        var currentItem = await repo.FindItemBySkuAsync(item.Sku, ct);
        Assert.Equal(item.Name, currentItem!.Name);
        
    }

    [Fact]
    public async Task CreateAsync_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = new CancellationToken(true);

        // When & Then
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.CreateAsync(item!, ct));
        Assert.False(File.Exists(_filePath));
    }

    [Fact]
    public async Task CreateAsync_WhenFileContainsInvalidJson_ThrowsJsonException()
    {
        // Given
        await File.WriteAllTextAsync(_filePath, "{ broken json ");
        using var repo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;

        // When & Then
        await Assert.ThrowsAsync<JsonException>(() => repo.CreateAsync(item!, ct));
        var fileText = await File.ReadAllTextAsync(_filePath);
        Assert.Equal("{ broken json ", fileText);
    }

    [Fact]
    public async Task CreateAsync_WhenJsonHasNullList_ThrowsJsonException()
    {
        // Given
        await File.WriteAllTextAsync(_filePath, "null");
        using var repo = new JsonItemRepository(_filePath);
        var item = CreateValidItem();
        var ct = CancellationToken.None;

        // When & Then
        var exception = await Assert.ThrowsAsync<JsonException>(() => repo.CreateAsync(item, ct));
        var fileText = await File.ReadAllTextAsync(_filePath);
        Assert.Equal("null", fileText);
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenMultipleItemsExist_ReturnsMatchingItem()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        Item.TryCreate("BCD", "Knob", "pcs", out var itemForSearch, out _);
        var ct = CancellationToken.None;
        await repo.CreateAsync(item!, ct);
        await repo.CreateAsync(itemForSearch!, ct);

        // When
        var currentItem = await repo.FindItemBySkuAsync("Bcd", ct);

        // Then
        Assert.NotNull(currentItem);
        Assert.NotNull(itemForSearch);
        Assert.Equal(itemForSearch.Sku, currentItem.Sku);
        Assert.Equal(itemForSearch.Name, currentItem.Name);
        Assert.Equal(itemForSearch.Unit, currentItem.Unit);
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenItemDoesNotExist_ReturnsNull()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        Item.TryCreate("ABC", "Handle", "pcs", out var item, out _);
        var ct = CancellationToken.None;
        await repo.CreateAsync(item!, ct);

        // When
        var currentItem = await repo.FindItemBySkuAsync("bcd", ct);

        // Then
        Assert.Null(currentItem);
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenFileDoesNotExist_ReturnsNullAndNoFile()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;

        // When
        var currentItem = await repo.FindItemBySkuAsync("abc", ct);

        // Then
        Assert.Null(currentItem);

        Assert.False(File.Exists(_filePath));
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenFileIsEmpty_ReturnsNullAndEmptyFile()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        await File.WriteAllBytesAsync(_filePath, []);
        var ct = CancellationToken.None;

        // When
        var currentItem = await repo.FindItemBySkuAsync("abc", ct);

        // Then
        Assert.Null(currentItem);

        Assert.Empty(await File.ReadAllBytesAsync(_filePath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task FindItemBySkuAsync_WhenSkuIsNullOrWhiteSpace_ThrowsArgumentException(string? sku)
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;

        //When & Then
        await Assert.ThrowsAnyAsync<ArgumentException>(() => repo.FindItemBySkuAsync(sku!, ct));
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = new CancellationToken(true);

        // When & Then
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.FindItemBySkuAsync("abc", ct));
        Assert.False(File.Exists(_filePath));
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenFileContainsInvalidJson_ThrowsJsonException()
    {
        // Given
        await File.WriteAllTextAsync(_filePath, "{ broken json ");
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;

        // When & Then
        await Assert.ThrowsAsync<JsonException>(() => repo.FindItemBySkuAsync("abc", ct));
        var fileText = await File.ReadAllTextAsync(_filePath);
        Assert.Equal("{ broken json ", fileText);
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenJsonHasNullList_ThrowsJsonException()
    {
        // Given
        await File.WriteAllTextAsync(_filePath, "null");
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;

        // When & Then
        var exception = await Assert.ThrowsAsync<JsonException>(() => repo.FindItemBySkuAsync("abc", ct));

        var fileText = await File.ReadAllTextAsync(_filePath);
        Assert.Equal("null", fileText);
    }

    [Theory]
    [InlineData("""[ { "Sku": "ABC", "Name": "Handle", "Unit": "pcs" }, null ]""")]
    [InlineData("""[ { "Sku": "ABC", "Name": null, "Unit": "pcs" } ]""")]
    [InlineData("""[ { "Sku": "ABC", "Name": "Handle", "Unit": null } ]""")]
    public async Task FindItemBySkuAsync_WhenDataIsInvalid_ThrowsInvalidDataException(string jsonContent)
    {
        // Given
        using var repo = new JsonItemRepository(_filePath);
        var ct = CancellationToken.None;
        await File.WriteAllTextAsync(_filePath, jsonContent);

        // When & Then
        await Assert.ThrowsAsync<InvalidDataException>(() => repo.FindItemBySkuAsync("abc", ct));
    }
}