namespace WarehouseAndOrderManagementAPI;

public class Item
{
    public string Sku { get; } //артикул товара
    public string Name { get; } //его наименование
    public string Unit { get; } //единица измерения товара //мб нужно будет сделать енум в будущем? Или это уже будет потом справочник в БД, когда буду его внедрять?

    public Item(string sku, string name, string unit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(unit);

        Sku = sku;
        Name = name;
        Unit = unit;
    }
}