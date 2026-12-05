using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Pibd_22_Zacharov.K.S_OTP;

public class FlightRepository(DataContext dataContext, ILogger<FlightRepository> logger)
    : RepositoryBase(dataContext, logger), IFlightRepository
{
    public IEnumerable<Flight> GetAll()
    {
        var flights = Query(
            "получение списка рейсов",
            () => DataContext.Flights
                .AsNoTracking()
                .Include(flight => flight.OperatingDays)
                .OrderBy(flight => flight.Number)
                .ToList());

        Logger.LogInformation("Получено рейсов: {Count}", flights.Count);

        return flights;
    }

    public Flight? GetById(int id)
    {
        Logger.LogInformation("Поиск рейса: Id = {FlightId}", id);

        var flight = Query(
            "поиск рейса",
            () => DataContext.Flights
                .AsNoTracking()
                .Include(item => item.OperatingDays)
                .FirstOrDefault(item => item.Id == id));

        Logger.LogInformation("Результат поиска рейса Id = {FlightId}: найден = {Found}", id, flight is not null);

        return flight;
    }

    public void Create(Flight flight)
    {
        ArgumentNullException.ThrowIfNull(flight);

        Logger.LogInformation(
            "Создание рейса: номер = {Number}, пункт назначения = {Destination}, дней выполнения = {DaysCount}",
            flight.Number,
            flight.Destination,
            flight.OperatingDays.Count);

        Execute("создание рейса", () =>
        {
            using var transaction = DataContext.Database.BeginTransaction();

            DataContext.Flights.Add(flight);
            DataContext.SaveChanges();

            transaction.Commit();
        });

        Logger.LogInformation("Рейс создан: Id = {FlightId}", flight.Id);
    }

    public void Update(Flight flight)
    {
        ArgumentNullException.ThrowIfNull(flight);

        Logger.LogInformation(
            "Изменение рейса: Id = {FlightId}, номер = {Number}, дней выполнения = {DaysCount}",
            flight.Id,
            flight.Number,
            flight.OperatingDays.Count);

        Execute("изменение рейса", () =>
        {
            using var transaction = DataContext.Database.BeginTransaction();

            DataContext.FlightDayOfWeeks.Where(day => day.FlightId == flight.Id).ExecuteDelete();
            DataContext.Entry(flight).State = EntityState.Modified;
            DataContext.FlightDayOfWeeks.AddRange(flight.OperatingDays);
            DataContext.SaveChanges();

            transaction.Commit();
        });

        Logger.LogInformation("Рейс изменен: Id = {FlightId}", flight.Id);
    }

    public void Delete(int id)
    {
        Logger.LogInformation("Удаление рейса: Id = {FlightId}", id);

        var deletedCount = Query(
            "удаление рейса",
            () => DataContext.Flights.Where(item => item.Id == id).ExecuteDelete());

        Logger.LogInformation("Удалено рейсов: {DeletedCount}, Id = {FlightId}", deletedCount, id);
    }
}
