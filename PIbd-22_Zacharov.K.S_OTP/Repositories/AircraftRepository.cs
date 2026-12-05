using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Pibd_22_Zacharov.K.S_OTP;

public class AircraftRepository(DataContext dataContext, ILogger<AircraftRepository> logger)
    : RepositoryBase(dataContext, logger), IAircraftRepository
{
    public IEnumerable<Aircraft> GetAll()
    {
        var aircrafts = Query(
            "получение списка самолетов",
            () => DataContext.Aircrafts.AsNoTracking().OrderBy(aircraft => aircraft.Model).ToList());

        Logger.LogInformation("Получено самолетов: {Count}", aircrafts.Count);

        return aircrafts;
    }

    public Aircraft? GetById(int id)
    {
        Logger.LogInformation("Поиск самолета: Id = {AircraftId}", id);

        var aircraft = Query(
            "поиск самолета",
            () => DataContext.Aircrafts.AsNoTracking().FirstOrDefault(item => item.Id == id));

        Logger.LogInformation("Результат поиска самолета Id = {AircraftId}: найден = {Found}", id, aircraft is not null);

        return aircraft;
    }

    public void Create(Aircraft aircraft)
    {
        ArgumentNullException.ThrowIfNull(aircraft);

        Logger.LogInformation(
            "Создание самолета: модель = {Model}, вместимость = {Capacity}, оборудование = {Equipment}",
            aircraft.Model,
            aircraft.Capacity,
            aircraft.Equipment);

        Execute("создание самолета", () =>
        {
            DataContext.Aircrafts.Add(aircraft);
            DataContext.SaveChanges();
        });

        Logger.LogInformation("Самолет создан: Id = {AircraftId}", aircraft.Id);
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

        Execute("изменение самолета", () =>
        {
            DataContext.Aircrafts.Update(aircraft);
            DataContext.SaveChanges();
        });

        Logger.LogInformation("Самолет изменен: Id = {AircraftId}", aircraft.Id);
    }

    public void Delete(int id)
    {
        Logger.LogInformation("Удаление самолета: Id = {AircraftId}", id);

        var deletedCount = Query(
            "удаление самолета",
            () => DataContext.Aircrafts.Where(item => item.Id == id).ExecuteDelete());

        Logger.LogInformation("Удалено самолетов: {DeletedCount}, Id = {AircraftId}", deletedCount, id);
    }
}
