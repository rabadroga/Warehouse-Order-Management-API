namespace WarehouseAndOrderManagementAPI.Test.Api;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _tempDir;
    public string FilePath { get; }

    private readonly string _environment;

    public CustomWebApplicationFactory(string environment = "Testing")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(environment);

        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        FilePath = Path.Combine(_tempDir, "items.json");

        _environment = environment;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["StorageOptions:StoragePath"] = FilePath
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        try
        {
            base.Dispose(disposing);
        }
        finally
        {
            if (disposing && Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
    }
}