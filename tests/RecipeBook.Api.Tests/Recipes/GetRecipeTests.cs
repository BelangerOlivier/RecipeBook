using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Tests.Recipes;

[Collection(ApiCollection.Name)]
public sealed class GetRecipeTests(RecipeBookApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Returns_the_recipe_with_its_ingredients_and_steps_in_order()
    {
        var request = new CreateRecipe.Request(
            "Pâté chinois",
            6,
            [
                new("Ground beef", 1.5m, "lb"),
                new("Cream-style corn", 1, "can"),
                new("Potatoes", null, null),
            ],
            ["Brown the beef.", "Layer beef, corn and potatoes.", "Bake."],
            "Family classic",
            30,
            45,
            [" Dinner ", "quebecois", "DINNER"]);

        var created = await _client.PostAsJsonAsync("/api/recipes", request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<CreateRecipe.Response>())!.Id;

        try
        {
            var response = await _client.GetAsync(created.Headers.Location);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var recipe = (await response.Content.ReadFromJsonAsync<GetRecipe.Response>())!;
            Assert.Equal(id, recipe.Id);
            Assert.Equal(request.Title, recipe.Title);
            Assert.Equal(request.Description, recipe.Description);
            Assert.Equal(request.Servings, recipe.Servings);
            Assert.Equal(request.PrepTimeMinutes, recipe.PrepTimeMinutes);
            Assert.Equal(request.CookTimeMinutes, recipe.CookTimeMinutes);
            Assert.NotEqual(default, recipe.CreatedAt);
            Assert.Equal(recipe.CreatedAt, recipe.UpdatedAt);
            Assert.Equal(
                request.Ingredients.Select(i => new GetRecipe.Ingredient(i.Name, i.Quantity, i.Unit)),
                recipe.Ingredients);
            Assert.Equal(request.Steps, recipe.Steps);
            Assert.Equal(["dinner", "quebecois"], recipe.Tags);
        }
        finally
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Recipes.Where(r => r.Id == id).ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task Returns_not_found_for_an_unknown_id()
    {
        var response = await _client.GetAsync($"/api/recipes/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Recipe.NotFound", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Returns_not_found_for_an_id_that_is_not_a_guid()
    {
        var response = await _client.GetAsync("/api/recipes/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
