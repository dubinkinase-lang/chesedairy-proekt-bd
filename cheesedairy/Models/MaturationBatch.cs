using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class MaturationBatch
{
    public int MaturationId { get; set; }

    public int ProdBatchId { get; set; }

    public int ChamberId { get; set; }

    public int ShelfNumber { get; set; }

    public DateOnly LayDate { get; set; }

    public DateOnly PlannedEndDate { get; set; }

    public DateOnly? ActualEndDate { get; set; }

    public string? CurrentStatus { get; set; }

    public virtual MaturationChamber Chamber { get; set; } = null!;

    public virtual ProductionBatch ProdBatch { get; set; } = null!;
}
