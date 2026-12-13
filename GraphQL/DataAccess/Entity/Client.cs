using System;
using System.Collections.Generic;

namespace GraphQL.DataAccess.Entity;

public partial class Client
{
    public long Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<TripSheet> TripSheets { get; set; } = new List<TripSheet>();
}
