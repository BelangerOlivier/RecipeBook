using System;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace RecipeBook.Api.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    /// <summary>Drops the database, recreates it and adds the sample recipes. Development only.</summary>
    public static async Task ResetDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();

        db.Recipes.AddRange(SampleRecipes.Create(clock.GetUtcNow()));
        await db.SaveChangesAsync();
    }
}
