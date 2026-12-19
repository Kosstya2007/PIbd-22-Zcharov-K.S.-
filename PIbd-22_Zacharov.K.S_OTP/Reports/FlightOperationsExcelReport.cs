using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public sealed class FlightOperationsExcelReport
{
    private const string FlightOperationName = "Выполнение рейса";
    private const string DailySalesName = "Продажи за день";
    private const string UnknownText = "—";

    private static readonly CultureInfo _culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IFlightRepository _flightRepository;
    private readonly IAircraftRepository _aircraftRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IDailySalesRepository _dailySalesRepository;
    private readonly Func<ExcelBuilder> _excelBuilderFactory;
    private readonly ILogger<FlightOperationsExcelReport> _logger;

    public FlightOperationsExcelReport(
        IFlightRepository flightRepository,
        IAircraftRepository aircraftRepository,
        IFlightOperationRepository flightOperationRepository,
        IDailySalesRepository dailySalesRepository,
        Func<ExcelBuilder> excelBuilderFactory,
        ILogger<FlightOperationsExcelReport> logger)
    {
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        _flightOperationRepository = flightOperationRepository;
        _dailySalesRepository = dailySalesRepository;
        _excelBuilderFactory = excelBuilderFactory;
        _logger = logger;
    }

    public void Create(int? flightId, DateOnly dateFrom, DateOnly dateTo, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _logger.LogInformation(
            "Формирование отчета по операциям рейса: рейс {FlightId}, период {DateFrom} - {DateTo}, файл {FilePath}",
            flightId,
            dateFrom,
            dateTo,
            filePath);

        try
        {
            if (dateFrom > dateTo)
            {
                throw new ArgumentException("Дата начала периода не может быть позже даты окончания.");
            }

            var flights = _flightRepository.GetAll().ToList();
            var rows = CollectRows(flights, flightId, dateFrom, dateTo);
            var builder = _excelBuilderFactory();

            AddHeader(builder, flights, flightId, dateFrom, dateTo);

            if (rows.Count == 0)
            {
                builder.AddText("За выбранный период операций нет.");
            }
            else
            {
                AddTable(builder, rows);
            }

            builder.Save(filePath);

            _logger.LogInformation(
                "Отчет по операциям рейса сохранен: {Count} операций, файл {FilePath}",
                rows.Count,
                filePath);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка формирования отчета по операциям рейса: {FilePath}", filePath);
            throw;
        }
    }

    private static object?[] ToCells(FlightOperationReportRow row)
    {
        return new object?[]
        {
            row.Date.ToString("dd.MM.yyyy", _culture),
            row.Operation,
            row.FlightNumber,
            row.Destination,
            row.AircraftModel,
            row.Status,
            row.OccupiedSeats,
            row.TicketsSold,
            row.Revenue
        };
    }

    private static object?[] CreateTotalCells(string title, string operation, IEnumerable<FlightOperationReportRow> rows)
    {
        return new object?[]
        {
            title,
            operation,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            rows.Sum(row => row.OccupiedSeats ?? 0),
            rows.Sum(row => row.TicketsSold ?? 0),
            rows.Sum(row => row.Revenue ?? 0m)
        };
    }

    private static void AddTable(ExcelBuilder builder, IReadOnlyList<FlightOperationReportRow> rows)
    {
        string[] headers =
        {
            "Дата",
            "Операция",
            "Рейс",
            "Пункт назначения",
            "Самолет",
            "Статус",
            "Занято мест",
            "Продано билетов",
            "Выручка, руб."
        };

        builder.AddTable(headers, rows.Select(ToCells).ToList());

        foreach (var group in rows.GroupBy(row => row.Operation))
        {
            builder.AddTotalRow(CreateTotalCells(string.Empty, $"{group.Key}: {group.Count()}", group));
        }

        builder.AddTotalRow(CreateTotalCells("Итого", $"Операций: {rows.Count}", rows));
    }

    private static void AddHeader(
        ExcelBuilder builder,
        IReadOnlyList<Flight> flights,
        int? flightId,
        DateOnly dateFrom,
        DateOnly dateTo)
    {
        var flight = flights.FirstOrDefault(item => item.Id == flightId);
        var flightText = flightId is null
            ? "все рейсы"
            : flight is null ? UnknownText : $"{flight.Number} — {flight.Destination}";

        builder.AddHeading("Выполнение рейсов и продажи");
        builder.AddText($"Рейс: {flightText}");
        builder.AddText($"Период: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}");
        builder.AddEmptyRow();
    }

    private List<FlightOperationReportRow> CollectRows(
        IReadOnlyList<Flight> flights,
        int? flightId,
        DateOnly dateFrom,
        DateOnly dateTo)
    {
        var flightsById = flights.ToDictionary(flight => flight.Id);
        var aircraftModels = _aircraftRepository.GetAll().ToDictionary(aircraft => aircraft.Id, aircraft => aircraft.Model);
        var operations = _flightOperationRepository.GetAll().ToList();

        var operationRows = operations
            .Where(operation => operation.Date >= dateFrom && operation.Date <= dateTo)
            .Where(operation => flightId == null || operation.FlightId == flightId)
            .Select(operation => new FlightOperationReportRow(
                operation.Date,
                FlightOperationName,
                flightsById.GetValueOrDefault(operation.FlightId)?.Number ?? UnknownText,
                flightsById.GetValueOrDefault(operation.FlightId)?.Destination ?? UnknownText,
                aircraftModels.GetValueOrDefault(operation.AircraftId, UnknownText),
                FlightStatusHelper.GetDisplayName(operation.Status),
                operation.OccupiedSeats,
                null,
                null));

        var salesRows = _dailySalesRepository.GetAll()
            .Where(sales => sales.Date >= dateFrom && sales.Date <= dateTo)
            .Join(operations, sales => sales.FlightOperationId, operation => operation.Id, (sales, operation) => (sales, operation))
            .Where(pair => flightId == null || pair.operation.FlightId == flightId)
            .Select(pair => new FlightOperationReportRow(
                pair.sales.Date,
                DailySalesName,
                flightsById.GetValueOrDefault(pair.operation.FlightId)?.Number ?? UnknownText,
                flightsById.GetValueOrDefault(pair.operation.FlightId)?.Destination ?? UnknownText,
                aircraftModels.GetValueOrDefault(pair.operation.AircraftId, UnknownText),
                string.Empty,
                null,
                pair.sales.TicketsSold,
                pair.sales.Revenue));

        return operationRows
            .Concat(salesRows)
            .OrderBy(row => row.Date)
            .ThenBy(row => row.Operation)
            .ToList();
    }
}
