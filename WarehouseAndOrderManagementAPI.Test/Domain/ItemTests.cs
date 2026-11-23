namespace WarehouseAndOrderManagementAPI.Test.Domain;

using WarehouseAndOrderManagementAPI.Domain;

public class ItemTests
{
    [Fact]
    public void TryCreate_ValidParamsWithSpacesAndMixedCase_CreatesNormalizedItem()
    {
        // When
        var result = Item.TryCreate("  ab-11  ", "  Handle  ", "  PCS  ", out var item, out var invalidParams);

        // Then
        Assert.True(result);
        Assert.NotNull(item);
        Assert.Equal("AB-11", item.Sku);
        Assert.Equal("Handle", item.Name);
        Assert.Equal("pcs", item.Unit);

        Assert.Null(invalidParams);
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
    public void TryCreate_NullOrWhiteSpaceParams_ReturnFalseAndNullObject(string? sku, string? name, string? unit, string paramName)
    {
        // When
        var result = Item.TryCreate(sku, name, unit, out var item, out var invalidParams);

        // Then
        Assert.False(result);
        Assert.Null(item);

        Assert.NotNull(invalidParams);
        var error = Assert.Single(invalidParams);
        Assert.Equal(paramName, error);
    }

    [Theory]
    [InlineData("", "", "")]
    [InlineData("  ", "  ", "  ")]
    [InlineData(null, null, null)]
    public void TryCreate_AllParamsIsInvalid_ReturnListWithThreeCorrectParams(string? sku, string? name, string? unit)
    {
        // When
        var result = Item.TryCreate(sku, name, unit, out var item, out var invalidParams);

        // Then
        Assert.False(result);
        Assert.Null(item);

        Assert.NotNull(invalidParams);
        Assert.Equal(3, invalidParams.Count);
        Assert.Contains("sku", invalidParams);
        Assert.Contains("name", invalidParams);
        Assert.Contains("unit", invalidParams);
    }

    [Theory]
    [InlineData(" abc-11   ")]
    [InlineData("aBc-11")]
    public void NormalizeSku_RawSku_ReturnNormalizedSku(string sku)
    {
        // When
        var normalizedSku = Item.NormalizeSku(sku);
        string validationSku = "ABC-11";

        //Then
        Assert.Equal(validationSku, normalizedSku);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void NormalizeSku_NullOrWhiteSpaceSku_ThrowException(string? sku)
    {
        // When && Then
        Assert.ThrowsAny<ArgumentException>(() => Item.NormalizeSku(sku!));
    }
}