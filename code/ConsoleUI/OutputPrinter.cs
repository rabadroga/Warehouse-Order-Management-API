namespace WarehouseAndOrderManagementAPI.ConsoleUI;

using System.Diagnostics;
using System.Text.Json;
using WarehouseAndOrderManagementAPI.Application.Outcomes;

public static class OutputPrinter
{
    public static void PrintCreationOutcome(CreateItemOutcome outcome)
    {
        switch (outcome)
        {
            case CreateItemOutcome.Success success:
                Console.WriteLine($"Товар с артикулом {success.Item.Sku} успешно добавлен. Название: {success.Item.Name}, единица измерения: {success.Item.Unit}");
                break;

            case CreateItemOutcome.AlreadyExists exists:
                Console.WriteLine($"Товар с артикулом {exists.Sku} уже существует");
                break;

            case CreateItemOutcome.InvalidParams invalid:
                Console.WriteLine("Введены недопустимые параметры: ");
                foreach (var param in invalid.InvalidParameters)
                {
                    Console.WriteLine($"Недопустимый {param}");
                }
                break;

            default: throw new UnreachableException();
        }
    }

    public static void PrintSearchOutcome(FindItemBySkuOutcome outcome)
    {
        switch (outcome)
        {
            case FindItemBySkuOutcome.Success success:
                Console.WriteLine($"Товар с артикулом {success.Item.Sku} существует и найден. Его имя: {success.Item.Name}, единица измерения: {success.Item.Unit}");
                break;

            case FindItemBySkuOutcome.NotFound notFound:
                Console.WriteLine($"Товаров с артикулом {notFound.Sku} не найдено");
                break;

            case FindItemBySkuOutcome.InvalidSku invalid:
                Console.WriteLine("Введен недопустимый артикул");
                break;

            default: throw new UnreachableException();
        }
    }

    public static void PrintStorageError(Exception ex)
    {
        try
        {
            Console.ForegroundColor = ConsoleColor.Red;

            string message = ex switch
            {
                JsonException => "Ошибка формата JSON: файл поврежден",
                InvalidDataException => "Ошибка данных: внутри списка обнаружены пустые элементы или элементы с пустыми свойствами",
                IOException => "Ошибка диска: нет доступа к файлу хранилища",
                _ => $"Непредвиденная ошибка {ex.GetType().Name}"
            };

            Console.Error.WriteLine($"[ОШИБКА] {message}");
            Console.Error.WriteLine($"Технические детали: {ex.Message}");
        }
        finally
        {
            Console.ResetColor();
        }
    }
}