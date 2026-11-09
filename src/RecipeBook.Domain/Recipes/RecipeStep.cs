using RecipeBook.Domain.Common;

namespace RecipeBook.Domain.Recipes;

public sealed class RecipeStep
{
    public const int InstructionMaxLength = 2000;

    private RecipeStep() { }

    public string Instruction { get; private set; } = null!;
    public int Position { get; private set; }

    internal static RecipeStep Create(string instruction, int position)
    {
        return new RecipeStep
        {
            Instruction = Guard.RequiredText(instruction, InstructionMaxLength, nameof(Instruction)),
            Position = position
        };
    }
}
