using Microsoft.EntityFrameworkCore;

using RecipeBook.Domain.Recipes;

namespace RecipeBook.Api.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>(builder =>
            builder.HasKey(recipe => recipe.Id)
        );
    }

    public DbSet<Recipe> Recipes { get; set; }
}
