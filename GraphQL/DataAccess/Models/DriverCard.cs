namespace GraphQL.DataAccess.Models;

/// <summary>Карточка водителя (п. 2 требований): личные данные + итоги за период.</summary>
public class DriverCard
{
    public DriverPersonalInfo Driver { get; set; } = null!;

    /// <summary>Начало периода выборки. null — без ограничения.</summary>
    public DateOnly? From { get; set; }

    /// <summary>Конец периода выборки. null — без ограничения.</summary>
    public DateOnly? To { get; set; }

    public int TripsCount { get; set; }
    public int WorkedDays { get; set; }
    public decimal WorkedHours { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public DateOnly? FirstTripDate { get; set; }
    public DateOnly? LastTripDate { get; set; }
}
