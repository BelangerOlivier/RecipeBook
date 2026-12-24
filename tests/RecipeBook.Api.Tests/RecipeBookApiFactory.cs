using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace RecipeBook.Api.Tests;

/// <summary>Runs the API against its own database, which is dropped and seeded at every startup.</summary>
public sealed class RecipeBookApiFactory : WebApplicationFactory<Program>
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=recipebook_test;Username=postgres;Password=postgres";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // Added after appsettings.Development.json, so it replaces the development database.
        builder.ConfigureAppConfiguration(configuration => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:RecipeBook"] = ConnectionString }));
    }
}
