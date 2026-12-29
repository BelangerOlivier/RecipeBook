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

namespace RecipeBook.Api.Features.Tags;

public static class ListTags
{
    public sealed record Response(IReadOnlyList<Summary> Items);

    public sealed record Summary(string Name, int RecipeCount);

    public sealed record Query : IQuery<Response>;

    internal sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("tags", async Task<Results<Ok<Response>, ProblemHttpResult>> (
                    IQueryHandler<Query, Response> handler,
                    CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(new Query(), cancellationToken);

                return result.IsSuccess
                    ? TypedResults.Ok(result.Value)
                    : result.Error.ToProblem();
            })
                .WithName(nameof(ListTags))
                .WithTags(EndpointTags.Tags)
                .WithSummary("List the tags in use, with the number of recipes for each");
    }

    internal sealed class Handler(AppDbContext db) : IQueryHandler<Query, Response>
    {
        public async Task<Result<Response>> Handle(Query query, CancellationToken cancellationToken)
        {
            var items = await db.Recipes
                .SelectMany(r => r.Tags)
                .GroupBy(tag => tag)
                .OrderBy(group => group.Key)
                .Select(group => new Summary(group.Key, group.Count()))
                .ToListAsync(cancellationToken);

            return new Response(items);
        }
    }
}
