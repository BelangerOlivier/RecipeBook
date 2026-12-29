using RecipeBook.Domain.Common;

namespace RecipeBook.Domain.Recipes;

public sealed class Recipe : Entity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int MaxServings = 100;
    public const int MaxMinutes = 7 * 24 * 60;
    public const int MaxIngredients = 100;
    public const int MaxSteps = 100;
    public const int MaxTags = 10;
    public const int TagMaxLength = 30;

    private readonly List<Ingredient> _ingredients = [];
    private readonly List<RecipeStep> _steps = [];
    private readonly List<string> _tags = [];

    private Recipe() { }

    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public int? Servings { get; private set; }
    public int? PrepTimeMinutes { get; private set; }
    public int? CookTimeMinutes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }

    public IReadOnlyList<Ingredient> Ingredients => _ingredients;
    public IReadOnlyList<RecipeStep> Steps => _steps;
    public IReadOnlyList<string> Tags => _tags;

    public static Recipe Create(
        string title, string? description, int servings,
        int? prepTimeMinutes, int? cookTimeMinutes, DateTimeOffset now
    )
    {
        var recipe = new Recipe { CreatedAt = now };
        recipe.UpdateDetails(title, description, servings, prepTimeMinutes, cookTimeMinutes, now);
        return recipe;
    }

    public void UpdateDetails(
        string title, string? description, int servings,
        int? prepTimeMinutes, int? cookTimeMinutes, DateTimeOffset now
    )
    {
        Title = Guard.RequiredText(title, TitleMaxLength, nameof(Title));
        Description = Guard.OptionalText(description, DescriptionMaxLength, nameof(Description));
        Servings = Guard.InRange(servings, 0, MaxServings, nameof(Servings));
        PrepTimeMinutes = Guard.InRange(prepTimeMinutes, 0, MaxMinutes, nameof(PrepTimeMinutes));
        CookTimeMinutes = Guard.InRange(cookTimeMinutes, 0, MaxMinutes, nameof(CookTimeMinutes));
        UpdatedAt = now;
    }

    public void Delete(DateTimeOffset now)
    {
        if (IsDeleted)
            throw new DomainException("Recipe is already deleted.");

        IsDeleted = true;
        DeletedAt = now;
    }

    public void SetIngredients(IEnumerable<Ingredient> ingredients)
    {
        var items = ingredients.ToList();
        if (items.Count > MaxIngredients)
            throw new DomainException($"A recipe can have at most {MaxIngredients} ingredients.");

        _ingredients.Clear();
        var position = 1;
        foreach (var ingredient in items)
        {
            ingredient.Position = position++;
            _ingredients.Add(ingredient);
        }
    }

    public void SetSteps(IEnumerable<string> instructions)
    {
        var items = instructions.ToList();
        if (items.Count > MaxSteps)
            throw new DomainException($"A recipe can have at most {MaxSteps} steps.");

        _steps.Clear();
        var position = 1;
        foreach (var instruction in items)
        {
            _steps.Add(RecipeStep.Create(instruction, position++));
        }
    }

    public void SetTags(IEnumerable<string> tags)
    {
        var items = tags
            .Select(tag => Guard.RequiredText(tag, TagMaxLength, "Tag").ToLowerInvariant())
            .Distinct()
            .ToList();
        if (items.Count > MaxTags)
            throw new DomainException($"A recipe can have at most {MaxTags} tags.");

        _tags.Clear();
        _tags.AddRange(items);
    }
}
