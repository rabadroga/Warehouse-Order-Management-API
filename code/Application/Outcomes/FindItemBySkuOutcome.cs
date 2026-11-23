using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application.Outcomes;

public abstract record FindItemBySkuOutcome
{
    private FindItemBySkuOutcome(){}

    public sealed record Success(Item Item) : FindItemBySkuOutcome;

    public sealed record InvalidSku : FindItemBySkuOutcome;

    public sealed record NotFound(string Sku) : FindItemBySkuOutcome;
}