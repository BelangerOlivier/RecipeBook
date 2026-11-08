namespace RecipeBook.Domain.Recipes;

public class RecipeStep
{
    public Guid Id { get; set; }

    public Guid RecipeId { get; set; }

    public int StepNumber { get; set; }

    public string Description { get; set; } = string.Empty;
}
