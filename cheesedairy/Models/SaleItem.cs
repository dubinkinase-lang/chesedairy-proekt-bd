using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class SaleItem
{
    public int SaleItemId { get; set; }

    public int SaleId { get; set; }

    public int ProdBatchId { get; set; }

    public decimal Quantity { get; set; }

    public decimal PricePerKg { get; set; }

    public virtual ProductionBatch ProdBatch { get; set; } = null!;

    public virtual Sale Sale { get; set; } = null!;
}
