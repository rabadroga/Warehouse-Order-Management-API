namespace WarehouseAndOrderManagementAPI;

public class Item //а может сделать его рекордом со своим фабричным конструктором? У него же не должен меняться ни один параметр
{
    public string Sku { get; } //артикул товара
    public string Name { get; } //его наименование
    public string Unit { get; } //единица измерения товара //мб нужно будет сделать енум в будущем? Или это уже будет потом справочник в БД, когда буду его внедрять?

    private Item(string sku, string name, string unit)
    {
        Sku = sku;
        Name = name;
        Unit = unit;
    }

    public static bool TryCreate(string? sku, string? name, string? unit, out Item? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(sku)
            || string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(unit))
            return false;

        string normalizedSku = sku!.Trim().ToUpperInvariant();
        string normalizedName = name!.Trim();
        string normalizedUnit = unit!.Trim().ToLowerInvariant();

        result = new(normalizedSku, normalizedName, normalizedUnit);
        return true;
    }
    //посмотри еще как я создал ветку в гите. Норм же оформляю и называю?
}