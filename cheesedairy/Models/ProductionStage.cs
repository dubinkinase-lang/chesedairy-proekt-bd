using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class ProductionStage
{
    public int StageId { get; set; }

    public int ProdBatchId { get; set; }

    public int StepId { get; set; }

    public DateTime ActualStart { get; set; }

    public DateTime? ActualEnd { get; set; }

    public decimal? ActualTemperature { get; set; }

    public string? Notes { get; set; }

    public virtual ProductionBatch ProdBatch { get; set; } = null!;

    public virtual RecipeStep Step { get; set; } = null!;
}
