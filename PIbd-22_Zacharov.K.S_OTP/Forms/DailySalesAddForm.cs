namespace Pibd_22_Zacharov.K.S_OTP;

public partial class DailySalesAddForm : Form
{
    private readonly IDailySalesRepository _dailySalesRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IFlightRepository _flightRepository;

    public DailySalesAddForm(
        IDailySalesRepository dailySalesRepository,
        IFlightOperationRepository flightOperationRepository,
        IFlightRepository flightRepository)
    {
        InitializeComponent();

        _dailySalesRepository = dailySalesRepository;
        _flightOperationRepository = flightOperationRepository;
        _flightRepository = flightRepository;
        FillFlightOperationList();
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        var validationError = ValidateInput();

        if (validationError is not null)
        {
            MessageBox.Show(validationError, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SaveDailySales();
        DialogResult = DialogResult.OK;
    }

    private void ComboBoxFlightOperation_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is FlightOperation operation)
        {
            var flight = _flightRepository.GetById(operation.FlightId);
            e.Value = $"{operation.Date:dd.MM.yyyy} — {flight?.Number} ({flight?.Destination})";
        }
    }

    private void FillFlightOperationList()
    {
        comboBoxFlightOperation.DataSource = _flightOperationRepository.GetAll()
            .OrderBy(operation => operation.Date)
            .ToList();
    }

    private DateOnly GetSalesDate()
    {
        return DateOnly.FromDateTime(dateTimePickerSalesDate.Value);
    }

    private string? ValidateInput()
    {
        if (comboBoxFlightOperation.SelectedItem is not FlightOperation operation)
        {
            return "Выберите выполнение рейса.";
        }

        if (operation.Status == FlightStatus.Cancelled)
        {
            return "Для отмененного рейса продажи не вносятся.";
        }

        var salesDate = GetSalesDate();

        if (salesDate > operation.Date)
        {
            return "Дата продаж не может быть позже даты выполнения рейса.";
        }

        var ticketsSold = (int)numericUpDownTicketsSold.Value;

        if (ticketsSold < 1)
        {
            return "Количество проданных билетов должно быть больше нуля.";
        }

        if (numericUpDownRevenue.Value <= 0)
        {
            return "Сумма выручки должна быть больше нуля.";
        }

        return ValidateAgainstExistingSales(operation, salesDate, ticketsSold);
    }

    private string? ValidateAgainstExistingSales(FlightOperation operation, DateOnly salesDate, int ticketsSold)
    {
        var existingSales = _dailySalesRepository.GetByFlightOperationId(operation.Id).ToList();

        if (existingSales.Any(sales => sales.Date == salesDate))
        {
            return "Продажи за эту дату по выбранному рейсу уже внесены.";
        }

        if (existingSales.Sum(sales => sales.TicketsSold) + ticketsSold > operation.OccupiedSeats)
        {
            return $"Общее число проданных билетов превысит количество занятых мест ({operation.OccupiedSeats}).";
        }

        return null;
    }

    private void SaveDailySales()
    {
        var operation = (FlightOperation)comboBoxFlightOperation.SelectedItem!;

        var dailySales = DailySales.Create(
            0,
            GetSalesDate(),
            (int)numericUpDownTicketsSold.Value,
            numericUpDownRevenue.Value,
            operation.Id);

        _dailySalesRepository.Create(dailySales);
    }
}
