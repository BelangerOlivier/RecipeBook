using RecipeBook.Domain.Common;
using RecipeBook.Domain.Recipes;

namespace RecipeBook.Domain.Tests.Recipes;

public sealed class RecipeTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_new_recipe_is_not_deleted()
    {
        var recipe = CreateRecipe();

        Assert.False(recipe.IsDeleted);
        Assert.Null(recipe.DeletedAt);
    }

    [Fact]
    public void Delete_marks_the_recipe_and_keeps_its_update_time()
    {
        var recipe = CreateRecipe();
        var deletedAt = CreatedAt.AddDays(1);

        recipe.Delete(deletedAt);

        Assert.True(recipe.IsDeleted);
        Assert.Equal(deletedAt, recipe.DeletedAt);
        Assert.Equal(CreatedAt, recipe.UpdatedAt);
    }

    [Fact]
    public void Delete_rejects_a_recipe_that_is_already_deleted()
    {
        var recipe = CreateRecipe();
        var deletedAt = CreatedAt.AddDays(1);
        recipe.Delete(deletedAt);

        Assert.Throws<DomainException>(() => recipe.Delete(deletedAt.AddDays(1)));
        Assert.Equal(deletedAt, recipe.DeletedAt);
    }

    private static Recipe CreateRecipe() => Recipe.Create("Pâté chinois", null, 6, null, null, CreatedAt);
}
