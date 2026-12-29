using System;
using System.Collections.Generic;
using System.Linq;

using RecipeBook.Domain.Recipes;

namespace RecipeBook.Api.Infrastructure.Seeding;

/// <summary>Fake recipes for manual and automated testing.</summary>
public static class SampleRecipes
{
    /// <summary>Returns new instances, created one day apart, the last one a day before <paramref name="now"/>.</summary>
    public static IReadOnlyList<Recipe> Create(DateTimeOffset now)
    {
        Sample[] samples =
        [
            new("Pâté chinois", "Family classic: beef, corn and mashed potatoes.", 6, 30, 45,
                [new("Ground beef", 1, "lb"), new("Onion", 1), new("Cream-style corn", 1, "can"), new("Potatoes", 6), new("Butter", 2, "tbsp"), new("Milk", 0.5m, "cup")],
                [
                    "Boil the potatoes and mash them with the butter and milk.",
                    "Brown the beef with the chopped onion.",
                    "Layer beef, corn and mashed potatoes in a dish.",
                    "Bake at 375°F for 45 minutes."
                ],
                ["dinner", "comfort food", "quebecois"]),
            new("Tourtière", "Holiday meat pie, even better reheated the next day.", 8, 45, 60,
                [new("Ground pork", 1.5m, "lb"), new("Ground beef", 0.5m, "lb"), new("Onion", 1), new("Ground cloves", 0.25m, "tsp"), new("Cinnamon", 0.25m, "tsp"), new("Pie crust", 2)],
                [
                    "Simmer the meat, onion and spices with a little water for 30 minutes.",
                    "Let the filling cool.",
                    "Fill the bottom crust, cover with the top crust and cut a few slits.",
                    "Bake at 400°F for 60 minutes."
                ],
                ["dinner", "holiday", "quebecois"]),
            new("French onion soup", "Slowly caramelized onions under a layer of melted cheese.", 4, 20, 90,
                [new("Yellow onions", 6), new("Butter", 3, "tbsp"), new("Beef broth", 1.5m, "L"), new("Baguette slices", 8), new("Gruyère", 200, "g")],
                [
                    "Cook the sliced onions in butter over low heat until deep brown.",
                    "Add the broth and simmer for 30 minutes.",
                    "Ladle into bowls, top with bread and cheese, and broil until golden."
                ],
                ["soup", "comfort food"]),
            new("Split pea soup", null, 10, 15, 180,
                [new("Dried yellow split peas", 2, "cups"), new("Salted pork", 250, "g"), new("Carrots", 2), new("Onion", 1), new("Water", 2.5m, "L"), new("Bay leaf", 1)],
                [
                    "Rinse the peas.",
                    "Put everything in a large pot and bring to a boil.",
                    "Simmer for 3 hours, stirring now and then."
                ],
                ["soup", "quebecois"]),
            new("Caesar salad", "Crisp romaine with a garlicky dressing.", 4, 20, 0,
                [new("Romaine lettuce", 1, "head"), new("Parmesan", 60, "g"), new("Croutons", 1, "cup"), new("Mayonnaise", 0.333m, "cup"), new("Lemon juice", 2, "tbsp"), new("Garlic clove", 1)],
                [
                    "Whisk the mayonnaise, lemon juice and minced garlic.",
                    "Toss the lettuce with the dressing.",
                    "Top with croutons and shaved parmesan."
                ],
                ["salad", "quick"]),
            new("Creamy coleslaw", "Best after an hour in the fridge.", 8, 15, null,
                [new("Green cabbage", 0.5m), new("Carrots", 2), new("Mayonnaise", 0.5m, "cup"), new("Cider vinegar", 2, "tbsp"), new("Sugar", 1, "tbsp"), new("Salt and pepper")],
                [
                    "Shred the cabbage and grate the carrots.",
                    "Mix the dressing and toss with the vegetables.",
                    "Refrigerate before serving."
                ],
                ["salad", "side", "vegetarian"]),
            new("Buttermilk pancakes", "Weekend breakfast.", 4, 10, 20,
                [new("Flour", 2, "cups"), new("Sugar", 2, "tbsp"), new("Baking powder", 2, "tsp"), new("Baking soda", 0.5m, "tsp"), new("Buttermilk", 2, "cups"), new("Eggs", 2), new("Melted butter", 3, "tbsp")],
                [
                    "Mix the dry ingredients.",
                    "Stir in the buttermilk, eggs and butter until just combined.",
                    "Cook ladlefuls on a greased pan, flipping when bubbles appear."
                ],
                ["breakfast", "quick", "vegetarian"]),
            new("Cretons", "Pork spread for toast.", 12, 10, 75,
                [new("Ground pork", 1, "lb"), new("Onion", 1), new("Milk", 1, "cup"), new("Breadcrumbs", 0.5m, "cup"), new("Allspice", 0.25m, "tsp"), new("Salt")],
                [
                    "Combine everything in a saucepan.",
                    "Simmer uncovered for 75 minutes, stirring often.",
                    "Pour into containers and chill."
                ],
                ["breakfast", "quebecois"]),
            new("Spaghetti with meat sauce", "A big batch that freezes well.", 12, 30, 150,
                [new("Ground beef", 2, "lb"), new("Onions", 2), new("Celery stalks", 3), new("Green bell pepper", 1), new("Crushed tomatoes", 2, "cans"), new("Tomato paste", 1, "can"), new("Dried oregano", 1, "tbsp"), new("Spaghetti", 900, "g")],
                [
                    "Brown the beef in a large pot.",
                    "Add the chopped vegetables and cook for 10 minutes.",
                    "Add the tomatoes, tomato paste and oregano, then simmer for 2 hours.",
                    "Cook the spaghetti and serve with the sauce."
                ],
                ["dinner", "freezer friendly"]),
            new("Roast chicken with vegetables", null, 4, 20, 80,
                [new("Whole chicken", 1), new("Potatoes", 4), new("Carrots", 4), new("Olive oil", 2, "tbsp"), new("Thyme"), new("Lemon", 1)],
                [
                    "Put the vegetables in a roasting pan and set the chicken on top.",
                    "Rub with oil and thyme, and place the lemon inside the chicken.",
                    "Roast at 400°F for 80 minutes."
                ],
                ["dinner"]),
            new("Salmon with maple glaze", "Ready in half an hour.", 2, 10, 15,
                [new("Salmon fillets", 2), new("Maple syrup", 3, "tbsp"), new("Soy sauce", 2, "tbsp"), new("Garlic clove", 1)],
                [
                    "Mix the syrup, soy sauce and minced garlic.",
                    "Pour over the salmon on a lined tray.",
                    "Bake at 425°F for 12 to 15 minutes."
                ],
                ["dinner", "quick", "fish"]),
            new("Vegetable stir-fry", "Use whatever is left in the fridge.", 3, 15, 10,
                [new("Mixed vegetables", 6, "cups"), new("Firm tofu", 350, "g"), new("Soy sauce", 3, "tbsp"), new("Fresh ginger", 1, "tbsp"), new("Sesame oil")],
                [
                    "Fry the tofu until golden and set aside.",
                    "Stir-fry the vegetables with the ginger.",
                    "Add the tofu and soy sauce, then drizzle with sesame oil."
                ],
                ["dinner", "quick", "vegetarian"]),
            new("Shepherd's pie with lentils", "Meatless version for busy weeknights.", 6, null, 50,
                [new("Cooked lentils", 3, "cups"), new("Frozen peas", 1, "cup"), new("Tomato sauce", 1, "cup"), new("Sweet potatoes", 4)],
                [
                    "Mash the cooked sweet potatoes.",
                    "Mix the lentils, peas and tomato sauce in a dish.",
                    "Spread the mash on top and bake at 375°F for 25 minutes."
                ],
                ["dinner", "vegetarian"]),
            new("Sourdough bread", "Two days from starter to loaf.", 10, 2 * 24 * 60, 45,
                [new("Bread flour", 500, "g"), new("Water", 360, "g"), new("Active sourdough starter", 100, "g"), new("Salt", 10, "g")],
                [
                    "Mix the flour and water and rest for 1 hour.",
                    "Add the starter and salt, then fold every 30 minutes for 2 hours.",
                    "Shape and proof overnight in the fridge.",
                    "Bake in a covered pot at 475°F for 45 minutes."
                ],
                ["bread", "vegetarian"]),
            new("Garlic mashed potatoes", null, 6, 15, 25,
                [new("Potatoes", 2, "lb"), new("Garlic cloves", 4), new("Butter", 0.25m, "cup"), new("Warm milk", 0.75m, "cup")],
                [
                    "Boil the potatoes with the garlic until tender.",
                    "Mash with the butter and milk."
                ],
                ["side", "vegetarian"]),
            new("Sugar pie", "Very sweet, so cut small slices.", 8, 15, 40,
                [new("Pie crust", 1), new("Brown sugar", 2, "cups"), new("Heavy cream", 1, "cup"), new("Flour", 3, "tbsp"), new("Eggs", 1)],
                [
                    "Whisk the sugar, flour, cream and egg.",
                    "Pour into the crust.",
                    "Bake at 375°F for 40 minutes and let set before slicing."
                ],
                ["dessert", "holiday", "quebecois"]),
            new("Chocolate chip cookies", "Makes two dozen.", 24, 15, 12,
                [new("Butter", 1, "cup"), new("Brown sugar", 1, "cup"), new("White sugar", 0.5m, "cup"), new("Eggs", 2), new("Flour", 2.25m, "cups"), new("Baking soda", 1, "tsp"), new("Chocolate chips", 2, "cups")],
                [
                    "Cream the butter and sugars, then add the eggs.",
                    "Stir in the flour and baking soda, then the chocolate chips.",
                    "Drop spoonfuls on a tray and bake at 350°F for 12 minutes."
                ],
                ["dessert", "snack"]),
            new("Maple crème brûlée", null, 4, 15, 40,
                [new("Heavy cream", 2, "cups"), new("Egg yolks", 5), new("Maple syrup", 0.333m, "cup"), new("Sugar", 4, "tsp")],
                [
                    "Whisk the yolks and syrup, then add the warm cream.",
                    "Bake in ramekins in a water bath at 300°F for 40 minutes.",
                    "Chill, sprinkle with sugar and caramelize."
                ],
                ["dessert"]),
            new("Strawberry smoothie", "A quick snack for one.", 1, 5, null,
                [new("Frozen strawberries", 1, "cup"), new("Banana", 1), new("Yogurt", 0.5m, "cup"), new("Milk", 0.5m, "cup")],
                ["Blend everything until smooth."],
                ["drink", "snack", "quick"]),
            new("Mulled apple cider", "Fills the house with a holiday smell.", 8, 5, 30,
                [new("Apple cider", 2, "L"), new("Cinnamon sticks", 3), new("Whole cloves", 8), new("Orange", 1)],
                [
                    "Slice the orange.",
                    "Heat everything gently for 30 minutes without boiling.",
                    "Strain and serve warm."
                ],
                ["drink", "holiday"])
        ];

        return samples.Select((sample, index) => sample.ToRecipe(now.AddDays(index - samples.Length))).ToList();
    }

    private sealed record Sample(
        string Title,
        string? Description,
        int Servings,
        int? PrepTimeMinutes,
        int? CookTimeMinutes,
        Item[] Ingredients,
        string[] Steps,
        string[] Tags)
    {
        public Recipe ToRecipe(DateTimeOffset createdAt)
        {
            var recipe = Recipe.Create(Title, Description, Servings, PrepTimeMinutes, CookTimeMinutes, createdAt);
            recipe.SetIngredients(Ingredients.Select(i => Ingredient.Create(i.Name, i.Quantity, i.Unit)));
            recipe.SetSteps(Steps);
            recipe.SetTags(Tags);
            return recipe;
        }
    }

    private sealed record Item(string Name, decimal? Quantity = null, string? Unit = null);
}
