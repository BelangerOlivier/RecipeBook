using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Domain.Recipes;

namespace RecipeBook.Api.Tests.Recipes;

/// <summary>Only rejected requests, so nothing is added to the seeded recipes.</summary>
[Collection(ApiCollection.Name)]
public sealed class CreateRecipeTests(RecipeBookApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Rejects_an_invalid_request()
    {
        var response = await _client.PostAsJsonAsync("/api/recipes", ValidRequest() with { Title = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problem.GetProperty("errors").EnumerateObject().Any());
    }

    [Fact]
    public async Task Rejects_a_null_ingredient()
    {
        var response = await _client.PostAsJsonAsync("/api/recipes", ValidRequest() with { Ingredients = [null!] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Domain.RuleViolation", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Rejects_too_many_ingredients_or_steps()
    {
        var ingredients = Enumerable.Repeat(new CreateRecipe.IngredientInput("Milk", 1, "cup"), Recipe.MaxIngredients + 1);
        var steps = Enumerable.Repeat("Whisk.", Recipe.MaxSteps + 1);

        var response = await _client.PostAsJsonAsync(
            "/api/recipes", ValidRequest() with { Ingredients = [.. ingredients], Steps = [.. steps] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = problem.GetProperty("errors").EnumerateObject().Select(e => e.Name.ToLowerInvariant()).Order();
        Assert.Equal(["ingredients", "steps"], errors);
    }

    [Fact]
    public async Task Rejects_too_many_tags()
    {
        var tags = Enumerable.Range(1, Recipe.MaxTags + 1).Select(i => $"tag {i}");

        var response = await _client.PostAsJsonAsync("/api/recipes", ValidRequest() with { Tags = [.. tags] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = problem.GetProperty("errors").EnumerateObject().Select(e => e.Name.ToLowerInvariant());
        Assert.Equal(["tags"], errors);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData(null)]
    [InlineData("a tag that is far too long to be accepted")]
    public async Task Rejects_an_invalid_tag(string? tag)
    {
        var response = await _client.PostAsJsonAsync("/api/recipes", ValidRequest() with { Tags = [tag!] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Domain.RuleViolation", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Reports_an_unreadable_body_as_problem_json()
    {
        var response = await _client.PostAsync(
            "/api/recipes", new StringContent("{", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Rejects_a_number_sent_as_a_string()
    {
        const string body = """{"title":"Recipe to reject","servings":"2","ingredients":[],"steps":[]}""";

        var response = await _client.PostAsync(
            "/api/recipes", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static CreateRecipe.Request ValidRequest() =>
        new("Recipe to reject", 2, [new("Milk", 1, "cup")], ["Whisk."]);
}
