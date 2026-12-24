using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace WarehouseAndOrderManagementAPI.Test.Api;

public sealed class ProductionItemsApiTests() : ApiTestsBase(Environments.Production)
{
    [Fact]
    public async Task GetItems_BrokenJson_ReturnsInternalServerError()
    {
        // Given
        await File.WriteAllTextAsync(Factory.FilePath, "{ broken_json: [");

        // When
        using var getResponse = await Client.GetAsync("/api/items/ABC-11");

        // Then
        await AssertProblemDetailsAsync(getResponse, HttpStatusCode.InternalServerError);

        var rawJson = await getResponse.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(rawJson);
        var root = json.RootElement;

        var hasDetailIgnoreCase = root.EnumerateObject()
            .Any(prop => prop.Name.Equals("detail", StringComparison.OrdinalIgnoreCase));
        Assert.False(hasDetailIgnoreCase);
    }

    [Fact]
    public async Task GetOpenApi_OpenApiEndpoint_ReturnsNotFound()
    {
        // When
        using var getResponse = await Client.GetAsync("/openapi/v1.json");
    
        // Then
        await AssertProblemDetailsAsync(getResponse, HttpStatusCode.NotFound);
    }
}