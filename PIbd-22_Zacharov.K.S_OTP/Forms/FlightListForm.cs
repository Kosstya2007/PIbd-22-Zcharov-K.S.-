namespace Pibd_22_Zacharov.K.S_OTP;

public partial class FlightListForm : Form
{
    private readonly IFlightRepository _flightRepository;
    private readonly IWeekDayRepository _weekDayRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly Func<FlightEditForm> _flightEditFormFactory;

    public FlightListForm(
        IFlightRepository flightRepository,
        IWeekDayRepository weekDayRepository,
        IFlightOperationRepository flightOperationRepository,
        Func<FlightEditForm> flightEditFormFactory)
    {
        InitializeComponent();

        _flightRepository = flightRepository;
        _weekDayRepository = weekDayRepository;
        _flightOperationRepository = flightOperationRepository;
        _flightEditFormFactory = flightEditFormFactory;
    }

    private void FlightListForm_Load(object sender, EventArgs e)
    {
        DataGridViewHelper.AddTextColumns(
            dataGridViewFlights,
            "Номер рейса",
            "Пункт назначения",
            "Время вылета",
            "Время прибытия",
            "Дни выполнения");

        LoadFlights();
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        using var flightEditForm = _flightEditFormFactory();

        if (flightEditForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadFlights();
        }
    }

    private void ButtonEdit_Click(object sender, EventArgs e)
    {
        var selectedFlight = GetSelectedFlight();

        if (selectedFlight is null)
        {
            return;
        }

        using var flightEditForm = _flightEditFormFactory();
        flightEditForm.LoadFlight(selectedFlight);

        if (flightEditForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadFlights();
        }
    }

    private void ButtonDelete_Click(object sender, EventArgs e)
    {
        var selectedFlight = GetSelectedFlight();

        if (selectedFlight is null)
        {
            return;
        }

        if (_flightOperationRepository.GetAll().Any(operation => operation.FlightId == selectedFlight.Id))
        {
            MessageBox.Show(
                "Нельзя удалить рейс: он используется в выполнении рейсов.",
                "Удаление рейса",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить рейс «{selectedFlight.Number}»?",
            "Удаление рейса",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            _flightRepository.Delete(selectedFlight.Id);
            LoadFlights();
        }
    }

    private Flight? GetSelectedFlight()
    {
        var selectedFlight = dataGridViewFlights.CurrentRow?.Tag as Flight;

        if (selectedFlight is null)
        {
            MessageBox.Show(
                "Выберите рейс из списка.",
                "Выбор записи",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        return selectedFlight;
    }

    private void LoadFlights()
    {
        dataGridViewFlights.Rows.Clear();

        var weekDays = _weekDayRepository.GetAll().ToList();

        foreach (var flight in _flightRepository.GetAll())
        {
            var rowIndex = dataGridViewFlights.Rows.Add(
                flight.Number,
                flight.Destination,
                flight.DepartureTime.ToString("HH:mm"),
                flight.ArrivalTime.ToString("HH:mm"),
                FormatOperatingDays(flight, weekDays));

            dataGridViewFlights.Rows[rowIndex].Tag = flight;
        }
    }

    private static string FormatOperatingDays(Flight flight, IReadOnlyCollection<WeekDay> weekDays)
    {
        var operatingDayNames = weekDays
            .Where(weekDay => flight.IsOperatedOn(weekDay.Id))
            .Select(weekDay => weekDay.Name)
            .ToList();

        return operatingDayNames.Count == weekDays.Count
            ? "Ежедневно"
            : string.Join(", ", operatingDayNames);
    }
}
