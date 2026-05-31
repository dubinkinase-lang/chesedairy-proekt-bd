using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class RecipeIngredient
{
    public int IngredientId { get; set; }

    public int RecipeId { get; set; }

    public string IngredientName { get; set; } = null!;

    public decimal Proportion { get; set; }

    public string Unit { get; set; } = null!;

    public virtual CheeseRecipe Recipe { get; set; } = null!;
}
