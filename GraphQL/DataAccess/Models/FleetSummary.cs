namespace GraphQL.DataAccess.Models;

/// <summary>Общий расход горючего и общий пробег за период (п. 6 требований).</summary>
public class FleetSummary
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }

    public int TripsCount { get; set; }
    public int VehiclesUsed { get; set; }
    public int DriversUsed { get; set; }

    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public decimal? AvgConsumptionLPer100Km { get; set; }
}
