using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class MilkYield
{
    public int YieldId { get; set; }

    public int AnimalId { get; set; }

    public DateOnly YieldDate { get; set; }

    public decimal Volume { get; set; }

    public decimal FatContent { get; set; }

    public decimal ProteinContent { get; set; }

    public virtual Animal Animal { get; set; } = null!;
}
