using GraphQL.DataAccess.Entity;
using GraphQL.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class DriverRepository
    {
        private readonly TransportDbContext _context;

        public DriverRepository(TransportDbContext context)
        {
            _context = context;
        }

        /// <summary>Общий список водителей с персональными данными (п. 5).</summary>
        public List<DriverPersonalInfo> GetAllPersonal()
        {
            return _context.Drivers.AsNoTracking()
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .Select(d => new DriverPersonalInfo
                {
                    Id = d.Id,
                    LastName = d.LastName,
                    FirstName = d.FirstName,
                    MiddleName = d.MiddleName,
                    DateOfBirth = d.DateOfBirth,
                    Phone = d.Phone,
                    Email = d.Email,
                    LicenseNumber = d.LicenseNumber,
                    LicenseCategory = d.LicenseCategory,
                    LicenseValidUntil = d.LicenseValidUntil,
                    HiredOn = d.HiredOn,
                    IsActive = d.IsActive
                })
                .ToList();
        }

        public async Task<Driver?> GetByIdAsync(long id)
        {
            return await _context.Drivers.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Driver> CreateAsync(Driver driver)
        {
            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();
            return driver;
        }

        public async Task<Driver?> DeleteAsync(long id)
        {
            var driver = await _context.Drivers.FindAsync(id);
            if (driver == null) return null;

            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();
            return driver;
        }

        /// <summary>Карточка водителя с итогами за период (п. 2).</summary>
        public async Task<DriverCard?> GetCardAsync(long id, DateOnly? from, DateOnly? to)
        {
            var driver = await _context.Drivers.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
            if (driver == null) return null;

            var query = _context.TripSheets.AsNoTracking().Where(t => t.DriverId == id);
            if (from.HasValue) query = query.Where(t => t.ServiceDate >= from.Value);
            if (to.HasValue) query = query.Where(t => t.ServiceDate <= to.Value);

            var trips = await query
                .Select(t => new
                {
                    t.ServiceDate,
                    t.DepartureAt,
                    t.ReturnAt,
                    t.OdometerStartKm,
                    t.OdometerEndKm,
                    t.FuelConsumedL,
                    FuelRate = t.Vehicle.FuelRateLPer100km
                })
                .ToListAsync();

            decimal mileage = 0m;
            decimal fuel = 0m;
            decimal hours = 0m;

            foreach (var trip in trips)
            {
                mileage += trip.OdometerEndKm.HasValue
                    ? trip.OdometerEndKm.Value - trip.OdometerStartKm
                    : 0m;

                fuel += trip.FuelConsumedL ?? (trip.OdometerEndKm.HasValue
                    ? (trip.OdometerEndKm.Value - trip.OdometerStartKm) * (trip.FuelRate ?? 0m) / 100m
                    : 0m);

                if (trip.ReturnAt.HasValue)
                    hours += (decimal)(trip.ReturnAt.Value - trip.DepartureAt).TotalHours;
            }

            return new DriverCard
            {
                Driver = DriverPersonalInfo.FromDriver(driver),
                From = from,
                To = to,
                TripsCount = trips.Count,
                WorkedDays = trips.Select(t => t.ServiceDate).Distinct().Count(),
                WorkedHours = Math.Round(hours, 2),
                TotalMileageKm = Math.Round(mileage, 1),
                TotalFuelConsumedL = Math.Round(fuel, 2),
                FirstTripDate = trips.Count == 0 ? null : trips.Min(t => t.ServiceDate),
                LastTripDate = trips.Count == 0 ? null : trips.Max(t => t.ServiceDate)
            };
        }

        /// <summary>Табель рабочего времени по водителям за период (п. 6).</summary>
        public async Task<List<DriverTimesheet>> GetTimesheetsAsync(DateOnly from, DateOnly to, long? driverId = null)
        {
            var driversQuery = _context.Drivers.AsNoTracking();
            if (driverId.HasValue) driversQuery = driversQuery.Where(d => d.Id == driverId.Value);

            var drivers = await driversQuery
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .Select(d => new { d.Id, d.LastName, d.FirstName, d.MiddleName })
                .ToListAsync();

            var tripsQuery = _context.TripSheets.AsNoTracking()
                .Where(t => t.ServiceDate >= from && t.ServiceDate <= to);
            if (driverId.HasValue) tripsQuery = tripsQuery.Where(t => t.DriverId == driverId.Value);

            var trips = await tripsQuery
                .Select(t => new
                {
                    t.DriverId,
                    t.ServiceDate,
                    t.DepartureAt,
                    t.ReturnAt,
                    t.OdometerStartKm,
                    t.OdometerEndKm
                })
                .ToListAsync();

            var tripsByDriver = trips
                .GroupBy(t => t.DriverId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<DriverTimesheet>(drivers.Count);

            foreach (var driver in drivers)
            {
                tripsByDriver.TryGetValue(driver.Id, out var driverTrips);
                driverTrips ??= new();

                var days = driverTrips
                    .GroupBy(t => t.ServiceDate)
                    .OrderBy(g => g.Key)
                    .Select(g => new DriverWorkDay
                    {
                        Date = g.Key,
                        TripsCount = g.Count(),
                        Hours = Math.Round(g.Sum(t => t.ReturnAt.HasValue
                            ? (decimal)(t.ReturnAt.Value - t.DepartureAt).TotalHours
                            : 0m), 2),
                        MileageKm = Math.Round(g.Sum(t => t.OdometerEndKm.HasValue
                            ? t.OdometerEndKm.Value - t.OdometerStartKm
                            : 0m), 1)
                    })
                    .ToList();

                result.Add(new DriverTimesheet
                {
                    DriverId = driver.Id,
                    FullName = string.Join(' ', new[] { driver.LastName, driver.FirstName, driver.MiddleName }
                        .Where(p => !string.IsNullOrWhiteSpace(p))),
                    From = from,
                    To = to,
                    DaysWorked = days.Count,
                    HoursWorked = Math.Round(days.Sum(d => d.Hours), 2),
                    TripsCount = driverTrips.Count,
                    TotalMileageKm = Math.Round(days.Sum(d => d.MileageKm), 1),
                    Days = days
                });
            }

            return result;
        }
    }
}
