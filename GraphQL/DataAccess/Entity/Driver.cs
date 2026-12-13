using System;
using System.Collections.Generic;

namespace GraphQL.DataAccess.Entity;

public partial class Driver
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

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TripSheet> TripSheets { get; set; } = new List<TripSheet>();
}
