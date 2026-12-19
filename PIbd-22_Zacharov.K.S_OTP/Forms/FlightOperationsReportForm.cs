namespace Pibd_22_Zacharov.K.S_OTP;

public partial class FlightOperationsReportForm : Form
{
    private const string AllFlightsText = "Все рейсы";

    private readonly FlightOperationsExcelReport _report;

    public FlightOperationsReportForm(IFlightRepository flightRepository, FlightOperationsExcelReport report)
    {
        InitializeComponent();

        _report = report;
        FillFlights(flightRepository);
        dateTimePickerDateFrom.Value = DateTime.Today.AddMonths(-1);
        dateTimePickerDateTo.Value = DateTime.Today;
    }

    private void ComboBoxFlight_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Flight flight)
        {
            e.Value = $"{flight.Number} — {flight.Destination}";
        }
    }

    private void FillFlights(IFlightRepository flightRepository)
    {
        comboBoxFlight.Items.Add(AllFlightsText);

        foreach (var flight in flightRepository.GetAll())
        {
            comboBoxFlight.Items.Add(flight);
        }

        comboBoxFlight.SelectedIndex = 0;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        var dateFrom = DateOnly.FromDateTime(dateTimePickerDateFrom.Value);
        var dateTo = DateOnly.FromDateTime(dateTimePickerDateTo.Value);

        if (dateFrom > dateTo)
        {
            MessageBox.Show(
                "Дата начала периода не может быть позже даты окончания.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        int? flightId = comboBoxFlight.SelectedItem is Flight flight ? flight.Id : null;

        using var saveFileDialog = new SaveFileDialog
        {
            Filter = "Книга Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            FileName = "Выполнение рейсов"
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(flightId, dateFrom, dateTo, saveFileDialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
