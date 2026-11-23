namespace WarehouseAndOrderManagementAPI.Test.Application;

using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Application.Outcomes;
using WarehouseAndOrderManagementAPI.Domain;

public class ItemServiceTests
{
    [Fact]
    public void ItemService_NullRepository_ThrowsException()
    {
        //When & Then
        Assert.Throws<ArgumentNullException>(() => new ItemService(null!));
    }

    [Fact]
    public async Task CreateAsync_WhenCancelled_PropagatesCancellationToken()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
        var cancelledToken = new CancellationToken(canceled: true);
    
        // When & Then
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.CreateAsync("ABC", "handle", "pcs",  cancelledToken));
    }

    [Fact]
    public async Task CreateAsync_NotNormalizedValidParams_CreatesNormalizedItemAndReturnsSuccess()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
        Item.TryCreate("ABC-11", "handle", "pcs", out var validationItem, out _);
    
        // When
        var outcome = await service.CreateAsync(" aBc-11", "handle ", "pcS");
    
        // Then
        var bdItem = Assert.Single(repo.Repository);
        Assert.Equivalent(validationItem, bdItem.Value);

        var success = Assert.IsType<CreateItemOutcome.Success>(outcome);
        Assert.Equivalent(validationItem, success.Item);
    }

    [Fact]
    public async Task CreateAsync_InvalidParams_ReturnsInvalidParamsAndZeroCalls()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
    
        // When
        var outcome = await service.CreateAsync("", null, "pcS");
    
        // Then
        Assert.Equal(0, repo.CallsCount);
        Assert.Empty(repo.Repository);

        var invalid = Assert.IsType<CreateItemOutcome.InvalidParams>(outcome);
        Assert.Equal(2, invalid.InvalidParameters.Count);
    }

    [Fact]
    public async Task CreateAsync_ExistedSkuWithDifferentCaseAndSpaces_ReturnsAlreadyExistsAndDoesNotOverwrite()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
        Item.TryCreate("ABC-11", "handle", "pcs", out var item, out _);
        repo.Seed(item!);
    
        // When
        var outcome = await service.CreateAsync(" abc-11", "knob", "pcs");
    
        // Then
        Assert.Equal(1, repo.CallsCount);

        var validationItem = Assert.Single(repo.Repository);
        Assert.Equal("handle", validationItem.Value.Name);

        var exists = Assert.IsType<CreateItemOutcome.AlreadyExists>(outcome);
        Assert.Equal("ABC-11", exists.Sku);
    }

    [Fact]
    public async Task FindItemBySkuAsync_WhenCancelled_PropagatesCancellationToken()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
        var cancelledToken = new CancellationToken(canceled: true);
    
        // When & Then
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.FindItemBySkuAsync("ABC",  cancelledToken));
    }

    [Fact]
    public async Task FindItemBySkuAsync_ValidNotNormalizedSku_ReturnsSuccessAndCorrectItem()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
        Item.TryCreate("ABC-11", "handle", "pcs", out var validationItem, out _);
        repo.Seed(validationItem!);
    
        // When
        var outcome = await service.FindItemBySkuAsync(" abc-11  ");
    
        // Then
        var success = Assert.IsType<FindItemBySkuOutcome.Success>(outcome);
        Assert.Equivalent(validationItem, success.Item);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task FindItemBySkuAsync_InvalidSku_ReturnsInvalidSkuAndZeroCalls(string? sku)
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
    
        // When
        var outcome = await service.FindItemBySkuAsync(sku);
    
        // Then
        Assert.Equal(0, repo.CallsCount);
        Assert.Empty(repo.Repository);

        Assert.IsType<FindItemBySkuOutcome.InvalidSku>(outcome);
    }

    [Fact]
    public async Task FindItemBySkuAsync_NotExistedSku_ReturnsNotFound()
    {
        // Given
        var repo = new FakeItemRepository();
        var service = new ItemService(repo);
    
        // When
        var outcome = await service.FindItemBySkuAsync("  abc-11");
    
        // Then
        Assert.Equal(1, repo.CallsCount);
        Assert.Empty(repo.Repository);
        
        var notFound = Assert.IsType<FindItemBySkuOutcome.NotFound>(outcome);
        Assert.Equal("ABC-11", notFound.Sku);
    }
}