using System.Net;
using System.Net.Http.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Tests.Recipes;

/// <summary>Reads the 20 sample recipes seeded at startup.</summary>
[Collection(ApiCollection.Name)]
public sealed class ListRecipesTests(RecipeBookApiFactory factory)
{
    private const int SeededCount = 20;

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public void Tests_use_their_own_database()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Equal("recipebook_test", db.Database.GetDbConnection().Database);
    }

    [Fact]
    public async Task Returns_the_first_15_recipes_by_default()
    {
        var response = await List("");

        Assert.Equal(15, response.Items.Count);
        Assert.Equal(1, response.Page);
        Assert.Equal(15, response.PageSize);
        Assert.Equal(SeededCount, response.TotalCount);
        Assert.Equal(2, response.TotalPages);
    }

    [Fact]
    public async Task Returns_the_remaining_recipes_on_the_second_page()
    {
        var first = await List("?page=1");
        var second = await List("?page=2");

        Assert.Equal(5, second.Items.Count);
        Assert.Equal(SeededCount, first.Items.Concat(second.Items).Select(r => r.Id).Distinct().Count());
    }

    [Fact]
    public async Task Returns_the_newest_recipes_first()
    {
        var response = await List("?pageSize=100");

        Assert.Equal(response.Items.OrderByDescending(r => r.CreatedAt), response.Items);
    }

    [Fact]
    public async Task Returns_the_tags_of_each_recipe()
    {
        var response = await List("?pageSize=100");

        var soup = Assert.Single(response.Items, r => r.Title == "French onion soup");
        Assert.Equal(["soup", "comfort food"], soup.Tags);
    }

    [Fact]
    public async Task Returns_no_items_past_the_last_page()
    {
        var response = await List("?page=3");

        Assert.Empty(response.Items);
        Assert.Equal(3, response.Page);
        Assert.Equal(SeededCount, response.TotalCount);
    }

    [Theory]
    [InlineData("?page=0", 1, 15, 15)]
    [InlineData("?page=-5", 1, 15, 15)]
    [InlineData("?pageSize=0", 1, 1, 1)]
    [InlineData("?pageSize=1000", 1, 100, SeededCount)]
    [InlineData("?page=2147483647", int.MaxValue / 15, 15, 0)]
    public async Task Clamps_out_of_range_values(string query, int page, int pageSize, int itemCount)
    {
        var response = await List(query);

        Assert.Equal(page, response.Page);
        Assert.Equal(pageSize, response.PageSize);
        Assert.Equal(itemCount, response.Items.Count);
    }

    [Theory]
    [InlineData("?page=abc")]
    [InlineData("?pageSize=abc")]
    public async Task Rejects_values_that_are_not_numbers(string query)
    {
        var response = await _client.GetAsync($"/api/recipes{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<ListRecipes.Response> List(string query)
    {
        var response = await _client.GetFromJsonAsync<ListRecipes.Response>($"/api/recipes{query}");

        return Assert.IsType<ListRecipes.Response>(response);
    }
}
