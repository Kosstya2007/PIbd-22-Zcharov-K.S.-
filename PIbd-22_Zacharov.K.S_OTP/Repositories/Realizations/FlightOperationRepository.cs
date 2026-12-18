using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class FlightOperationRepository(DataContext dataContext, ILogger<FlightOperationRepository> logger)
    : RepositoryBase(dataContext, logger), IFlightOperationRepository
{
    public IEnumerable<FlightOperation> GetAll()
    {
        try
        {
            var operations = DataContext.FlightOperations
                .AsNoTracking()
                .OrderBy(operation => operation.Date)
                .ToList();

            Logger.LogInformation("Получено выполнений рейсов: {Count}", operations.Count);

            return operations;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при получении списка выполнений рейсов");
            throw;
        }
    }

    public FlightOperation? GetById(int id)
    {
        Logger.LogInformation("Поиск выполнения рейса: Id = {FlightOperationId}", id);

        try
        {
            var operation = DataContext.FlightOperations
                .AsNoTracking()
                .FirstOrDefault(item => item.Id == id);

            Logger.LogInformation(
                "Результат поиска выполнения рейса Id = {FlightOperationId}: найдено = {Found}",
                id,
                operation is not null);

            return operation;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при поиске выполнения рейса: Id = {FlightOperationId}", id);
            throw;
        }
    }

    public void Create(FlightOperation flightOperation)
    {
        ArgumentNullException.ThrowIfNull(flightOperation);

        Logger.LogInformation(
            "Создание выполнения рейса: рейс = {FlightId}, самолет = {AircraftId}, дата = {Date}, занято мест = {OccupiedSeats}, статус = {Status}",
            flightOperation.FlightId,
            flightOperation.AircraftId,
            flightOperation.Date,
            flightOperation.OccupiedSeats,
            flightOperation.Status);

        try
        {
            DataContext.FlightOperations.Add(flightOperation);
            DataContext.SaveChanges();

            Logger.LogInformation("Выполнение рейса создано: Id = {FlightOperationId}", flightOperation.Id);
        }
        catch (Exception exception)
        {
            Logger.LogError(
                exception,
                "Ошибка при создании выполнения рейса: рейс = {FlightId}, дата = {Date}",
                flightOperation.FlightId,
                flightOperation.Date);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }
}
