using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class AccessLog
{
    public long LogId { get; set; }

    public int EmployeeId { get; set; }

    public string EventType { get; set; } = null!;

    public DateTime EventTime { get; set; }

    public string? Location { get; set; }

    public string? Notes { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
