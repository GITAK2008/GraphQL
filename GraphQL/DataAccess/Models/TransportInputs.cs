namespace GraphQL.DataAccess.Models;

public record CreateTripSheetInput(
    long VehicleId,
    long DriverId,
    DateOnly ServiceDate,
    DateTime DepartureAt,
    decimal OdometerStartKm,
    long? ClientId = null,
    string? SheetNumber = null,
    string? RouteDescription = null,
    string? Notes = null);

public record CloseTripSheetInput(
    long TripSheetId,
    decimal OdometerEndKm,
    decimal? FuelConsumedL = null,
    DateTime? ReturnAt = null);

public record CreateDriverInput(
    string LastName,
    string FirstName,
    string LicenseNumber,
    string LicenseCategory,
    string? MiddleName = null,
    DateOnly? DateOfBirth = null,
    string? Phone = null,
    string? Email = null,
    DateOnly? LicenseValidUntil = null,
    DateOnly? HiredOn = null);

public record CreateVehicleInput(
    string RegistrationNumber,
    string Make,
    string Model,
    string FuelType,
    short? ManufactureYear = null,
    string? Vin = null,
    string? VehicleType = null,
    decimal? FuelRateLPer100km = null,
    decimal? TankCapacityL = null);

public record CreateClientInput(
    string FullName,
    string? Phone = null,
    string? Email = null,
    string? Address = null);
