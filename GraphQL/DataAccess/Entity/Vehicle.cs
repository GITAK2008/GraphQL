using System;
using System.Collections.Generic;

namespace GraphQL.DataAccess.Entity;

public partial class Vehicle
{
    public long Id { get; set; }

    public string RegistrationNumber { get; set; } = null!;

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public short? ManufactureYear { get; set; }

    public string? Vin { get; set; }

    public string? VehicleType { get; set; }

    public string FuelType { get; set; } = null!;

    public decimal? FuelRateLPer100km { get; set; }

    public decimal? TankCapacityL { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TripSheet> TripSheets { get; set; } = new List<TripSheet>();
}
