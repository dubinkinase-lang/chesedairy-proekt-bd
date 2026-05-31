using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class ProductionBatch
{
    public int ProdBatchId { get; set; }

    public int RecipeId { get; set; }

    public DateTime StartDate { get; set; }

    public int ResponsibleCheesemakerId { get; set; }

    public decimal? OutputQuantity { get; set; }

    public DateTime? EndDate { get; set; }

    public string? ComplianceNotes { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<MaturationBatch> MaturationBatches { get; set; } = new List<MaturationBatch>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductionBatchMilkUsage> ProductionBatchMilkUsages { get; set; } = new List<ProductionBatchMilkUsage>();

    public virtual ICollection<ProductionStage> ProductionStages { get; set; } = new List<ProductionStage>();

    public virtual CheeseRecipe Recipe { get; set; } = null!;

    public virtual Employee ResponsibleCheesemaker { get; set; } = null!;

    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
