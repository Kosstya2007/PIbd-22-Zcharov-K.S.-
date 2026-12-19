using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public sealed class ReferenceBooksWordReport
{
    private static readonly CultureInfo _culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IFlightRepository _flightRepository;
    private readonly IAircraftRepository _aircraftRepository;
    private readonly IWeekDayRepository _weekDayRepository;
    private readonly Func<WordBuilder> _wordBuilderFactory;
    private readonly ILogger<ReferenceBooksWordReport> _logger;

    public ReferenceBooksWordReport(
        IFlightRepository flightRepository,
        IAircraftRepository aircraftRepository,
        IWeekDayRepository weekDayRepository,
        Func<WordBuilder> wordBuilderFactory,
        ILogger<ReferenceBooksWordReport> logger)
    {
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        _weekDayRepository = weekDayRepository;
        _wordBuilderFactory = wordBuilderFactory;
        _logger = logger;
    }

    public void Create(ReferenceBookSelection selection, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _logger.LogInformation(
            "Формирование отчета по справочникам: выбрано {Selection}, файл {FilePath}",
            selection,
            filePath);

        try
        {
            if (selection == ReferenceBookSelection.None)
            {
                throw new ArgumentException("Не выбран ни один справочник.");
            }

            var builder = _wordBuilderFactory();
            builder.AddHeading("Справочники авиакомпании");

            if (selection.HasFlag(ReferenceBookSelection.Flights))
            {
                AddFlights(builder);
            }

            if (selection.HasFlag(ReferenceBookSelection.Aircrafts))
            {
                AddAircrafts(builder);
            }

            if (selection.HasFlag(ReferenceBookSelection.WeekDays))
            {
                AddWeekDays(builder);
            }

            builder.Save(filePath);

            _logger.LogInformation("Отчет по справочникам сохранен: {FilePath}", filePath);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка формирования отчета по справочникам: {FilePath}", filePath);
            throw;
        }
    }

    private static IReadOnlyList<IReadOnlyList<string>> CreateRows(string[] header, IEnumerable<string[]> body)
    {
        return body.Prepend(header).ToList();
    }

    private void AddFlights(WordBuilder builder)
    {
        var flights = _flightRepository.GetAll().ToList();
        var weekDayNames = _weekDayRepository.GetAll().ToDictionary(weekDay => weekDay.Id, weekDay => weekDay.Name);

        builder.AddHeading("Рейсы");

        if (flights.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        var body = flights
            .OrderBy(flight => flight.Number)
            .Select((flight, index) => new[]
            {
                (index + 1).ToString(_culture),
                flight.Number,
                flight.Destination,
                flight.DepartureTime.ToString("HH:mm", _culture),
                flight.ArrivalTime.ToString("HH:mm", _culture),
                string.Join(", ", flight.OperatingDays
                    .OrderBy(day => day.WeekDayId)
                    .Select(day => weekDayNames.GetValueOrDefault(day.WeekDayId, "—")))
            });

        string[] header = { "№", "Номер", "Пункт назначения", "Вылет", "Прибытие", "Дни выполнения" };
        builder.AddTable(new[] { 500, 1100, 2300, 900, 1000, 3200 }, CreateRows(header, body));
    }

    private void AddAircrafts(WordBuilder builder)
    {
        var aircrafts = _aircraftRepository.GetAll().ToList();

        builder.AddHeading("Самолеты");

        if (aircrafts.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        var body = aircrafts
            .OrderBy(aircraft => aircraft.Model)
            .Select((aircraft, index) => new[]
            {
                (index + 1).ToString(_culture),
                aircraft.Model,
                aircraft.Capacity.ToString(_culture),
                AircraftEquipmentHelper.ToDisplayString(aircraft.Equipment)
            });

        string[] header = { "№", "Модель", "Вместимость", "Оборудование" };
        builder.AddTable(new[] { 500, 3000, 1700, 3800 }, CreateRows(header, body));
    }

    private void AddWeekDays(WordBuilder builder)
    {
        var weekDays = _weekDayRepository.GetAll().ToList();

        builder.AddHeading("Дни недели");

        if (weekDays.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        var body = weekDays
            .OrderBy(weekDay => weekDay.Id)
            .Select(weekDay => new[]
            {
                weekDay.Id.ToString(_culture),
                weekDay.Name
            });

        string[] header = { "№", "Название" };
        builder.AddTable(new[] { 800, 8200 }, CreateRows(header, body));
    }
}
