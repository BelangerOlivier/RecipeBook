using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Tests.Recipes;

[Collection(ApiCollection.Name)]
public sealed class UpdateRecipeTests(RecipeBookApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Replaces_the_recipe_its_ingredients_and_its_steps()
    {
        var id = await Create();

        try
        {
            var before = await Get(id);
            var request = new UpdateRecipe.Request(
                "Updated title", 8,
                [new("Milk", 2, "cup"), new("Egg", 3, null)],
                ["Whisk.", "Cook."],
                "Updated description", 15, 25, ["Breakfast"]);

            var response = await _client.PutAsJsonAsync($"/api/recipes/{id}", request);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var after = await Get(id);
            Assert.Equal("Updated title", after.Title);
            Assert.Equal("Updated description", after.Description);
            Assert.Equal(8, after.Servings);
            Assert.Equal(15, after.PrepTimeMinutes);
            Assert.Equal(25, after.CookTimeMinutes);
            Assert.Equal([new("Milk", 2, "cup"), new("Egg", 3, null)], after.Ingredients);
            Assert.Equal(["Whisk.", "Cook."], after.Steps);
            Assert.Equal(["breakfast"], after.Tags);
            Assert.Equal(before.CreatedAt, after.CreatedAt);
            Assert.True(after.UpdatedAt > before.UpdatedAt);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Clears_optional_fields_that_are_omitted()
    {
        var id = await Create();

        try
        {
            var response = await _client.PutAsJsonAsync(
                $"/api/recipes/{id}",
                new { title = "Bare", ingredients = Array.Empty<object>(), steps = Array.Empty<string>() });

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var after = await Get(id);
            Assert.Null(after.Description);
            Assert.Equal(0, after.Servings);
            Assert.Null(after.PrepTimeMinutes);
            Assert.Null(after.CookTimeMinutes);
            Assert.Empty(after.Ingredients);
            Assert.Empty(after.Steps);
            Assert.Empty(after.Tags);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Rejects_an_invalid_request_and_leaves_the_recipe_unchanged()
    {
        var id = await Create();

        try
        {
            var before = await Get(id);

            var response = await _client.PutAsJsonAsync($"/api/recipes/{id}", ValidRequest() with { Title = "" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(problem.GetProperty("errors").EnumerateObject().Any());
            await AssertUnchanged(before);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Rejects_a_broken_domain_rule_and_leaves_the_recipe_unchanged()
    {
        var id = await Create();

        try
        {
            var before = await Get(id);

            var response = await _client.PutAsJsonAsync($"/api/recipes/{id}", ValidRequest() with { Steps = [" "] });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("Domain.RuleViolation", problem.GetProperty("code").GetString());
            await AssertUnchanged(before);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Rejects_a_null_ingredient_and_leaves_the_recipe_unchanged()
    {
        var id = await Create();

        try
        {
            var before = await Get(id);

            var response = await _client.PutAsJsonAsync($"/api/recipes/{id}", ValidRequest() with { Ingredients = [null!] });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            await AssertUnchanged(before);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Refuses_a_save_based_on_an_outdated_read()
    {
        var id = await Create();

        try
        {
            using var firstScope = factory.Services.CreateScope();
            using var secondScope = factory.Services.CreateScope();
            var firstDb = firstScope.ServiceProvider.GetRequiredService<AppDbContext>();
            var secondDb = secondScope.ServiceProvider.GetRequiredService<AppDbContext>();
            var first = await firstDb.Recipes.SingleAsync(r => r.Id == id);
            var second = await secondDb.Recipes.SingleAsync(r => r.Id == id);

            first.SetSteps(["First."]);
            first.UpdateDetails("First", null, 2, null, null, first.UpdatedAt.AddMinutes(1));
            await firstDb.SaveChangesAsync();

            second.SetSteps(["Second."]);
            second.UpdateDetails("Second", null, 2, null, null, second.UpdatedAt.AddMinutes(2));

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondDb.SaveChangesAsync());
            var after = await Get(id);
            Assert.Equal("First", after.Title);
            Assert.Equal(["First."], after.Steps);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Returns_not_found_for_a_deleted_recipe()
    {
        var id = await Create();

        try
        {
            await _client.DeleteAsync($"/api/recipes/{id}");

            var response = await _client.PutAsJsonAsync($"/api/recipes/{id}", ValidRequest());

            await AssertRecipeNotFound(response);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Returns_not_found_for_an_unknown_id()
    {
        var response = await _client.PutAsJsonAsync($"/api/recipes/{Guid.CreateVersion7()}", ValidRequest());

        await AssertRecipeNotFound(response);
    }

    private static UpdateRecipe.Request ValidRequest() =>
        new("Updated title", 2, [new("Milk", 1, "cup")], ["Whisk."]);

    private static async Task AssertRecipeNotFound(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Recipe.NotFound", problem.GetProperty("code").GetString());
    }

    private async Task AssertUnchanged(GetRecipe.Response before)
    {
        var after = await Get(before.Id);
        Assert.Equal(before.Title, after.Title);
        Assert.Equal(before.UpdatedAt, after.UpdatedAt);
        Assert.Equal(before.Ingredients, after.Ingredients);
        Assert.Equal(before.Steps, after.Steps);
        Assert.Equal(before.Tags, after.Tags);
    }

    private async Task<Guid> Create()
    {
        var request = new CreateRecipe.Request(
            "Recipe to update", 4, [new("Flour", 1, "cup")], ["Mix."], "Original", 10, 20, ["original"]);

        var response = await _client.PostAsJsonAsync("/api/recipes", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await response.Content.ReadFromJsonAsync<CreateRecipe.Response>())!.Id;
    }

    private async Task<GetRecipe.Response> Get(Guid id) =>
        (await _client.GetFromJsonAsync<GetRecipe.Response>($"/api/recipes/{id}"))!;

    private async Task Remove(Guid id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Recipes.IgnoreQueryFilters().Where(r => r.Id == id).ExecuteDeleteAsync();
    }
}
