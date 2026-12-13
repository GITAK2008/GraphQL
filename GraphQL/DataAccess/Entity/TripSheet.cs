using System;
using System.Collections.Generic;

namespace GraphQL.DataAccess.Entity;

public partial class TripSheet
{
    public long Id { get; set; }

    public string SheetNumber { get; set; } = null!;

    public DateOnly ServiceDate { get; set; }

    public long VehicleId { get; set; }

    public long DriverId { get; set; }

    public long? ClientId { get; set; }

    public DateTime DepartureAt { get; set; }

    public DateTime? ReturnAt { get; set; }

    public decimal OdometerStartKm { get; set; }

    public decimal? OdometerEndKm { get; set; }

    public decimal? FuelConsumedL { get; set; }

    public string? RouteDescription { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Client? Client { get; set; }

    public virtual Driver Driver { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
