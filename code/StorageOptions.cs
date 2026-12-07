namespace WarehouseAndOrderManagementAPI;

public sealed class StorageOptions
{
    public const string SectionName = "StorageOptions";

    public string StoragePath { get; set; } = string.Empty;
}