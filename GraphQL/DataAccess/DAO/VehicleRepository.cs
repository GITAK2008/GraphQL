using GraphQL.DataAccess.Entity;
using GraphQL.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class VehicleRepository
    {
        private readonly TransportDbContext _context;

        public VehicleRepository(TransportDbContext context)
        {
            _context = context;
        }

        public async Task<Vehicle?> GetByIdAsync(long id)
        {
            return await _context.Vehicles.AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Vehicle> CreateAsync(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        public async Task<Vehicle?> DeleteAsync(long id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null) return null;

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        /// <summary>Общий список автомобилей с датами задействования (п. 5).</summary>
        public async Task<List<VehicleUsageInfo>> GetAllWithUsageDatesAsync()
        {
            var vehicles = await _context.Vehicles.AsNoTracking()
                .OrderBy(v => v.RegistrationNumber)
                .ToListAsync();

            var usedDates = await _context.TripSheets.AsNoTracking()
                .Select(t => new { t.VehicleId, t.ServiceDate })
                .Distinct()
                .ToListAsync();

            var tripCounts = await _context.TripSheets.AsNoTracking()
                .GroupBy(t => t.VehicleId)
                .Select(g => new { VehicleId = g.Key, Count = g.Count() })
                .ToListAsync();

            var datesByVehicle = usedDates
                .GroupBy(x => x.VehicleId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ServiceDate).OrderBy(d => d).ToList());

            var countsByVehicle = tripCounts.ToDictionary(x => x.VehicleId, x => x.Count);

            return vehicles.Select(v => new VehicleUsageInfo
            {
                Id = v.Id,
                RegistrationNumber = v.RegistrationNumber,
                Make = v.Make,
                Model = v.Model,
                ManufactureYear = v.ManufactureYear,
                VehicleType = v.VehicleType,
                FuelType = v.FuelType,
                FuelRateLPer100km = v.FuelRateLPer100km,
                TankCapacityL = v.TankCapacityL,
                IsActive = v.IsActive,
                TripsCount = countsByVehicle.GetValueOrDefault(v.Id),
                UsageDates = datesByVehicle.GetValueOrDefault(v.Id) ?? new List<DateOnly>()
            }).ToList();
        }

        /// <summary>Справка по автомобилю: данные + итоги + даты использования (п. 3).</summary>
        public async Task<VehicleReport?> GetReportAsync(long id)
        {
            var vehicle = await _context.Vehicles.AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
            if (vehicle == null) return null;

            var usageDates = await _context.TripSheets.AsNoTracking()
                .Where(t => t.VehicleId == id)
                .Select(t => t.ServiceDate)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            var fuelRate = vehicle.FuelRateLPer100km ?? 0m;

            var totals = await _context.TripSheets.AsNoTracking()
                .Where(t => t.VehicleId == id)
                .GroupBy(t => t.VehicleId)
                .Select(g => new
                {
                    TripsCount = g.Count(),
                    Mileage = g.Sum(t => (decimal?)(t.OdometerEndKm.HasValue
                        ? t.OdometerEndKm.Value - t.OdometerStartKm
                        : 0m)) ?? 0m,
                    Fuel = g.Sum(t => (decimal?)(t.FuelConsumedL ?? (t.OdometerEndKm.HasValue
                        ? (t.OdometerEndKm.Value - t.OdometerStartKm) * fuelRate / 100m
                        : 0m))) ?? 0m
                })
                .FirstOrDefaultAsync();

            var mileage = Math.Round(totals?.Mileage ?? 0m, 1);
            var fuel = Math.Round(totals?.Fuel ?? 0m, 2);

            return new VehicleReport
            {
                Id = vehicle.Id,
                RegistrationNumber = vehicle.RegistrationNumber,
                Make = vehicle.Make,
                Model = vehicle.Model,
                ManufactureYear = vehicle.ManufactureYear,
                Vin = vehicle.Vin,
                VehicleType = vehicle.VehicleType,
                FuelType = vehicle.FuelType,
                FuelRateLPer100km = vehicle.FuelRateLPer100km,
                TankCapacityL = vehicle.TankCapacityL,
                IsActive = vehicle.IsActive,
                TripsCount = totals?.TripsCount ?? 0,
                TotalMileageKm = mileage,
                TotalFuelConsumedL = fuel,
                AvgConsumptionLPer100Km = mileage > 0 ? Math.Round(fuel / mileage * 100m, 2) : null,
                FirstUsedOn = usageDates.Count == 0 ? null : usageDates[0],
                LastUsedOn = usageDates.Count == 0 ? null : usageDates[^1],
                UsageDates = usageDates
            };
        }

        /// <summary>Расход горючего по каждому автомобилю за период (п. 4).</summary>
        public async Task<List<VehicleFuelReport>> GetFuelConsumptionAsync(DateOnly from, DateOnly to)
        {
            var vehicles = await _context.Vehicles.AsNoTracking()
                .OrderBy(v => v.RegistrationNumber)
                .ToListAsync();

            var aggregates = await _context.TripSheets.AsNoTracking()
                .Where(t => t.ServiceDate >= from && t.ServiceDate <= to)
                .Join(
                    _context.Vehicles.AsNoTracking(),
                    t => t.VehicleId,
                    v => v.Id,
                    (t, v) => new
                    {
                        t.VehicleId,
                        t.OdometerStartKm,
                        t.OdometerEndKm,
                        t.FuelConsumedL,
                        v.FuelRateLPer100km
                    })
                .GroupBy(x => x.VehicleId)
                .Select(g => new
                {
                    VehicleId = g.Key,
                    TripsCount = g.Count(),
                    Mileage = g.Sum(x => (decimal?)(x.OdometerEndKm.HasValue
                        ? x.OdometerEndKm.Value - x.OdometerStartKm
                        : 0m)) ?? 0m,
                    Fuel = g.Sum(x => (decimal?)(x.FuelConsumedL ?? (x.OdometerEndKm.HasValue
                        ? (x.OdometerEndKm.Value - x.OdometerStartKm) * (x.FuelRateLPer100km ?? 0m) / 100m
                        : 0m))) ?? 0m
                })
                .ToListAsync();

            var aggregatesByVehicle = aggregates.ToDictionary(a => a.VehicleId);

            return vehicles.Select(v =>
            {
                aggregatesByVehicle.TryGetValue(v.Id, out var agg);

                var mileage = Math.Round(agg?.Mileage ?? 0m, 1);
                var fuel = Math.Round(agg?.Fuel ?? 0m, 2);

                return new VehicleFuelReport
                {
                    VehicleId = v.Id,
                    RegistrationNumber = v.RegistrationNumber,
                    Make = v.Make,
                    Model = v.Model,
                    FuelType = v.FuelType,
                    FuelRateLPer100km = v.FuelRateLPer100km,
                    TripsCount = agg?.TripsCount ?? 0,
                    TotalMileageKm = mileage,
                    TotalFuelConsumedL = fuel,
                    AvgConsumptionLPer100Km = mileage > 0 ? Math.Round(fuel / mileage * 100m, 2) : null
                };
            }).ToList();
        }

        /// <summary>Пробег заданного автомобиля за период (п. 4).</summary>
        public async Task<VehicleMileageReport?> GetMileageAsync(long vehicleId, DateOnly from, DateOnly to)
        {
            var vehicle = await _context.Vehicles.AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == vehicleId);
            if (vehicle == null) return null;

            var fuelRate = vehicle.FuelRateLPer100km ?? 0m;

            var totals = await _context.TripSheets.AsNoTracking()
                .Where(t => t.VehicleId == vehicleId && t.ServiceDate >= from && t.ServiceDate <= to)
                .GroupBy(t => t.VehicleId)
                .Select(g => new
                {
                    TripsCount = g.Count(),
                    Mileage = g.Sum(t => (decimal?)(t.OdometerEndKm.HasValue
                        ? t.OdometerEndKm.Value - t.OdometerStartKm
                        : 0m)) ?? 0m,
                    Fuel = g.Sum(t => (decimal?)(t.FuelConsumedL ?? (t.OdometerEndKm.HasValue
                        ? (t.OdometerEndKm.Value - t.OdometerStartKm) * fuelRate / 100m
                        : 0m))) ?? 0m
                })
                .FirstOrDefaultAsync();

            return new VehicleMileageReport
            {
                VehicleId = vehicle.Id,
                RegistrationNumber = vehicle.RegistrationNumber,
                Make = vehicle.Make,
                Model = vehicle.Model,
                From = from,
                To = to,
                TripsCount = totals?.TripsCount ?? 0,
                TotalMileageKm = Math.Round(totals?.Mileage ?? 0m, 1),
                TotalFuelConsumedL = Math.Round(totals?.Fuel ?? 0m, 2)
            };
        }
    }
}
