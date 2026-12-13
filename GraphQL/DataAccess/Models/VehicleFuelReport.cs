namespace GraphQL.DataAccess.Models;

/// <summary>Расход горючего по автомобилю за период (п. 4 требований).</summary>
public class VehicleFuelReport
{
    public long VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string FuelType { get; set; } = null!;
    public decimal? FuelRateLPer100km { get; set; }

    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }

    /// <summary>Фактический расход, а при отсутствии — расчётный по норме л/100 км.</summary>
    public decimal TotalFuelConsumedL { get; set; }

    public decimal? AvgConsumptionLPer100Km { get; set; }
}
