using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class MilkBatch
{
    public int BatchId { get; set; }

    public DateTime ReceiptDate { get; set; }

    public string SourceType { get; set; } = null!;

    public int? SourceAnimalId { get; set; }

    public int ResponsibleEmployeeId { get; set; }

    public decimal Temperature { get; set; }

    public decimal FatContent { get; set; }

    public decimal ProteinContent { get; set; }

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual ICollection<ProductionBatchMilkUsage> ProductionBatchMilkUsages { get; set; } = new List<ProductionBatchMilkUsage>();

    public virtual Employee ResponsibleEmployee { get; set; } = null!;

    public virtual Animal? SourceAnimal { get; set; }
}
