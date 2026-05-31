using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class MaturationChamber
{
    public int ChamberId { get; set; }

    public string ChamberName { get; set; } = null!;

    public decimal CapacityKg { get; set; }

    public decimal? CurrentTemperature { get; set; }

    public decimal? CurrentHumidity { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<MaturationBatch> MaturationBatches { get; set; } = new List<MaturationBatch>();
}
