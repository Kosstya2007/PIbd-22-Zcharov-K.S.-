using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class DailySalesRepository(DataContext dataContext, ILogger<DailySalesRepository> logger)
    : RepositoryBase(dataContext, logger), IDailySalesRepository
{
    public IEnumerable<DailySales> GetAll()
    {
        try
        {
            var dailySales = DataContext.DailySalesRecords
                .AsNoTracking()
                .OrderBy(sales => sales.Date)
                .ToList();

            Logger.LogInformation("Получено записей о продажах: {Count}", dailySales.Count);

            return dailySales;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при получении списка ежедневных продаж");
            throw;
        }
    }

    public IEnumerable<DailySales> GetByFlightOperationId(int flightOperationId)
    {
        Logger.LogInformation("Получение продаж по выполнению рейса: Id = {FlightOperationId}", flightOperationId);

        try
        {
            var dailySales = DataContext.DailySalesRecords
                .AsNoTracking()
                .Where(sales => sales.FlightOperationId == flightOperationId)
                .ToList();

            Logger.LogInformation(
                "Найдено записей о продажах: {Count}, выполнение рейса Id = {FlightOperationId}",
                dailySales.Count,
                flightOperationId);

            return dailySales;
        }
        catch (Exception exception)
        {
            Logger.LogError(
                exception,
                "Ошибка при получении продаж по выполнению рейса: Id = {FlightOperationId}",
                flightOperationId);
            throw;
        }
    }

    public void Create(DailySales dailySales)
    {
        ArgumentNullException.ThrowIfNull(dailySales);

        Logger.LogInformation(
            "Создание записи о продажах: выполнение рейса = {FlightOperationId}, дата = {Date}, билетов = {TicketsSold}, выручка = {Revenue}",
            dailySales.FlightOperationId,
            dailySales.Date,
            dailySales.TicketsSold,
            dailySales.Revenue);

        try
        {
            DataContext.DailySalesRecords.Add(dailySales);
            DataContext.SaveChanges();

            Logger.LogInformation("Запись о продажах создана: Id = {DailySalesId}", dailySales.Id);
        }
        catch (Exception exception)
        {
            Logger.LogError(
                exception,
                "Ошибка при создании записи о продажах: выполнение рейса = {FlightOperationId}, дата = {Date}",
                dailySales.FlightOperationId,
                dailySales.Date);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }
}
