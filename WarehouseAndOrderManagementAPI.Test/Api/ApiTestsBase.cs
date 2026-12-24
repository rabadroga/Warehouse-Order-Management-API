using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseAndOrderManagementAPI.Test.Api;

public abstract class ApiTestsBase : IDisposable
{
    protected CustomWebApplicationFactory Factory { get; }
    protected HttpClient Client { get; }

    protected ApiTestsBase(string environment = "Testing")
    {
        Factory = new CustomWebApplicationFactory(environment);

        Client = Factory.CreateClient();
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }

    protected static async Task<ProblemDetails> AssertProblemDetailsAsync(HttpResponseMessage responseMessage, HttpStatusCode expectedStatus)
    {
        Assert.Equal(expectedStatus, responseMessage.StatusCode);
        Assert.Equal("application/problem+json", responseMessage.Content.Headers.ContentType?.MediaType);

        var problems = await responseMessage.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problems);
        Assert.Equal((int)expectedStatus, problems.Status);

        return problems;
    }
}