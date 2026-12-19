using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class WeekDayRepository(DataContext dataContext, ILogger<WeekDayRepository> logger)
    : RepositoryBase(dataContext, logger), IWeekDayRepository
{
    public IEnumerable<WeekDay> GetAll()
    {
        try
        {
            var weekDays = DataContext.WeekDays
                .AsNoTracking()
                .OrderBy(weekDay => weekDay.Id)
                .ToList();

            Logger.LogInformation("Получено дней недели: {Count}", weekDays.Count);

            return weekDays;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при получении списка дней недели");
            throw;
        }
    }

    public WeekDay? GetById(int id)
    {
        Logger.LogInformation("Поиск дня недели: Id = {WeekDayId}", id);

        try
        {
            var weekDay = DataContext.WeekDays
                .AsNoTracking()
                .FirstOrDefault(item => item.Id == id);

            Logger.LogInformation("Результат поиска дня недели Id = {WeekDayId}: найден = {Found}", id, weekDay is not null);

            return weekDay;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при поиске дня недели: Id = {WeekDayId}", id);
            throw;
        }
    }
}
