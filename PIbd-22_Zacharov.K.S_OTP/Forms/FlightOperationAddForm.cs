

namespace Pibd_22_Zacharov.K.S_OTP;

public partial class FlightOperationAddForm : Form
{
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IFlightRepository _flightRepository;
    private readonly IAircraftRepository _aircraftRepository;

    public FlightOperationAddForm(
        IFlightOperationRepository flightOperationRepository,
        IFlightRepository flightRepository,
        IAircraftRepository aircraftRepository)
    {
        InitializeComponent();

        _flightOperationRepository = flightOperationRepository;
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        FillSelectionLists();
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        var validationError = ValidateInput();

        if (validationError is not null)
        {
            MessageBox.Show(validationError, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SaveFlightOperation();
        DialogResult = DialogResult.OK;
    }

    private void ComboBoxFlight_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Flight flight)
        {
            e.Value = $"{flight.Number} — {flight.Destination}";
        }
    }

    private void ComboBoxAircraft_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Aircraft aircraft)
        {
            e.Value = $"{aircraft.Model} ({aircraft.Capacity} мест)";
        }
    }

    private void ComboBoxStatus_Format(object sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is FlightStatus status)
        {
            e.Value = FlightStatusHelper.GetDisplayName(status);
        }
    }

    private void ComboBoxAircraft_SelectedIndexChanged(object sender, EventArgs e)
    {
        labelCapacityValue.Text = comboBoxAircraft.SelectedItem is Aircraft aircraft
            ? aircraft.Capacity.ToString()
            : "—";
    }

    private void FillSelectionLists()
    {
        comboBoxFlight.DataSource = _flightRepository.GetAll().ToList();
        comboBoxAircraft.DataSource = _aircraftRepository.GetAll().ToList();
        comboBoxStatus.DataSource = Enum.GetValues<FlightStatus>();
    }

    private DateOnly GetFlightDate()
    {
        return DateOnly.FromDateTime(dateTimePickerFlightDate.Value);
    }

    private FlightStatus GetSelectedStatus()
    {
        return comboBoxStatus.SelectedItem is FlightStatus status ? status : FlightStatus.Scheduled;
    }

    private string? ValidateInput()
    {
        if (comboBoxFlight.SelectedItem is not Flight flight)
        {
            return "Выберите рейс.";
        }

        if (comboBoxAircraft.SelectedItem is not Aircraft aircraft)
        {
            return "Выберите самолет.";
        }

        var flightDate = GetFlightDate();

        if (!flight.IsOperatedOn(WeekDay.GetIdForDate(flightDate)))
        {
            return $"Рейс {flight.Number} не выполняется в выбранный день недели.";
        }

        if (IsOperationRegistered(flight, flightDate))
        {
            return "Выполнение этого рейса на выбранную дату уже внесено.";
        }

        if (numericUpDownOccupiedSeats.Value > aircraft.Capacity)
        {
            return $"Количество занятых мест не может превышать вместимость самолета ({aircraft.Capacity}).";
        }

        if (GetSelectedStatus() == FlightStatus.Completed && flightDate > DateOnly.FromDateTime(DateTime.Today))
        {
            return "Нельзя отметить рейс выполненным: дата рейса еще не наступила.";
        }

        return null;
    }

    private bool IsOperationRegistered(Flight flight, DateOnly flightDate)
    {
        return _flightOperationRepository.GetAll()
            .Any(operation => operation.FlightId == flight.Id && operation.Date == flightDate);
    }

    private void SaveFlightOperation()
    {
        var flight = (Flight)comboBoxFlight.SelectedItem!;
        var aircraft = (Aircraft)comboBoxAircraft.SelectedItem!;

        var flightOperation = FlightOperation.Create(
            0,
            GetFlightDate(),
            (int)numericUpDownOccupiedSeats.Value,
            aircraft.Capacity,
            flight.Id,
            aircraft.Id,
            GetSelectedStatus());

        _flightOperationRepository.Create(flightOperation);
    }
}
