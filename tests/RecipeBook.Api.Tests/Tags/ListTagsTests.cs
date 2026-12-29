using System.Net.Http.Json;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Features.Recipes;
using RecipeBook.Api.Features.Tags;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Tests.Tags;

/// <summary>Uses tag names that no sample recipe has, and removes the recipes it adds.</summary>
[Collection(ApiCollection.Name)]
public sealed class ListTagsTests(RecipeBookApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Returns_the_tags_of_the_sample_recipes_with_their_counts()
    {
        var tags = await List();

        Assert.Contains(new ListTags.Summary("dessert", 3), tags);
        Assert.Contains(new ListTags.Summary("quebecois", 5), tags);
    }

    [Fact]
    public async Task Returns_each_tag_once_sorted_by_name()
    {
        var names = (await List()).Select(t => t.Name).ToList();

        Assert.Equal(names.Distinct().Order(StringComparer.Ordinal), names);
    }

    [Fact]
    public async Task Leaves_out_deleted_recipes()
    {
        var ids = new List<Guid>();

        try
        {
            ids.Add(await Create("list-shared", "list-kept"));
            ids.Add(await Create("List-Shared", "list-removed"));
            Assert.Contains(new ListTags.Summary("list-shared", 2), await List());

            await _client.DeleteAsync($"/api/recipes/{ids[1]}");

            var tags = await List();
            Assert.Contains(new ListTags.Summary("list-shared", 1), tags);
            Assert.Contains(new ListTags.Summary("list-kept", 1), tags);
            Assert.DoesNotContain(tags, t => t.Name == "list-removed");
        }
        finally
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Recipes.IgnoreQueryFilters().Where(r => ids.Contains(r.Id)).ExecuteDeleteAsync();
        }
    }

    private async Task<Guid> Create(params string[] tags)
    {
        var request = new CreateRecipe.Request("Tagged recipe", 2, [], [], Tags: tags);

        var response = await _client.PostAsJsonAsync("/api/recipes", request);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<CreateRecipe.Response>())!.Id;
    }

    private async Task<IReadOnlyList<ListTags.Summary>> List() =>
        (await _client.GetFromJsonAsync<ListTags.Response>("/api/tags"))!.Items;
}
