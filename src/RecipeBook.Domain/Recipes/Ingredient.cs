using RecipeBook.Domain.Common;

namespace RecipeBook.Domain.Recipes;

public sealed class Ingredient
{
    public const int NameMaxLength = 200;
    public const int UnitMaxLength = 50;

    private Ingredient() { }

    public string Name { get; private set; } = null!;
    public decimal? Quantity { get; private set; }
    public string? Unit { get; private set; }
    public int Position { get; internal set; }

    public static Ingredient Create(string name, decimal? quantity, string? unit)
    {
        if (quantity is <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        return new Ingredient
        {
            Name = Guard.RequiredText(name, NameMaxLength, nameof(Name)),
            Quantity = quantity,
            Unit = Guard.OptionalText(unit, UnitMaxLength, nameof(Unit))
        };
    }
}
