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

public static class ListRecipes
{
    public const int DefaultPageSize = 15;
    public const int MaxPageSize = 100;

    public sealed record Response(
        IReadOnlyList<Summary> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);

    public sealed record Summary(
        Guid Id,
        string Title,
        string? Description,
        int? Servings,
        int? PrepTimeMinutes,
        int? CookTimeMinutes,
        DateTimeOffset CreatedAt,
        IReadOnlyList<string> Tags);

    public sealed record Query(int Page, int PageSize) : IQuery<Response>;

    internal sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("recipes", async Task<Results<Ok<Response>, ProblemHttpResult>> (
                    int? page,
                    int? pageSize,
                    IQueryHandler<Query, Response> handler,
                    CancellationToken cancellationToken) =>
            {
                var query = new Query(page ?? 1, pageSize ?? DefaultPageSize);

                var result = await handler.Handle(query, cancellationToken);

                return result.IsSuccess
                    ? TypedResults.Ok(result.Value)
                    : result.Error.ToProblem();
            })
                .WithName(nameof(ListRecipes))
                .WithTags(EndpointTags.Recipes)
                .WithSummary("List recipes, newest first");
    }

    internal sealed class Handler(AppDbContext db) : IQueryHandler<Query, Response>
    {
        public async Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
            var page = Math.Clamp(query.Page, 1, int.MaxValue / pageSize);
            var totalCount = await db.Recipes.CountAsync(cancellationToken);

            var items = await db.Recipes
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new Summary(
                    r.Id,
                    r.Title,
                    r.Description,
                    r.Servings,
                    r.PrepTimeMinutes,
                    r.CookTimeMinutes,
                    r.CreatedAt,
                    r.Tags.ToList()))
                .ToListAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new Response(items, page, pageSize, totalCount, totalPages);
        }
    }
}
