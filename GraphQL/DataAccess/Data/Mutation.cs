using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Entity;
using GraphQL.DataAccess.Models;
using HotChocolate;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Data
{
    public class Mutation
    {
        // п. 1 — сформировать путевой лист на заданный автомобиль и водителя
        public async Task<TripSheetInfo> CreateTripSheet(
            [Service] TripSheetRepository tripSheetRepository,
            [Service] VehicleRepository vehicleRepository,
            [Service] DriverRepository driverRepository,
            [Service] ClientRepository clientRepository,
            CreateTripSheetInput input)
        {
            if (await vehicleRepository.GetByIdAsync(input.VehicleId) == null)
                throw new GraphQLException($"Автомобиль с id = {input.VehicleId} не найден.");

            if (await driverRepository.GetByIdAsync(input.DriverId) == null)
                throw new GraphQLException($"Водитель с id = {input.DriverId} не найден.");

            if (input.ClientId.HasValue && await clientRepository.GetByIdAsync(input.ClientId.Value) == null)
                throw new GraphQLException($"Клиент с id = {input.ClientId.Value} не найден.");

            if (input.OdometerStartKm < 0)
                throw new GraphQLException("Начальный одометр не может быть отрицательным.");

            var sheetNumber = input.SheetNumber?.Trim();
            if (string.IsNullOrWhiteSpace(sheetNumber))
            {
                sheetNumber = await GenerateSheetNumberAsync(tripSheetRepository, input.ServiceDate);
            }
            else if (await tripSheetRepository.SheetNumberExistsAsync(sheetNumber))
            {
                throw new GraphQLException($"Путевой лист с номером '{sheetNumber}' уже существует.");
            }

            var sheet = new TripSheet
            {
                SheetNumber = sheetNumber,
                ServiceDate = input.ServiceDate,
                VehicleId = input.VehicleId,
                DriverId = input.DriverId,
                ClientId = input.ClientId,
                DepartureAt = AsUtc(input.DepartureAt),
                OdometerStartKm = input.OdometerStartKm,
                RouteDescription = input.RouteDescription,
                Notes = input.Notes
            };

            try
            {
                await tripSheetRepository.CreateAsync(sheet);
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException(
                    "Не удалось сохранить путевой лист. Проверьте уникальность номера и корректность ссылок.");
            }

            return (await tripSheetRepository.GetInfoByIdAsync(sheet.Id))!;
        }

        // закрытие путевого листа — нужно для расчёта пробега и расхода топлива
        public async Task<TripSheetInfo?> CloseTripSheet(
            [Service] TripSheetRepository tripSheetRepository,
            CloseTripSheetInput input)
        {
            var sheet = await tripSheetRepository.GetTrackedByIdAsync(input.TripSheetId);
            if (sheet == null) return null;

            if (input.OdometerEndKm < sheet.OdometerStartKm)
                throw new GraphQLException(
                    $"Конечный одометр ({input.OdometerEndKm}) не может быть меньше начального ({sheet.OdometerStartKm}).");

            if (input.FuelConsumedL < 0)
                throw new GraphQLException("Расход горючего не может быть отрицательным.");

            var returnAtUtc = input.ReturnAt.HasValue ? AsUtc(input.ReturnAt.Value) : sheet.ReturnAt;
            if (returnAtUtc.HasValue && returnAtUtc.Value < sheet.DepartureAt)
                throw new GraphQLException("Время возврата не может быть раньше времени выезда.");

            returnAtUtc ??= AsUtc(DateTime.UtcNow);

            await tripSheetRepository.CloseAsync(sheet, input.OdometerEndKm, input.FuelConsumedL, returnAtUtc);
            return await tripSheetRepository.GetInfoByIdAsync(sheet.Id);
        }

        public async Task<DriverPersonalInfo> CreateDriver(
            [Service] DriverRepository driverRepository,
            CreateDriverInput input)
        {
            var driver = new Driver
            {
                LastName = Required(input.LastName, "lastName"),
                FirstName = Required(input.FirstName, "firstName"),
                MiddleName = input.MiddleName,
                DateOfBirth = input.DateOfBirth,
                Phone = input.Phone,
                Email = input.Email,
                LicenseNumber = Required(input.LicenseNumber, "licenseNumber"),
                LicenseCategory = Required(input.LicenseCategory, "licenseCategory"),
                LicenseValidUntil = input.LicenseValidUntil,
                HiredOn = input.HiredOn,
                IsActive = true
            };

            try
            {
                await driverRepository.CreateAsync(driver);
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException(
                    "Не удалось создать водителя. Проверьте уникальность номера прав и корректность e-mail.");
            }

            return DriverPersonalInfo.FromDriver(driver);
        }

        public async Task<VehicleUsageInfo> CreateVehicle(
            [Service] VehicleRepository vehicleRepository,
            CreateVehicleInput input)
        {
            if (input.FuelRateLPer100km < 0)
                throw new GraphQLException("Норма расхода топлива не может быть отрицательной.");
            if (input.TankCapacityL <= 0)
                throw new GraphQLException("Объём бака должен быть больше нуля.");

            var vehicle = new Vehicle
            {
                RegistrationNumber = Required(input.RegistrationNumber, "registrationNumber"),
                Make = Required(input.Make, "make"),
                Model = Required(input.Model, "model"),
                FuelType = Required(input.FuelType, "fuelType"),
                ManufactureYear = input.ManufactureYear,
                Vin = input.Vin,
                VehicleType = input.VehicleType,
                FuelRateLPer100km = input.FuelRateLPer100km,
                TankCapacityL = input.TankCapacityL,
                IsActive = true
            };

            try
            {
                await vehicleRepository.CreateAsync(vehicle);
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException(
                    "Не удалось создать автомобиль. Проверьте уникальность госномера и VIN.");
            }

            return new VehicleUsageInfo
            {
                Id = vehicle.Id,
                RegistrationNumber = vehicle.RegistrationNumber,
                Make = vehicle.Make,
                Model = vehicle.Model,
                ManufactureYear = vehicle.ManufactureYear,
                VehicleType = vehicle.VehicleType,
                FuelType = vehicle.FuelType,
                FuelRateLPer100km = vehicle.FuelRateLPer100km,
                TankCapacityL = vehicle.TankCapacityL,
                IsActive = vehicle.IsActive,
                TripsCount = 0,
                UsageDates = new List<DateOnly>()
            };
        }

        public async Task<Client> CreateClient(
            [Service] ClientRepository clientRepository,
            CreateClientInput input)
        {
            var client = new Client
            {
                FullName = Required(input.FullName, "fullName"),
                Phone = input.Phone,
                Email = input.Email,
                Address = input.Address
            };

            try
            {
                await clientRepository.CreateAsync(client);
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException("Не удалось создать клиента. Проверьте уникальность e-mail.");
            }

            return client;
        }

        public async Task<bool> DeleteDriver([Service] DriverRepository repo, long id)
        {
            try
            {
                return await repo.DeleteAsync(id) != null;
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException("Водителя нельзя удалить: на него ссылаются путевые листы.");
            }
        }

        public async Task<bool> DeleteVehicle([Service] VehicleRepository repo, long id)
        {
            try
            {
                return await repo.DeleteAsync(id) != null;
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException("Автомобиль нельзя удалить: на него ссылаются путевые листы.");
            }
        }

        public async Task<bool> DeleteClient([Service] ClientRepository repo, long id)
        {
            try
            {
                return await repo.DeleteAsync(id) != null;
            }
            catch (DbUpdateException)
            {
                throw new GraphQLException("Клиента нельзя удалить: на него ссылаются путевые листы.");
            }
        }

        public async Task<bool> DeleteTripSheet([Service] TripSheetRepository repo, long id)
        {
            return await repo.DeleteAsync(id) != null;
        }

        private static async Task<string> GenerateSheetNumberAsync(TripSheetRepository repo, DateOnly date)
        {
            var index = await repo.CountByDateAsync(date) + 1;

            string number;
            do
            {
                number = $"PL-{date:yyyyMMdd}-{index:D3}";
                index++;
            }
            while (await repo.SheetNumberExistsAsync(number));

            return number;
        }

        private static string Required(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GraphQLException($"Поле '{fieldName}' обязательно.");

            return value.Trim();
        }

        private static DateTime AsUtc(DateTime value) =>
            value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}
