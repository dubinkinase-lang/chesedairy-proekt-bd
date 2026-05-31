using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string ClientName { get; set; } = null!;

    public string ClientType { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Phone { get; set; }

    public decimal? DiscountPercent { get; set; }

    public int? Priority { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
