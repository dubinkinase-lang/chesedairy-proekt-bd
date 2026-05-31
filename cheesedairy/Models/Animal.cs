using System;
using System.Collections.Generic;

namespace cheesedairy.Models;

public partial class Animal
{
    public int AnimalId { get; set; }

    public string AnimalNumber { get; set; } = null!;

    public string Breed { get; set; } = null!;

    public DateTime BirthDate { get; set; }

    public int? MotherId { get; set; }

    public int? FatherId { get; set; }

    public string? BreedCharacteristics { get; set; }

    public string CurrentHealthStatus { get; set; } = null!;

    public virtual Animal? Father { get; set; }

    public virtual ICollection<Animal> InverseFather { get; set; } = new List<Animal>();

    public virtual ICollection<Animal> InverseMother { get; set; } = new List<Animal>();

    public virtual ICollection<MilkBatch> MilkBatches { get; set; } = new List<MilkBatch>();

    public virtual ICollection<MilkYield> MilkYields { get; set; } = new List<MilkYield>();

    public virtual Animal? Mother { get; set; }

    public virtual ICollection<VeterinaryRecord> VeterinaryRecords { get; set; } = new List<VeterinaryRecord>();
}
