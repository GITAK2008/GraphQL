namespace GraphQL.DataAccess.Models;

/// <summary>Справка по автомобилю (п. 3 требований).</summary>
public class VehicleReport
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

    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public decimal? AvgConsumptionLPer100Km { get; set; }

    public DateOnly? FirstUsedOn { get; set; }
    public DateOnly? LastUsedOn { get; set; }

    /// <summary>Все даты, когда автомобиль был задействован.</summary>
    public List<DateOnly> UsageDates { get; set; } = new();
}
