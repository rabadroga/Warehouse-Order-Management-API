using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application;

public abstract record AddItemOutcome
{
    private AddItemOutcome(){}

    public sealed record Success(Item Item) : AddItemOutcome;

    public sealed record InvalidParams(IReadOnlyList<string> ListOfInvalidParams) : AddItemOutcome;

    public sealed record ExistedSku(string Sku) : AddItemOutcome;
}