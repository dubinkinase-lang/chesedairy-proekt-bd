using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class ProductionBatchMilkUsage
{
    public int UsageId { get; set; }

    public int ProdBatchId { get; set; }

    public int MilkBatchId { get; set; }

    public decimal UsedVolume { get; set; }

    public virtual MilkBatch MilkBatch { get; set; } = null!;

    public virtual ProductionBatch ProdBatch { get; set; } = null!;
}
