using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public sealed class DailySalesPdfReport
{
    private const string UnknownText = "—";

    private static readonly CultureInfo _culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IDailySalesRepository _dailySalesRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IFlightRepository _flightRepository;
    private readonly Func<PdfBuilder> _pdfBuilderFactory;
    private readonly ILogger<DailySalesPdfReport> _logger;

    public DailySalesPdfReport(
        IDailySalesRepository dailySalesRepository,
        IFlightOperationRepository flightOperationRepository,
        IFlightRepository flightRepository,
        Func<PdfBuilder> pdfBuilderFactory,
        ILogger<DailySalesPdfReport> logger)
    {
        _dailySalesRepository = dailySalesRepository;
        _flightOperationRepository = flightOperationRepository;
        _flightRepository = flightRepository;
        _pdfBuilderFactory = pdfBuilderFactory;
        _logger = logger;
    }

    public void Create(DateOnly date, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _logger.LogInformation("Формирование отчета по продажам: дата {Date}, файл {FilePath}", date, filePath);

        try
        {
            var flightsById = _flightRepository.GetAll().ToDictionary(flight => flight.Id);

            var revenues = _dailySalesRepository.GetAll()
                .Where(sales => sales.Date == date)
                .Join(
                    _flightOperationRepository.GetAll(),
                    sales => sales.FlightOperationId,
                    operation => operation.Id,
                    (sales, operation) => (sales, operation.FlightId))
                .GroupBy(pair => pair.FlightId)
                .Select(group => (
                    Name: GetFlightName(flightsById, group.Key),
                    Revenue: group.Sum(pair => pair.sales.Revenue),
                    Tickets: group.Sum(pair => pair.sales.TicketsSold)))
                .Where(item => item.Revenue > 0)
                .OrderByDescending(item => item.Revenue)
                .ToList();

            var builder = _pdfBuilderFactory();
            builder.AddHeading($"Выручка по рейсам за {date:dd.MM.yyyy}");

            if (revenues.Count == 0)
            {
                builder.AddText("За выбранную дату продаж нет.");
            }
            else
            {
                builder.AddText($"Продано билетов: {revenues.Sum(item => item.Tickets)}");
                builder.AddText($"Общая выручка: {revenues.Sum(item => item.Revenue).ToString("N2", _culture)} руб.");
                builder.AddPieChart(revenues
                    .Select(item => new PieChartSlice(
                        $"{item.Name} ({item.Revenue.ToString("N2", _culture)} руб.)",
                        (double)item.Revenue))
                    .ToList());
            }

            builder.Save(filePath);

            _logger.LogInformation("Отчет по продажам сохранен: {Count} рейсов, файл {FilePath}", revenues.Count, filePath);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Ошибка формирования отчета по продажам: {FilePath}", filePath);
            throw;
        }
    }

    private static string GetFlightName(IReadOnlyDictionary<int, Flight> flightsById, int flightId)
    {
        return flightsById.TryGetValue(flightId, out var flight)
            ? $"{flight.Number} {flight.Destination}"
            : UnknownText;
    }
}
