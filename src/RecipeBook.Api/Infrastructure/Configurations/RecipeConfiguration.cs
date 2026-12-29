using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using RecipeBook.Domain.Recipes;

namespace RecipeBook.Api.Infrastructure.Configurations;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Title).HasMaxLength(Recipe.TitleMaxLength).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(Recipe.DescriptionMaxLength);
        builder.HasIndex(r => r.CreatedAt);
        builder.PrimitiveCollection(r => r.Tags)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .ElementType(tag => tag.HasMaxLength(Recipe.TagMaxLength));
        builder.HasQueryFilter(r => !r.IsDeleted);
        
        builder.Property<uint>("Version").IsRowVersion();

        builder.OwnsMany(r => r.Ingredients, ingredient =>
        {
            ingredient.ToTable("RecipeIngredients");
            ingredient.Property(i => i.Name).HasMaxLength(Ingredient.NameMaxLength).IsRequired();
            ingredient.Property(i => i.Quantity).HasPrecision(10, 3);
            ingredient.Property(i => i.Unit).HasMaxLength(Ingredient.UnitMaxLength);
        });

        builder.OwnsMany(r => r.Steps, step =>
        {
            step.ToTable("RecipeSteps");
            step.Property(s => s.Instruction).HasMaxLength(RecipeStep.InstructionMaxLength).IsRequired();
        });
    }
}