using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProdBatchId { get; set; }

    public decimal Quantity { get; set; }

    public decimal PricePerKg { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ProductionBatch ProdBatch { get; set; } = null!;
}
