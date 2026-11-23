using System.Diagnostics.CodeAnalysis;

namespace WarehouseAndOrderManagementAPI.Domain;

public sealed class Item
{
    public string Sku { get; }
    public string Name { get; }
    public string Unit { get; }

    private Item(string sku, string name, string unit)
    {
        Sku = sku;
        Name = name;
        Unit = unit;
    }

    public static bool TryCreate(string? sku, string? name, string? unit, [NotNullWhen(true)] out Item? result, [NotNullWhen(false)] out IReadOnlyList<string>? invalidParams)
    {
        var rawInvalid = new List<string>();

        if (string.IsNullOrWhiteSpace(sku))
        {
            rawInvalid.Add(nameof(sku));
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            rawInvalid.Add(nameof(name));
        }
        if (string.IsNullOrWhiteSpace(unit))
        {
            rawInvalid.Add(nameof(unit));
        }

        if (rawInvalid.Count > 0)
        {
            invalidParams = rawInvalid;
            result = null;
            return false;
        }

        invalidParams = null;

        string normalizedSku = NormalizeSku(sku!);
        string normalizedName = name!.Trim();
        string normalizedUnit = unit!.Trim().ToLowerInvariant();

        result = new(normalizedSku, normalizedName, normalizedUnit);
        return true;
    }

    public static string NormalizeSku(string sku) 
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);

        return sku.Trim().ToUpperInvariant();
    }
}