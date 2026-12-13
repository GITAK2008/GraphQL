namespace GraphQL.DataAccess.Models;

/// <summary>Путевой лист с раскрытыми данными автомобиля, водителя и клиента.</summary>
public class TripSheetInfo
{
    public long Id { get; set; }
    public string SheetNumber { get; set; } = null!;
    public DateOnly ServiceDate { get; set; }

    public long VehicleId { get; set; }
    public string VehicleRegistrationNumber { get; set; } = null!;
    public string VehicleMake { get; set; } = null!;
    public string VehicleModel { get; set; } = null!;

    public long DriverId { get; set; }
    public string DriverFullName { get; set; } = null!;

    public long? ClientId { get; set; }
    public string? ClientName { get; set; }

    public DateTime DepartureAt { get; set; }
    public DateTime? ReturnAt { get; set; }

    public decimal OdometerStartKm { get; set; }
    public decimal? OdometerEndKm { get; set; }
    public decimal? MileageKm { get; set; }
    public decimal? FuelConsumedL { get; set; }

    public string? RouteDescription { get; set; }
    public string? Notes { get; set; }
}
