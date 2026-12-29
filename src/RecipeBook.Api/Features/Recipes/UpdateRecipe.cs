using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
using RecipeBook.Domain.Recipes;

namespace RecipeBook.Api.Features.Recipes;

public static class UpdateRecipe
{
    public sealed record Request(
        [Required, StringLength(Recipe.TitleMaxLength)] string Title,
        [Range(0, Recipe.MaxServings)] int Servings,
        [Required, MaxLength(Recipe.MaxIngredients)] IReadOnlyList<IngredientInput> Ingredients,
        [Required, MaxLength(Recipe.MaxSteps)] IReadOnlyList<string> Steps,
        [StringLength(Recipe.DescriptionMaxLength)] string? Description = null,
        [Range(0, Recipe.MaxMinutes)] int? PrepTimeMinutes = null,
        [Range(0, Recipe.MaxMinutes)] int? CookTimeMinutes = null,
        [MaxLength(Recipe.MaxTags)] IReadOnlyList<string>? Tags = null);

    public sealed record IngredientInput(
        [Required, StringLength(Ingredient.NameMaxLength)] string Name,
        [Range(0.001, 1_000_000)] decimal? Quantity = null,
        [StringLength(Ingredient.UnitMaxLength)] string? Unit = null);

    public sealed record Command(
        Guid Id,
        string Title,
        string? Description,
        int Servings,
        int? PrepTimeMinutes,
        int? CookTimeMinutes,
        IReadOnlyList<IngredientInput> Ingredients,
        IReadOnlyList<string> Steps,
        IReadOnlyList<string>? Tags) : ICommand;

    internal sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPut("recipes/{id:guid}", async Task<Results<NoContent, ProblemHttpResult>> (
                    Guid id,
                    Request request,
                    ICommandHandler<Command> handler,
                    CancellationToken cancellationToken) =>
            {
                var command = new Command(
                    id,
                    request.Title,
                    request.Description,
                    request.Servings,
                    request.PrepTimeMinutes,
                    request.CookTimeMinutes,
                    request.Ingredients,
                    request.Steps,
                    request.Tags);

                var result = await handler.Handle(command, cancellationToken);

                return result.IsSuccess
                    ? TypedResults.NoContent()
                    : result.Error.ToProblem();
            })
                .WithName(nameof(UpdateRecipe))
                .WithTags(EndpointTags.Recipes)
                .WithSummary("Replace a recipe, including its ingredients and steps")
                .ProducesValidationProblem()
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

            recipe.UpdateDetails(
                command.Title,
                command.Description,
                command.Servings,
                command.PrepTimeMinutes,
                command.CookTimeMinutes,
                clock.GetUtcNow());

            recipe.SetIngredients(command.Ingredients.Select(i => Ingredient.Create(i?.Name!, i?.Quantity, i?.Unit)));
            recipe.SetSteps(command.Steps);
            recipe.SetTags(command.Tags ?? []);

            await db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
