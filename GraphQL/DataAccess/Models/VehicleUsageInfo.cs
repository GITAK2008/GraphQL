namespace GraphQL.DataAccess.Models;

/// <summary>Автомобиль и даты, когда он был задействован (п. 5 требований).</summary>
public class VehicleUsageInfo
{
    public long Id { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public short? ManufactureYear { get; set; }
    public string? VehicleType { get; set; }
    public string FuelType { get; set; } = null!;
    public decimal? FuelRateLPer100km { get; set; }
    public decimal? TankCapacityL { get; set; }
    public bool IsActive { get; set; }

    public int TripsCount { get; set; }

    /// <summary>Уникальные даты выездов (по путевым листам), по возрастанию.</summary>
    public List<DateOnly> UsageDates { get; set; } = new();
}
