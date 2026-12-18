using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class AircraftRepository(DataContext dataContext, ILogger<AircraftRepository> logger)
    : RepositoryBase(dataContext, logger), IAircraftRepository
{
    public IEnumerable<Aircraft> GetAll()
    {
        try
        {
            var aircrafts = DataContext.Aircrafts
                .AsNoTracking()
                .OrderBy(aircraft => aircraft.Model)
                .ToList();

            Logger.LogInformation("Получено самолетов: {Count}", aircrafts.Count);

            return aircrafts;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при получении списка самолетов");
            throw;
        }
    }

    public Aircraft? GetById(int id)
    {
        Logger.LogInformation("Поиск самолета: Id = {AircraftId}", id);

        try
        {
            var aircraft = DataContext.Aircrafts
                .AsNoTracking()
                .FirstOrDefault(item => item.Id == id);

            Logger.LogInformation("Результат поиска самолета Id = {AircraftId}: найден = {Found}", id, aircraft is not null);

            return aircraft;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при поиске самолета: Id = {AircraftId}", id);
            throw;
        }
    }

    public void Create(Aircraft aircraft)
    {
        ArgumentNullException.ThrowIfNull(aircraft);

        Logger.LogInformation(
            "Создание самолета: модель = {Model}, вместимость = {Capacity}, оборудование = {Equipment}",
            aircraft.Model,
            aircraft.Capacity,
            aircraft.Equipment);

        try
        {
            DataContext.Aircrafts.Add(aircraft);
            DataContext.SaveChanges();

            Logger.LogInformation("Самолет создан: Id = {AircraftId}", aircraft.Id);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при создании самолета: модель = {Model}", aircraft.Model);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }

    public void Update(Aircraft aircraft)
    {
        ArgumentNullException.ThrowIfNull(aircraft);

        Logger.LogInformation(
            "Изменение самолета: Id = {AircraftId}, модель = {Model}, вместимость = {Capacity}, оборудование = {Equipment}",
            aircraft.Id,
            aircraft.Model,
            aircraft.Capacity,
            aircraft.Equipment);

        try
        {
            DataContext.Aircrafts.Update(aircraft);
            DataContext.SaveChanges();

            Logger.LogInformation("Самолет изменен: Id = {AircraftId}", aircraft.Id);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при изменении самолета: Id = {AircraftId}", aircraft.Id);
            throw;
        }
        finally
        {
            DataContext.ChangeTracker.Clear();
        }
    }

    public void Delete(int id)
    {
        Logger.LogInformation("Удаление самолета: Id = {AircraftId}", id);

        try
        {
            var deletedCount = DataContext.Aircrafts
                .Where(item => item.Id == id)
                .ExecuteDelete();

            Logger.LogInformation("Удалено самолетов: {DeletedCount}, Id = {AircraftId}", deletedCount, id);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Ошибка при удалении самолета: Id = {AircraftId}", id);
            throw;
        }
    }
}
