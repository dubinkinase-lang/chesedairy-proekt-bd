using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class RecipeStep
{
    public int StepId { get; set; }

    public int RecipeId { get; set; }

    public int StepNumber { get; set; }

    public string StepName { get; set; } = null!;

    public int DurationMinutes { get; set; }

    public decimal? TemperatureMin { get; set; }

    public decimal? TemperatureMax { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<ProductionStage> ProductionStages { get; set; } = new List<ProductionStage>();

    public virtual CheeseRecipe Recipe { get; set; } = null!;
}
