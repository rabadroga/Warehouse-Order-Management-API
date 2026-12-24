using System.Net;
using Microsoft.Extensions.Hosting;

namespace WarehouseAndOrderManagementAPI.Test.Api;

public sealed class DevelopmentItemsApiTests() : ApiTestsBase(Environments.Development)
{
    [Fact]
    public async Task GetItems_BrokenJson_ReturnsDetails()
    {
        // Given
        await File.WriteAllTextAsync(Factory.FilePath, "{ broken_json: [");

        // When
        using var getResponse = await Client.GetAsync("/api/items/ABC-11");

        // Then
        var problems = await AssertProblemDetailsAsync(getResponse, HttpStatusCode.InternalServerError);
        Assert.NotNull(problems.Detail);
    }

    [Fact]
    public async Task GetOpenApi_OpenApiEndpoint_ReturnsOk()
    {
        // When
        using var getResponse = await Client.GetAsync("/openapi/v1.json");

        // Then
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal("application/json", getResponse.Content.Headers.ContentType?.MediaType);
    }
}