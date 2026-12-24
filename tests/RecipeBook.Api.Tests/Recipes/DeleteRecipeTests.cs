using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Tests.Recipes;

[Collection(ApiCollection.Name)]
public sealed class DeleteRecipeTests(RecipeBookApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Hides_the_deleted_recipe_from_the_api()
    {
        var id = await Create();

        try
        {
            var before = await List();

            var response = await _client.DeleteAsync($"/api/recipes/{id}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var get = await _client.GetAsync($"/api/recipes/{id}");
            Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
            var after = await List();
            Assert.Equal(before.TotalCount - 1, after.TotalCount);
            Assert.DoesNotContain(after.Items, r => r.Id == id);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Keeps_the_deleted_recipe_in_the_database()
    {
        var id = await Create();

        try
        {
            await _client.DeleteAsync($"/api/recipes/{id}");

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var recipe = await db.Recipes.IgnoreQueryFilters().AsNoTracking().SingleAsync(r => r.Id == id);

            Assert.True(recipe.IsDeleted);
            Assert.NotNull(recipe.DeletedAt);
            Assert.Equal(recipe.CreatedAt, recipe.UpdatedAt);
            Assert.Single(recipe.Ingredients);
            Assert.Single(recipe.Steps);
        }
        finally
        {
            await Remove(id);
        }
    }

    [Fact]
    public async Task Returns_not_found_for_a_recipe_that_is_already_deleted()
    {
        var id = await Create();

        try
        {
            await _client.DeleteAsync($"/api/recipes/{id}");

            var response = await _client.DeleteAsync($"/api/recipes/{id}");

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
        var response = await _client.DeleteAsync($"/api/recipes/{Guid.CreateVersion7()}");

        await AssertRecipeNotFound(response);
    }

    [Fact]
    public async Task Returns_not_found_for_an_id_that_is_not_a_guid()
    {
        var response = await _client.DeleteAsync("/api/recipes/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task AssertRecipeNotFound(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Recipe.NotFound", problem.GetProperty("code").GetString());
    }

    private async Task<Guid> Create()
    {
        var request = new CreateRecipe.Request(
            "Recipe to delete", null, 4, null, null, [new("Flour", 1, "cup")], ["Mix."]);

        var response = await _client.PostAsJsonAsync("/api/recipes", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await response.Content.ReadFromJsonAsync<CreateRecipe.Response>())!.Id;
    }

    private async Task<ListRecipes.Response> List() =>
        (await _client.GetFromJsonAsync<ListRecipes.Response>("/api/recipes?pageSize=100"))!;

    private async Task Remove(Guid id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Recipes.IgnoreQueryFilters().Where(r => r.Id == id).ExecuteDeleteAsync();
    }
}
