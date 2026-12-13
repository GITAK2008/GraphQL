using GraphQL.DataAccess.DAO;
using GraphQL.DataAccess.Entity;
using GraphQL.DataAccess.Models;
using HotChocolate;

namespace GraphQL.DataAccess.Data
{
    public class Query
    {
        // п. 2 — карточка водителя
        public async Task<DriverCard?> GetDriverCard(
            [Service] DriverRepository driverRepository,
            long id,
            DateOnly? from = null,
            DateOnly? to = null)
        {
            return await driverRepository.GetCardAsync(id, from, to);
        }

        // п. 3 — справка по автомобилю
        public async Task<VehicleReport?> GetVehicleReport(
            [Service] VehicleRepository vehicleRepository,
            long id)
        {
            return await vehicleRepository.GetReportAsync(id);
        }

        // п. 4 — расход горючего по каждому автомобилю за период
        public async Task<List<VehicleFuelReport>> GetFuelConsumptionByPeriod(
            [Service] VehicleRepository vehicleRepository,
            DateOnly from,
            DateOnly to)
        {
            return await vehicleRepository.GetFuelConsumptionAsync(from, to);
        }

        // п. 4 — пробег заданного автомобиля за период
        public async Task<VehicleMileageReport?> GetVehicleMileage(
            [Service] VehicleRepository vehicleRepository,
            long vehicleId,
            DateOnly from,
            DateOnly to)
        {
            return await vehicleRepository.GetMileageAsync(vehicleId, from, to);
        }

        // п. 5 — общий список водителей с персональными данными
        public List<DriverPersonalInfo> AllDriversWithPersonalData(
            [Service] DriverRepository driverRepository)
        {
            return driverRepository.GetAllPersonal();
        }

        // п. 5 — общий список автомобилей с датами задействования
        public async Task<List<VehicleUsageInfo>> AllVehiclesWithUsageDates(
            [Service] VehicleRepository vehicleRepository)
        {
            return await vehicleRepository.GetAllWithUsageDatesAsync();
        }

        // п. 6 — табель рабочего времени по водителям
        public async Task<List<DriverTimesheet>> GetDriverTimesheets(
            [Service] DriverRepository driverRepository,
            DateOnly from,
            DateOnly to,
            long? driverId = null)
        {
            return await driverRepository.GetTimesheetsAsync(from, to, driverId);
        }

        // п. 6 — список путевых листов на заданную дату
        public List<TripSheetInfo> GetTripSheetsByDate(
            [Service] TripSheetRepository tripSheetRepository,
            DateOnly date)
        {
            return tripSheetRepository.GetByDate(date);
        }

        // п. 6 — общий расход горючего и общий пробег за период
        public async Task<FleetSummary> GetFleetSummary(
            [Service] TripSheetRepository tripSheetRepository,
            DateOnly from,
            DateOnly to)
        {
            return await tripSheetRepository.GetFleetSummaryAsync(from, to);
        }

        // дополнительные выборки

        public List<TripSheetInfo> AllTripSheets(
            [Service] TripSheetRepository tripSheetRepository)
        {
            return tripSheetRepository.GetAll();
        }

        public List<TripSheetInfo> TripSheetsByVehiclePeriod(
            [Service] TripSheetRepository tripSheetRepository,
            long vehicleId,
            DateOnly from,
            DateOnly to)
        {
            return tripSheetRepository.GetByVehiclePeriod(vehicleId, from, to);
        }

        public List<Client> AllClients(
            [Service] ClientRepository clientRepository)
        {
            return clientRepository.GetAll();
        }
    }
}
