using GraphQL.DataAccess.Entity;

namespace GraphQL.DataAccess.Models;

/// <summary>Основные персональные данные водителя (п. 5 требований).</summary>
public class DriverPersonalInfo
{
    public long Id { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string LicenseNumber { get; set; } = null!;
    public string LicenseCategory { get; set; } = null!;
    public DateOnly? LicenseValidUntil { get; set; }
    public DateOnly? HiredOn { get; set; }
    public bool IsActive { get; set; }

    public string FullName =>
        string.Join(' ', new[] { LastName, FirstName, MiddleName }.Where(p => !string.IsNullOrWhiteSpace(p)));

    public static DriverPersonalInfo FromDriver(Driver driver) => new()
    {
        Id = driver.Id,
        LastName = driver.LastName,
        FirstName = driver.FirstName,
        MiddleName = driver.MiddleName,
        DateOfBirth = driver.DateOfBirth,
        Phone = driver.Phone,
        Email = driver.Email,
        LicenseNumber = driver.LicenseNumber,
        LicenseCategory = driver.LicenseCategory,
        LicenseValidUntil = driver.LicenseValidUntil,
        HiredOn = driver.HiredOn,
        IsActive = driver.IsActive
    };
}
