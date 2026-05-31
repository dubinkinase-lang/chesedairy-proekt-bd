using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class Sale
{
    public int SaleId { get; set; }

    public DateTime SaleDate { get; set; }

    public int EmployeeId { get; set; }

    public int? ClientId { get; set; }

    public string Channel { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public virtual Client? Client { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
