namespace RecipeBook.Domain.Common;

internal static class Guard
{
    public static string RequiredText(string? value, int maxLength, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{field} is required.");

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new DomainException($"{field} must be at most {maxLength} characters.");

        return trimmed;
    }

    public static string? OptionalText(string? value, int maxLength, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return RequiredText(value, maxLength, field);
    }

    public static int InRange(int value, int min, int max, string field)
    {
        if (value < min || value > max)
            throw new DomainException($"{field} must be between {min} and {max}.");

        return value;
    }

    public static int? InRange(int? value, int min, int max, string field)
    {
        if (value is null)
            return null;

        return InRange(value.Value, min, max, field);
    }
}
