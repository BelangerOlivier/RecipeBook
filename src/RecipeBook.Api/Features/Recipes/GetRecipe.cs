using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

using RecipeBook.Api.Common.Endpoints;
using RecipeBook.Api.Common.Errors;
using RecipeBook.Api.Common.Messaging;
using RecipeBook.Api.Infrastructure;

namespace RecipeBook.Api.Features.Recipes;

public static class GetRecipe
{
    public sealed record Response(
        Guid Id,
        string Title,
        string? Description,
        int? Servings,
        int? PrepTimeMinutes,
        int? CookTimeMinutes,
        DateTimeOffset CreatedAt,
        DateTimeOffset UpdatedAt,
        IReadOnlyList<Ingredient> Ingredients,
        IReadOnlyList<string> Steps,
        IReadOnlyList<string> Tags);

    public sealed record Ingredient(string Name, decimal? Quantity, string? Unit);

    public sealed record Query(Guid Id) : IQuery<Response>;

    internal sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("recipes/{id:guid}", async Task<Results<Ok<Response>, ProblemHttpResult>> (
                    Guid id,
                    IQueryHandler<Query, Response> handler,
                    CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(new Query(id), cancellationToken);

                return result.IsSuccess
                    ? TypedResults.Ok(result.Value)
                    : result.Error.ToProblem();
            })
                .WithName(nameof(GetRecipe))
                .WithTags(EndpointTags.Recipes)
                .WithSummary("Get a recipe with its ingredients and steps")
                .ProducesProblem(StatusCodes.Status404NotFound);
    }

    internal sealed class Handler(AppDbContext db) : IQueryHandler<Query, Response>
    {
        public async Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var recipe = await db.Recipes
                .AsNoTracking()
                .Where(r => r.Id == query.Id)
                .Select(r => new Response(
                    r.Id,
                    r.Title,
                    r.Description,
                    r.Servings,
                    r.PrepTimeMinutes,
                    r.CookTimeMinutes,
                    r.CreatedAt,
                    r.UpdatedAt,
                    r.Ingredients
                        .OrderBy(i => i.Position)
                        .Select(i => new Ingredient(i.Name, i.Quantity, i.Unit))
                        .ToList(),
                    r.Steps
                        .OrderBy(s => s.Position)
                        .Select(s => s.Instruction)
                        .ToList(),
                    r.Tags.ToList()))
                .SingleOrDefaultAsync(cancellationToken);

            if (recipe is null)
                return Error.NotFound("Recipe.NotFound", $"Recipe '{query.Id}' was not found.");

            return recipe;
        }
    }
}
