using RecipeBook.Domain.Common;
using RecipeBook.Domain.Recipes;

namespace RecipeBook.Domain.Tests.Recipes;

public sealed class RecipeTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SetTags_trims_lowercases_and_removes_duplicates()
    {
        var recipe = CreateRecipe();

        recipe.SetTags([" Dessert ", "QUICK", "dessert"]);

        Assert.Equal(["dessert", "quick"], recipe.Tags);
    }

    [Fact]
    public void SetTags_replaces_the_tags()
    {
        var recipe = CreateRecipe();
        recipe.SetTags(["dessert"]);

        recipe.SetTags(["soup"]);

        Assert.Equal(["soup"], recipe.Tags);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetTags_rejects_a_blank_tag(string tag)
    {
        var recipe = CreateRecipe();

        Assert.Throws<DomainException>(() => recipe.SetTags([tag]));
    }

    [Fact]
    public void SetTags_limits_the_length_of_a_tag()
    {
        var recipe = CreateRecipe();
        var longest = new string('a', Recipe.TagMaxLength);

        recipe.SetTags([longest]);

        Assert.Throws<DomainException>(() => recipe.SetTags([longest + "a"]));
        Assert.Equal([longest], recipe.Tags);
    }

    [Fact]
    public void SetTags_limits_the_number_of_distinct_tags()
    {
        var recipe = CreateRecipe();
        var tags = Enumerable.Range(1, Recipe.MaxTags).Select(i => $"tag {i}").ToList();

        recipe.SetTags([.. tags, "TAG 1"]);

        Assert.Throws<DomainException>(() => recipe.SetTags([.. tags, "one too many"]));
        Assert.Equal(tags, recipe.Tags);
    }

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

    [Fact]
    public void UpdateDetails_replaces_the_details_and_sets_the_update_time()
    {
        var recipe = CreateRecipe();
        var updatedAt = CreatedAt.AddDays(1);

        recipe.UpdateDetails(" Tourtière ", " ", 8, 15, 25, updatedAt);

        Assert.Equal("Tourtière", recipe.Title);
        Assert.Null(recipe.Description);
        Assert.Equal(8, recipe.Servings);
        Assert.Equal(15, recipe.PrepTimeMinutes);
        Assert.Equal(25, recipe.CookTimeMinutes);
        Assert.Equal(CreatedAt, recipe.CreatedAt);
        Assert.Equal(updatedAt, recipe.UpdatedAt);
    }

    [Fact]
    public void UpdateDetails_accepts_values_at_the_limits()
    {
        var recipe = CreateRecipe();
        var title = new string('a', Recipe.TitleMaxLength);
        var description = new string('a', Recipe.DescriptionMaxLength);

        recipe.UpdateDetails(title, description, Recipe.MaxServings, Recipe.MaxMinutes, 0, CreatedAt);

        Assert.Equal(title, recipe.Title);
        Assert.Equal(description, recipe.Description);
        Assert.Equal(Recipe.MaxServings, recipe.Servings);
        Assert.Equal(Recipe.MaxMinutes, recipe.PrepTimeMinutes);
        Assert.Equal(0, recipe.CookTimeMinutes);
    }

    [Theory]
    [InlineData(0, 0, 1, 0, 0)]
    [InlineData(Recipe.TitleMaxLength + 1, 0, 1, 0, 0)]
    [InlineData(1, Recipe.DescriptionMaxLength + 1, 1, 0, 0)]
    [InlineData(1, 0, -1, 0, 0)]
    [InlineData(1, 0, Recipe.MaxServings + 1, 0, 0)]
    [InlineData(1, 0, 1, -1, 0)]
    [InlineData(1, 0, 1, 0, Recipe.MaxMinutes + 1)]
    public void UpdateDetails_rejects_values_outside_the_limits(
        int titleLength, int descriptionLength, int servings, int prepTime, int cookTime)
    {
        var recipe = CreateRecipe();

        Assert.Throws<DomainException>(() => recipe.UpdateDetails(
            new string('a', titleLength), new string('a', descriptionLength), servings, prepTime, cookTime, CreatedAt));
    }

    [Fact]
    public void SetIngredients_replaces_the_ingredients_and_numbers_them()
    {
        var recipe = CreateRecipe();
        recipe.SetIngredients([Ingredient.Create("Flour", 1, "cup")]);

        recipe.SetIngredients([Ingredient.Create("Milk", 2, "cup"), Ingredient.Create("Egg", 3, null)]);

        Assert.Equal(["Milk", "Egg"], recipe.Ingredients.Select(i => i.Name));
        Assert.Equal([1, 2], recipe.Ingredients.Select(i => i.Position));
    }

    [Fact]
    public void SetSteps_replaces_the_steps_and_numbers_them()
    {
        var recipe = CreateRecipe();
        recipe.SetSteps(["Mix."]);

        recipe.SetSteps(["Whisk.", "Cook."]);

        Assert.Equal(["Whisk.", "Cook."], recipe.Steps.Select(s => s.Instruction));
        Assert.Equal([1, 2], recipe.Steps.Select(s => s.Position));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void An_ingredient_rejects_a_quantity_that_is_not_above_zero(int quantity)
    {
        Assert.Throws<DomainException>(() => Ingredient.Create("Flour", quantity, "cup"));
    }

    [Fact]
    public void SetIngredients_rejects_too_many_and_keeps_the_current_ones()
    {
        var recipe = CreateRecipe();
        var atLimit = Enumerable.Range(0, Recipe.MaxIngredients).Select(_ => Ingredient.Create("Flour", 1, "cup"));
        recipe.SetIngredients(atLimit);

        var tooMany = Enumerable.Range(0, Recipe.MaxIngredients + 1).Select(_ => Ingredient.Create("Milk", 1, "cup"));

        Assert.Throws<DomainException>(() => recipe.SetIngredients(tooMany));
        Assert.Equal(Recipe.MaxIngredients, recipe.Ingredients.Count);
        Assert.All(recipe.Ingredients, i => Assert.Equal("Flour", i.Name));
    }

    [Fact]
    public void SetSteps_rejects_too_many_and_keeps_the_current_ones()
    {
        var recipe = CreateRecipe();
        recipe.SetSteps(Enumerable.Repeat("Mix.", Recipe.MaxSteps));

        Assert.Throws<DomainException>(() => recipe.SetSteps(Enumerable.Repeat("Cook.", Recipe.MaxSteps + 1)));
        Assert.Equal(Recipe.MaxSteps, recipe.Steps.Count);
        Assert.All(recipe.Steps, s => Assert.Equal("Mix.", s.Instruction));
    }

    private static Recipe CreateRecipe() => Recipe.Create("Pâté chinois", null, 6, null, null, CreatedAt);
}
