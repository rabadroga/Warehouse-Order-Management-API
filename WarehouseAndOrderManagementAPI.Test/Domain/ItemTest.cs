namespace WarehouseAndOrderManagementAPI.Test;

using WarehouseAndOrderManagementAPI;

public class ItemTest
{
    [Fact]
    public void TryCreate_ValidParamsWithSpacesAndMixedCase_CreatesNormalizedItem()
    {
        // When
        var result = Item.TryCreate("  ab-11  ", "  Handle  ", "  PCS  ", out var item);

        // Then
        Assert.True(result);
        Assert.NotNull(item);
        Assert.Equal("AB-11", item.Sku);
        Assert.Equal("Handle", item.Name);
        Assert.Equal("pcs", item.Unit);
    }

    [Theory]
    [InlineData("", "handle", "pcs")]
    [InlineData("    ", "handle", "pcs")]
    [InlineData(null, "handle", "pcs")]
    [InlineData("1111", "", "pcs")]
    [InlineData("1111", "   ", "pcs")]
    [InlineData("1111", null, "pcs")]
    [InlineData("1111", "handle", "")]
    [InlineData("1111", "handle", "   ")]
    [InlineData("1111", "handle", null)]
    public void Item_NullOrWhiteSpaceParams_ReturnFalseAndNullObject(string? sku, string? name, string? unit) //Возможно, в метода создания нужно будет указывать, какие параметры выдали ошибку
    {
        //Given
        var result = Item.TryCreate(sku, name, unit, out var item);

        //Then
        Assert.False(result);
        Assert.Null(item);
    }
}