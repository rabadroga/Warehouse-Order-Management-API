using WarehouseAndOrderManagementAPI.Domain;

namespace WarehouseAndOrderManagementAPI.Application.Outcomes;

public abstract record CreateItemRepoOutcome
{
    private CreateItemRepoOutcome(){}

    public sealed record Success(Item Item) : CreateItemRepoOutcome;

    public sealed record DuplicateSku(string Sku) : CreateItemRepoOutcome;
}