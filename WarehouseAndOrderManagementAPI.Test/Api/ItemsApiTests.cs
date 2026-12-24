using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using WarehouseAndOrderManagementAPI.Api.Dtos;

namespace WarehouseAndOrderManagementAPI.Test.Api;

public sealed class ItemsApiTests : ApiTestsBase
{
    [Fact]
    public async Task Get_Health_Returns200Ok()
    {
        // When
        using var getResponse = await Client.GetAsync("/health");

        // Then
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostItems_WithUnnormalizedInput_ReturnsCreatedAndNormalizedItem()
    {
        // Given
        var requestedItem = new CreateItemRequest("  abc-11  ", "handle  ", "  Pcs");

        // When
        using var postResponse = await Client.PostAsJsonAsync("/api/items", requestedItem);

        // Then
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var locationUri = postResponse.Headers.Location;
        Assert.NotNull(locationUri);
        Assert.EndsWith("/api/items/ABC-11", locationUri.ToString(), StringComparison.Ordinal);

        var createdItem = await postResponse.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(createdItem);
        Assert.Equal("ABC-11", createdItem.Sku);
        Assert.Equal("handle", createdItem.Name);
        Assert.Equal("pcs", createdItem.Unit);

        // When
        using var getResponse = await Client.GetAsync(locationUri);

        // Then
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetchedItem = await getResponse.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(fetchedItem);
        Assert.Equal(createdItem.Sku, fetchedItem.Sku);
        Assert.Equal(createdItem.Name, fetchedItem.Name);
        Assert.Equal(createdItem.Unit, fetchedItem.Unit);
    }

    [Fact]
    public async Task PostItems_ConcurrentSameSku_ReturnsSingleCreatedAndNoServerError()
    {
        // Given
        var item1 = new CreateItemRequest("abc-11", "handle", "pcs");
        var item2 = new CreateItemRequest("ABC-11", "knob", "pcs");
        var item3 = new CreateItemRequest("  abc-11  ", "pull handle", "pcs");
        var item4 = new CreateItemRequest("  Abc-11", "furniture handle", "pcs");

        // When
        var task1 = Client.PostAsJsonAsync("/api/items", item1);
        var task2 = Client.PostAsJsonAsync("/api/items", item2);
        var task3 = Client.PostAsJsonAsync("/api/items", item3);
        var task4 = Client.PostAsJsonAsync("/api/items", item4);

        var postResponses = await Task.WhenAll(task1, task2, task3, task4);

        // Then
        try
        {
            var conflictResponses = postResponses.Where(resp => resp.StatusCode == HttpStatusCode.Conflict)
                .ToList();
            Assert.Equal(3, conflictResponses.Count);

            await Assert.AllAsync(conflictResponses, async resp =>
                await AssertProblemDetailsAsync(resp, HttpStatusCode.Conflict));

            var createdResponse = Assert.Single(postResponses, r => r.StatusCode == HttpStatusCode.Created);
            var createdItem = await createdResponse.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.NotNull(createdItem);

            using var getResponse = await Client.GetAsync("/api/items/ abc-11");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            var fetchedItem = await getResponse.Content.ReadFromJsonAsync<ItemResponse>();
            Assert.NotNull(fetchedItem);
            Assert.Equal(createdItem.Name, fetchedItem.Name);
        }
        finally
        {
            foreach (var response in postResponses)
            {
                response.Dispose();
            }
        }
    }

    [Fact]
    public async Task PostItems_ConcurrentDifferentSku_SavesAllWithoutLoss()
    {
        // Given
        const int requestCount = 10;

        var items = Enumerable.Range(1, requestCount)
            .Select(i => new CreateItemRequest($"SKU-{i}", $"Handle {i}", "pcs"))
                .ToArray();

        // When
        var tasks = items.Select(item => Client.PostAsJsonAsync("/api/items", item))
            .ToArray();

        var postResponses = await Task.WhenAll(tasks);

        // Then
        try
        {
            Assert.All(postResponses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));

            foreach (var item in items)
            {
                using var getResponse = await Client.GetAsync($"/api/items/{item.Sku}");
                Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            }
        }
        finally
        {
            foreach (var response in postResponses)
            {
                response.Dispose();
            }
        }
    }

    [Theory]
    [InlineData("""{"sku": "ABC-11", "name": null, "unit": "pcs"}""", "name")]
    [InlineData("""{"sku": "ABC-11", "unit": "pcs"}""", "name")]
    [InlineData("""{"sku": "ABC-11", "name": "  ", "unit": "pcs"}""", "name")]
    [InlineData("""{"sku": "  ", "name": "Handle", "unit": "pcs"}""", "sku")]
    [InlineData("""{"sku": "ABC-11", "name": "Handle", "unit": ""}""", "unit")]
    public async Task PostItems_WithInvalidParam_ReturnsBadRequest(string rawJson, string invalidParam)
    {
        // Given
        using var content = new StringContent(rawJson, Encoding.UTF8, MediaTypeNames.Application.Json);

        // When
        using var postResponse = await Client.PostAsync("/api/items", content);

        // Then        
        Assert.Equal(HttpStatusCode.BadRequest, postResponse.StatusCode);
        Assert.Equal("application/problem+json", postResponse.Content.Headers.ContentType?.MediaType);

        var problems = await postResponse.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problems);
        Assert.Equal((int)HttpStatusCode.BadRequest, problems.Status);

        var problem = Assert.Single(problems.Errors);
        Assert.Equal(invalidParam, problem.Key, StringComparer.OrdinalIgnoreCase);
        Assert.NotEmpty(problem.Value);

        Assert.False(File.Exists(Factory.FilePath));
    }

    [Fact]
    public async Task PostItems_BrokenJson_ReturnsBadRequest()
    {
        // Given
        var brokenJson = "{ \"sku\": \"ABC-11\", ";

        using var content = new StringContent(brokenJson, Encoding.UTF8, MediaTypeNames.Application.Json);

        // When
        using var postResponse = await Client.PostAsync("/api/items", content);

        // Then
        await AssertProblemDetailsAsync(postResponse, HttpStatusCode.BadRequest);

        using var getResponse = await Client.GetAsync("/api/items/ abc-11");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostItems_UnsupportedMediaType_ReturnsUnsupportedMediaType()
    {
        // Given
        using var content = new StringContent("Plain text", Encoding.UTF8, MediaTypeNames.Text.Plain);

        // When
        using var postResponse = await Client.PostAsync("/api/items", content);

        // Then
        await AssertProblemDetailsAsync(postResponse, HttpStatusCode.UnsupportedMediaType);
    }

    [Fact]
    public async Task PostItems_DuplicateSku_ReturnsConflict()
    {
        // Given
        var requestedItem = new CreateItemRequest("abc-11", "handle", "pcs");

        var conflictItem = new CreateItemRequest("ABC-11", "knob", "pcs");

        // When
        using var postResponse = await Client.PostAsJsonAsync("/api/items", requestedItem);

        // Then
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        // When
        var conflictResponse = await Client.PostAsJsonAsync("/api/items", conflictItem);

        // Then
        await AssertProblemDetailsAsync(conflictResponse, HttpStatusCode.Conflict);

        using var getResponse = await Client.GetAsync("/api/items/Abc-11");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetchedItem = await getResponse.Content.ReadFromJsonAsync<ItemResponse>();
        Assert.NotNull(fetchedItem);
        Assert.Equal(requestedItem.Name, fetchedItem.Name);
    }

    [Fact]
    public async Task GetItems_WhiteSpace_ReturnsBadRequest()
    {
        // When
        using var getResponse = await Client.GetAsync("/api/items/%20%20");

        // Then
        await AssertProblemDetailsAsync(getResponse, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetItems_NonExistentSku_ReturnsNotFound()
    {
        // When
        using var getResponse = await Client.GetAsync("/api/items/ABC-11");

        // Then
        await AssertProblemDetailsAsync(getResponse, HttpStatusCode.NotFound);
    }
}