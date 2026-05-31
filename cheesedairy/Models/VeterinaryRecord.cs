using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class VeterinaryRecord
{
    public int RecordId { get; set; }

    public int AnimalId { get; set; }

    public DateTime EventDate { get; set; }

    public string EventType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int VetEmployeeId { get; set; }

    public string? Result { get; set; }

    public virtual Animal Animal { get; set; } = null!;

    public virtual Employee VetEmployee { get; set; } = null!;
}
