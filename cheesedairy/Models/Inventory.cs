using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public string ItemType { get; set; } = null!;

    public int ReferenceId { get; set; }

    public decimal Quantity { get; set; }

    public string? Location { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public DateTime LastMovementDate { get; set; }
}
