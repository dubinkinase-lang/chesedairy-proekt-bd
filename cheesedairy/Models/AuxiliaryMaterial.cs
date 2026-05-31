using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class AuxiliaryMaterial
{
    public int MaterialId { get; set; }

    public string MaterialName { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public int ShelfLifeDays { get; set; }

    public decimal CurrentStock { get; set; }

    public decimal MinStock { get; set; }
}
