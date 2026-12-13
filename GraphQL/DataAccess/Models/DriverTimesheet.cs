namespace GraphQL.DataAccess.Models;

/// <summary>Табель рабочего времени водителя за период (п. 6 требований).</summary>
public class DriverTimesheet
{
    public long DriverId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }

    public int DaysWorked { get; set; }
    public decimal HoursWorked { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }

    /// <summary>Разбивка по дням периода.</summary>
    public List<DriverWorkDay> Days { get; set; } = new();
}

/// <summary>Одна строка табеля — отработанный день.</summary>
public class DriverWorkDay
{
    public DateOnly Date { get; set; }
    public decimal Hours { get; set; }
    public int TripsCount { get; set; }
    public decimal MileageKm { get; set; }
}
