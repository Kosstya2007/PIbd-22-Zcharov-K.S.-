using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class FlightRepository(DataContext dataContext, ILogger<FlightRepository> logger)
    : RepositoryBase(dataContext, logger), IFlightRepository
{
    public IEnumerable<Flight> GetAll()
    {
        try
        {
            var flights = DataContext.Flights
                .AsNoTracking()
                .Include(flight => flight.OperatingDays)
                .OrderBy(flight => flight.Number)
                .ToList();

            Logger.LogInformation("Получено рейсов: {Count}", flights.Count);

            return flights;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при получении списка рейсов");
            throw;
        }
    }

    public Flight? GetById(int id)
    {
        Logger.LogInformation("Поиск рейса: Id = {FlightId}", id);

        try
        {
            var flight = DataContext.Flights
                .AsNoTracking()
                .Include(item => item.OperatingDays)
                .FirstOrDefault(item => item.Id == id);

            Logger.LogInformation("Результат поиска рейса Id = {FlightId}: найден = {Found}", id, flight is not null);

            return flight;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при поиске рейса: Id = {FlightId}", id);
            throw;
        }
    }

    public void Create(Flight flight)
    {
        ArgumentNullException.ThrowIfNull(flight);

        Logger.LogInformation(
            "Создание рейса: номер = {Number}, пункт назначения = {Destination}, дней выполнения = {DaysCount}",
            flight.Number,
            flight.Destination,
            flight.OperatingDays.Count);

        using var transaction = DataContext.Database.BeginTransaction();

        try
        {
            DataContext.Flights.Add(flight);
            DataContext.SaveChanges();

            transaction.Commit();

            Logger.LogInformation("Рейс создан: Id = {FlightId}", flight.Id);
        }
        catch (Exception exception)
        {
            transaction.Rollback();

            Logger.LogError(exception, "Ошибка при создании рейса, транзакция отменена: номер = {Number}", flight.Number);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }

    public void Update(Flight flight)
    {
        ArgumentNullException.ThrowIfNull(flight);

        Logger.LogInformation(
            "Изменение рейса: Id = {FlightId}, номер = {Number}, дней выполнения = {DaysCount}",
            flight.Id,
            flight.Number,
            flight.OperatingDays.Count);

        using var transaction = DataContext.Database.BeginTransaction();

        try
        {
            DataContext.FlightDayOfWeeks
                .Where(day => day.FlightId == flight.Id)
                .ExecuteDelete();

            DataContext.Entry(flight).State = EntityState.Modified;
            DataContext.FlightDayOfWeeks.AddRange(flight.OperatingDays);
            DataContext.SaveChanges();

            transaction.Commit();

            Logger.LogInformation("Рейс изменен: Id = {FlightId}", flight.Id);
        }
        catch (Exception exception)
        {
            transaction.Rollback();

            Logger.LogError(exception, "Ошибка при изменении рейса, транзакция отменена: Id = {FlightId}", flight.Id);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }

    public void Delete(int id)
    {
        Logger.LogInformation("Удаление рейса: Id = {FlightId}", id);

        try
        {
            var deletedCount = DataContext.Flights
                .Where(item => item.Id == id)
                .ExecuteDelete();

            Logger.LogInformation("Удалено рейсов: {DeletedCount}, Id = {FlightId}", deletedCount, id);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при удалении рейса: Id = {FlightId}", id);
            throw;
        }
    }
}
