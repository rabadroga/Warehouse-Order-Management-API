namespace WarehouseAndOrderManagementAPI.Test;
using WarehouseAndOrderManagementAPI;

public class ItemTest
{
    [Fact]
    public void Item_ValidParams_CreatedValidItem()
    {
        // Given
        var item = new Item("1111", "handle", "pcs");
    
        // Then
        Assert.Equal("1111", item.Sku);
        Assert.Equal("handle", item.Name);
        Assert.Equal("pcs", item.Unit);
    }

    [Theory]
    [InlineData("", "handle", "pcs", "sku")]
    [InlineData("    ", "handle", "pcs", "sku")]
    [InlineData(null, "handle", "pcs", "sku")]
    [InlineData("1111", "", "pcs", "name")]
    [InlineData("1111", "   ", "pcs", "name")]
    [InlineData("1111", null, "pcs", "name")]
    [InlineData("1111", "handle", "", "unit")]
    [InlineData("1111", "handle", "   ", "unit")]
    [InlineData("1111", "handle", null, "unit")]
    public void Item_NullOrWhiteSpaceParams_ThrowsException(string? sku, string? name, string? unit, string paramName)
    {
        //Given & Then
        var exception = Assert.ThrowsAny<ArgumentException>(() => new Item(sku!, name!, unit!));
        Assert.Equal(paramName, exception.ParamName);
    }
}