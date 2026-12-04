using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application.Outcomes;

public abstract record CreateItemOutcome
{
    private CreateItemOutcome(){}

    public sealed record Success(Item Item) : CreateItemOutcome;

    public sealed record InvalidParams(IReadOnlyList<string> InvalidParameters) : CreateItemOutcome;

    public sealed record AlreadyExists(string Sku) : CreateItemOutcome;
}