using System;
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

public static class DeleteRecipe
{
    public sealed record Command(Guid Id) : ICommand;

    internal sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapDelete("recipes/{id:guid}", async Task<Results<NoContent, ProblemHttpResult>> (
                    Guid id,
                    ICommandHandler<Command> handler,
                    CancellationToken cancellationToken) =>
            {
                var result = await handler.Handle(new Command(id), cancellationToken);

                return result.IsSuccess
                    ? TypedResults.NoContent()
                    : result.Error.ToProblem();
            })
                .WithName(nameof(DeleteRecipe))
                .WithTags(EndpointTags.Recipes)
                .WithSummary("Delete a recipe")
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);
    }

    internal sealed class Handler(AppDbContext db, TimeProvider clock) : ICommandHandler<Command>
    {
        public async Task<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            var recipe = await db.Recipes.SingleOrDefaultAsync(r => r.Id == command.Id, cancellationToken);
            if (recipe is null)
                return Error.NotFound("Recipe.NotFound", $"Recipe '{command.Id}' was not found.");

            recipe.Delete(clock.GetUtcNow());
            await db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
