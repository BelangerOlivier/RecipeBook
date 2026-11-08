using System.Collections.Generic;

namespace RecipeBook.Api.Features.Recipes;

public static class CreateRecipe
{
    public class Command
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PreparationTimeInMinutes { get; set; }
        public int CookingTimeInMinutes { get; set; }
        public int Servings { get; set; }
        public List<IngredientCommand> Ingredients { get; set; } = [];
        public List<CookingStepCommand> Steps { get; set; } = [];
        public List<string> Tags { get; set; } = [];
    }

    public class IngredientCommand
    {
        public string Name { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
    }

    public class CookingStepCommand
    {
        public int StepNumber { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    internal sealed class Handler : IRequestHandler<>
}
