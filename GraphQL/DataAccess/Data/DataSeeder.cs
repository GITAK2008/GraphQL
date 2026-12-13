using Faker;
using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Data
{
    /// <summary>
    /// Первоначальное заполнение TransportDB демонстрационными данными.
    /// Запускается один раз: если в любой из таблиц уже есть строки, ничего не делает.
    /// </summary>
    public static class DataSeeder
    {
        private const int ClientCount = 4;
        private const int DriverCount = 7;
        private const int VehicleCount = 6;
        private const int SeedDays = 30;

        private static readonly (string Make, string Model, string Type, string Fuel, decimal Rate, int Tank)[] VehicleTemplates =
        {
            ("ГАЗ", "Газель Next", "Фургон", "Бензин", 11.5m, 80),
            ("КАМАЗ", "4308", "Грузовой", "Дизель", 26.0m, 350),
            ("УАЗ", "Профи", "Фургон", "Бензин", 13.2m, 70),
            ("Mercedes-Benz", "Sprinter", "Микроавтобус", "Дизель", 10.8m, 90),
            ("Volkswagen", "Caddy", "Фургон", "Дизель", 6.9m, 60),
            ("MAN", "TGL", "Грузовой", "Дизель", 22.5m, 250)
        };

        public static void SeedData(TransportDbContext db)
        {
            if (db.Clients.Any() || db.Drivers.Any() || db.Vehicles.Any() || db.TripSheets.Any())
                return;

            var random = new Random(20261213);

            var clients = CreateClients();
            var drivers = CreateDrivers(random);
            var vehicles = CreateVehicles(random);

            db.Clients.AddRange(clients);
            db.Drivers.AddRange(drivers);
            db.Vehicles.AddRange(vehicles);
            db.SaveChanges();

            db.TripSheets.AddRange(CreateTripSheets(clients, drivers, vehicles, random));
            db.SaveChanges();
        }

        private static List<Client> CreateClients()
        {
            var clients = new List<Client>(ClientCount);

            for (var i = 0; i < ClientCount; i++)
            {
                clients.Add(new Client
                {
                    FullName = Name.FullName(),
                    Phone = Phone.Number(),
                    Email = $"client{i + 1}@{Internet.DomainName()}",
                    Address = $"{Address.City()}, {Address.StreetAddress()}"
                });
            }

            return clients;
        }

        private static List<Driver> CreateDrivers(Random random)
        {
            var categories = new[] { "B", "B,C", "C", "C,E", "D" };
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var drivers = new List<Driver>(DriverCount);

            for (var i = 0; i < DriverCount; i++)
            {
                var birthDate = new DateOnly(
                    random.Next(1970, 2000),
                    random.Next(1, 13),
                    random.Next(1, 28));

                drivers.Add(new Driver
                {
                    LastName = Name.Last(),
                    FirstName = Name.First(),
                    MiddleName = random.Next(100) < 60 ? Name.First() : null,
                    DateOfBirth = birthDate,
                    Phone = Phone.Number(),
                    Email = $"driver{i + 1}@{Internet.DomainName()}",
                    LicenseNumber = $"DRV-{i + 1:D3}-{random.Next(10000, 99999)}",
                    LicenseCategory = categories[i % categories.Length],
                    LicenseValidUntil = today.AddYears(random.Next(1, 6)),
                    HiredOn = today.AddYears(-random.Next(1, 10)),
                    IsActive = true
                });
            }

            return drivers;
        }

        private static List<Vehicle> CreateVehicles(Random random)
        {
            var vehicles = new List<Vehicle>(VehicleCount);

            for (var i = 0; i < VehicleCount; i++)
            {
                var template = VehicleTemplates[i % VehicleTemplates.Length];

                vehicles.Add(new Vehicle
                {
                    RegistrationNumber = $"A{i + 1:D3}BC77",
                    Make = template.Make,
                    Model = template.Model,
                    ManufactureYear = (short)random.Next(2012, 2026),
                    Vin = $"X{random.Next(10000000, 99999999):D8}{i + 1:D8}",
                    VehicleType = template.Type,
                    FuelType = template.Fuel,
                    FuelRateLPer100km = template.Rate,
                    TankCapacityL = template.Tank,
                    IsActive = true
                });
            }

            return vehicles;
        }

        private static List<TripSheet> CreateTripSheets(
            List<Client> clients,
            List<Driver> drivers,
            List<Vehicle> vehicles,
            Random random)
        {
            var sheets = new List<TripSheet>();
            var odometers = vehicles.ToDictionary(v => v.Id, _ => (decimal)random.Next(20000, 150000));
            var dailyCounters = new Dictionary<DateOnly, int>();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            for (var dayOffset = SeedDays - 1; dayOffset >= 0; dayOffset--)
            {
                var serviceDate = today.AddDays(-dayOffset);

                foreach (var vehicle in vehicles)
                {
                    // автомобиль задействован примерно в 65% дней
                    if (random.Next(100) >= 65) continue;

                    var driver = drivers[random.Next(drivers.Count)];
                    var client = random.Next(100) < 50 ? clients[random.Next(clients.Count)] : null;

                    var mileage = Math.Round((decimal)random.Next(40, 350) + random.Next(0, 10) / 10m, 1);
                    var odometerStart = odometers[vehicle.Id];
                    var odometerEnd = odometerStart + mileage;

                    var departure = serviceDate.ToDateTime(
                        new TimeOnly(random.Next(6, 10), random.Next(0, 60)));
                    var duration = TimeSpan.FromHours(random.Next(2, 9))
                        + TimeSpan.FromMinutes(random.Next(0, 60));

                    // примерно 10% листов остаются открытыми (нет возврата и конечного одометра)
                    var isClosed = random.Next(100) < 90;

                    dailyCounters.TryGetValue(serviceDate, out var number);
                    dailyCounters[serviceDate] = ++number;

                    var fuel = Math.Round(
                        mileage * (vehicle.FuelRateLPer100km ?? 0m) / 100m
                        * (decimal)(0.9 + random.NextDouble() * 0.25),
                        2);

                    sheets.Add(new TripSheet
                    {
                        SheetNumber = $"PL-{serviceDate:yyyyMMdd}-{number:D3}",
                        ServiceDate = serviceDate,
                        VehicleId = vehicle.Id,
                        DriverId = driver.Id,
                        ClientId = client?.Id,
                        DepartureAt = DateTime.SpecifyKind(departure, DateTimeKind.Utc),
                        ReturnAt = isClosed
                            ? DateTime.SpecifyKind(departure.Add(duration), DateTimeKind.Utc)
                            : null,
                        OdometerStartKm = odometerStart,
                        OdometerEndKm = isClosed ? odometerEnd : null,
                        FuelConsumedL = isClosed ? fuel : null,
                        RouteDescription = $"{Address.City()} - {Address.City()}",
                        Notes = random.Next(100) < 25 ? Lorem.Sentence() : null
                    });

                    if (isClosed)
                        odometers[vehicle.Id] = odometerEnd;
                }
            }

            return sheets;
        }
    }
}
