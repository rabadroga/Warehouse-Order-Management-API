using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Infrastructure;
using WarehouseAndOrderManagementAPI.ConsoleUI;

namespace WarehouseAndOrderManagementAPI;

public static class Program
{
    public static async Task<int> Main()
    {
        try
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "items.json");
            var repo = new JsonItemRepository(filePath);
            var service = new ItemService(repo);

            var successCreation = await service.CreateAsync("hh-c-320-66  ", "Pull handle", "Pcs");
            OutputPrinter.PrintCreationOutcome(successCreation);

            var successSearch = await service.FindItemBySkuAsync("HH-c-320-66");
            OutputPrinter.PrintSearchOutcome(successSearch);

            var notFoundSearch = await service.FindItemBySkuAsync("1111");
            OutputPrinter.PrintSearchOutcome(notFoundSearch);

            var invalidParamsForCreation = await service.CreateAsync("  ", "knob", "");
            OutputPrinter.PrintCreationOutcome(invalidParamsForCreation);

            var invalidSearch = await service.FindItemBySkuAsync("  ");
            OutputPrinter.PrintSearchOutcome(invalidSearch);

            return 0;
        }
        catch (Exception ex)
        {
            OutputPrinter.PrintStorageError(ex);
            return 1;
        }
    }
}
