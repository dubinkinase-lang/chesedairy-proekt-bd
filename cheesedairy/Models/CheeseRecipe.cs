using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class CheeseRecipe
{
    public int RecipeId { get; set; }

    public string CheeseTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<ProductionBatch> ProductionBatches { get; set; } = new List<ProductionBatch>();

    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public virtual ICollection<RecipeStep> RecipeSteps { get; set; } = new List<RecipeStep>();
}
