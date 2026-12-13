using System.Linq.Expressions;
using GraphQL.DataAccess.Entity;
using GraphQL.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class TripSheetRepository
    {
        private readonly TransportDbContext _context;

        public TripSheetRepository(TransportDbContext context)
        {
            _context = context;
        }

        private static Expression<Func<TripSheet, TripSheetInfo>> InfoProjection() => t => new TripSheetInfo
        {
            Id = t.Id,
            SheetNumber = t.SheetNumber,
            ServiceDate = t.ServiceDate,
            VehicleId = t.VehicleId,
            VehicleRegistrationNumber = t.Vehicle.RegistrationNumber,
            VehicleMake = t.Vehicle.Make,
            VehicleModel = t.Vehicle.Model,
            DriverId = t.DriverId,
            DriverFullName = t.Driver.LastName + " " + t.Driver.FirstName
                + (t.Driver.MiddleName == null ? "" : " " + t.Driver.MiddleName),
            ClientId = t.ClientId,
            ClientName = t.Client == null ? null : t.Client.FullName,
            DepartureAt = t.DepartureAt,
            ReturnAt = t.ReturnAt,
            OdometerStartKm = t.OdometerStartKm,
            OdometerEndKm = t.OdometerEndKm,
            MileageKm = t.OdometerEndKm == null ? null : t.OdometerEndKm.Value - t.OdometerStartKm,
            FuelConsumedL = t.FuelConsumedL,
            RouteDescription = t.RouteDescription,
            Notes = t.Notes
        };

        public List<TripSheetInfo> GetAll()
        {
            return _context.TripSheets.AsNoTracking()
                .OrderByDescending(t => t.ServiceDate)
                .ThenBy(t => t.SheetNumber)
                .Select(InfoProjection())
                .ToList();
        }

        public async Task<TripSheetInfo?> GetInfoByIdAsync(long id)
        {
            return await _context.TripSheets.AsNoTracking()
                .Where(t => t.Id == id)
                .Select(InfoProjection())
                .FirstOrDefaultAsync();
        }

        /// <summary>Путевые листы на заданную дату (п. 6).</summary>
        public List<TripSheetInfo> GetByDate(DateOnly date)
        {
            return _context.TripSheets.AsNoTracking()
                .Where(t => t.ServiceDate == date)
                .OrderBy(t => t.DepartureAt)
                .Select(InfoProjection())
                .ToList();
        }

        public List<TripSheetInfo> GetByVehiclePeriod(long vehicleId, DateOnly from, DateOnly to)
        {
            return _context.TripSheets.AsNoTracking()
                .Where(t => t.VehicleId == vehicleId && t.ServiceDate >= from && t.ServiceDate <= to)
                .OrderBy(t => t.ServiceDate)
                .ThenBy(t => t.DepartureAt)
                .Select(InfoProjection())
                .ToList();
        }

        public async Task<TripSheet?> GetTrackedByIdAsync(long id)
        {
            return await _context.TripSheets.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<int> CountByDateAsync(DateOnly date)
        {
            return await _context.TripSheets.CountAsync(t => t.ServiceDate == date);
        }

        public async Task<bool> SheetNumberExistsAsync(string sheetNumber)
        {
            return await _context.TripSheets.AnyAsync(t => t.SheetNumber == sheetNumber);
        }

        public async Task<TripSheet> CreateAsync(TripSheet sheet)
        {
            _context.TripSheets.Add(sheet);
            await _context.SaveChangesAsync();
            return sheet;
        }

        /// <summary>Закрытие путевого листа: конечный одометр, возврат, расход топлива.</summary>
        public async Task<TripSheet> CloseAsync(TripSheet sheet, decimal odometerEndKm, decimal? fuelConsumedL, DateTime? returnAtUtc)
        {
            sheet.OdometerEndKm = odometerEndKm;
            sheet.ReturnAt = returnAtUtc;

            if (fuelConsumedL.HasValue)
            {
                sheet.FuelConsumedL = fuelConsumedL;
            }
            else
            {
                var rate = await _context.Vehicles.AsNoTracking()
                    .Where(v => v.Id == sheet.VehicleId)
                    .Select(v => v.FuelRateLPer100km)
                    .FirstOrDefaultAsync();

                if (rate.HasValue)
                    sheet.FuelConsumedL = Math.Round((odometerEndKm - sheet.OdometerStartKm) * rate.Value / 100m, 2);
            }

            await _context.SaveChangesAsync();
            return sheet;
        }

        public async Task<TripSheet?> DeleteAsync(long id)
        {
            var sheet = await _context.TripSheets.FindAsync(id);
            if (sheet == null) return null;

            _context.TripSheets.Remove(sheet);
            await _context.SaveChangesAsync();
            return sheet;
        }

        /// <summary>Общий расход горючего и общий пробег за период (п. 6).</summary>
        public async Task<FleetSummary> GetFleetSummaryAsync(DateOnly from, DateOnly to)
        {
            var query = _context.TripSheets.AsNoTracking()
                .Where(t => t.ServiceDate >= from && t.ServiceDate <= to);

            var tripsCount = await query.CountAsync();
            var vehiclesUsed = await query.Select(t => t.VehicleId).Distinct().CountAsync();
            var driversUsed = await query.Select(t => t.DriverId).Distinct().CountAsync();

            var totalMileage = await query.SumAsync(t => (decimal?)(t.OdometerEndKm.HasValue
                ? t.OdometerEndKm.Value - t.OdometerStartKm
                : 0m)) ?? 0m;

            var totalFuel = await _context.TripSheets.AsNoTracking()
                .Where(t => t.ServiceDate >= from && t.ServiceDate <= to)
                .Join(
                    _context.Vehicles.AsNoTracking(),
                    t => t.VehicleId,
                    v => v.Id,
                    (t, v) => (decimal?)(t.FuelConsumedL ?? (t.OdometerEndKm.HasValue
                        ? (t.OdometerEndKm.Value - t.OdometerStartKm) * (v.FuelRateLPer100km ?? 0m) / 100m
                        : 0m)))
                .SumAsync() ?? 0m;

            totalMileage = Math.Round(totalMileage, 1);
            totalFuel = Math.Round(totalFuel, 2);

            return new FleetSummary
            {
                From = from,
                To = to,
                TripsCount = tripsCount,
                VehiclesUsed = vehiclesUsed,
                DriversUsed = driversUsed,
                TotalMileageKm = totalMileage,
                TotalFuelConsumedL = totalFuel,
                AvgConsumptionLPer100Km = totalMileage > 0
                    ? Math.Round(totalFuel / totalMileage * 100m, 2)
                    : null
            };
        }
    }
}
