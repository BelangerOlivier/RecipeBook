using System.Net.Http.Json;
using System.Text.Json;

namespace RecipeBook.Api.Tests;

[Collection(ApiCollection.Name)]
public sealed class OpenApiTests(RecipeBookApiFactory factory)
{
    [Fact]
    public async Task Gives_each_use_case_its_own_response_schema()
    {
        var document = await factory.CreateClient().GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var schemas = document.GetProperty("components").GetProperty("schemas");

        Assert.True(schemas.GetProperty("ListRecipesResponse").GetProperty("properties").TryGetProperty("items", out _));
        Assert.True(schemas.GetProperty("GetRecipeResponse").GetProperty("properties").TryGetProperty("steps", out _));
        Assert.True(schemas.GetProperty("CreateRecipeResponse").GetProperty("properties").TryGetProperty("id", out _));
        Assert.True(schemas.GetProperty("ListTagsResponse").GetProperty("properties").TryGetProperty("items", out _));
    }

    [Fact]
    public async Task Marks_optional_request_fields_as_optional_and_numbers_as_numbers()
    {
        var document = await factory.CreateClient().GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var schemas = document.GetProperty("components").GetProperty("schemas");

        foreach (var name in new[] { "CreateRecipeRequest", "UpdateRecipeRequest" })
        {
            var schema = schemas.GetProperty(name);
            var required = schema.GetProperty("required").EnumerateArray().Select(r => r.GetString()).Order();

            Assert.Equal(["ingredients", "servings", "steps", "title"], required);
            Assert.Equal("integer", schema.GetProperty("properties").GetProperty("servings").GetProperty("type").GetString());
        }
    }
}
