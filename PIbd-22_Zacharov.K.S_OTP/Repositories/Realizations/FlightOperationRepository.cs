using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Pibd_22_Zacharov.K.S_OTP;

public class FlightOperationRepository(DataContext dataContext, ILogger<FlightOperationRepository> logger)
    : RepositoryBase(dataContext, logger), IFlightOperationRepository
{
    public IEnumerable<FlightOperation> GetAll()
    {
        var operations = Query(
            "получение списка выполнений рейсов",
            () => DataContext.FlightOperations.AsNoTracking().OrderBy(operation => operation.Date).ToList());

        Logger.LogInformation("Получено выполнений рейсов: {Count}", operations.Count);

        return operations;
    }

    public FlightOperation? GetById(int id)
    {
        Logger.LogInformation("Поиск выполнения рейса: Id = {FlightOperationId}", id);

        var operation = Query(
            "поиск выполнения рейса",
            () => DataContext.FlightOperations.AsNoTracking().FirstOrDefault(item => item.Id == id));

        Logger.LogInformation(
            "Результат поиска выполнения рейса Id = {FlightOperationId}: найдено = {Found}",
            id,
            operation is not null);

        return operation;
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

        Execute("создание выполнения рейса", () =>
        {
            DataContext.FlightOperations.Add(flightOperation);
            DataContext.SaveChanges();
        });

        Logger.LogInformation("Выполнение рейса создано: Id = {FlightOperationId}", flightOperation.Id);
    }
}
