namespace GraphQL.DataAccess.Models;

/// <summary>Пробег заданного автомобиля за период (п. 4 требований).</summary>
public class VehicleMileageReport
{
    public long VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }

    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
}
