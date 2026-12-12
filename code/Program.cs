using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using WarehouseAndOrderManagementAPI.Api.ErrorHandling;
using WarehouseAndOrderManagementAPI.Application;
using WarehouseAndOrderManagementAPI.Infrastructure;
using WarehouseAndOrderManagementAPI.Api.Endpoints;

namespace WarehouseAndOrderManagementAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
        builder.Services.AddOptions<StorageOptions>()
            .BindConfiguration(StorageOptions.SectionName)
                .Validate(options => !string.IsNullOrWhiteSpace(options.StoragePath), "Invalid storage path")
                .ValidateOnStart();

        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateScopes = true;
            options.ValidateOnBuild = true;
        });

        builder.Services.AddSingleton<IItemRepository>(sp =>
        {
            var resolvedPath = sp.GetRequiredService<IOptions<StorageOptions>>().Value.StoragePath;

            if (!Path.IsPathFullyQualified(resolvedPath))
            {
                resolvedPath = Path.GetFullPath(Path.Combine(sp.GetRequiredService<IHostEnvironment>().ContentRootPath, resolvedPath));
            }

            return new JsonItemRepository(resolvedPath);
        });

        builder.Services.AddScoped<ItemService>();

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapGet("/health", () => TypedResults.Ok("ok"));

        app.MapItemsEndpoints();

        app.Run();
    }
}
