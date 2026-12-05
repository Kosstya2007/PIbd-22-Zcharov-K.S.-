namespace Pibd_22_Zacharov.K.S_OTP;

public partial class FlightEditForm : Form
{
    private readonly IFlightRepository _flightRepository;
    private readonly IWeekDayRepository _weekDayRepository;
    private Flight? _editedFlight;

    public FlightEditForm(IFlightRepository flightRepository, IWeekDayRepository weekDayRepository)
    {
        InitializeComponent();

        _flightRepository = flightRepository;
        _weekDayRepository = weekDayRepository;
        InitializeInputControls();
    }

    public void LoadFlight(Flight flight)
    {
        _editedFlight = flight;

        Text = "Изменение рейса";
        textBoxFlightNumber.Text = flight.Number;
        textBoxDestination.Text = flight.Destination;
        dateTimePickerDepartureTime.Value = DateTime.Today.Add(flight.DepartureTime.ToTimeSpan());
        dateTimePickerArrivalTime.Value = DateTime.Today.Add(flight.ArrivalTime.ToTimeSpan());

        for (var index = 0; index < checkedListBoxOperatingDays.Items.Count; index++)
        {
            var weekDay = (WeekDay)checkedListBoxOperatingDays.Items[index];
            checkedListBoxOperatingDays.SetItemChecked(index, flight.IsOperatedOn(weekDay.Id));
        }
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        var validationError = ValidateInput();

        if (validationError is not null)
        {
            MessageBox.Show(validationError, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SaveFlight();
        DialogResult = DialogResult.OK;
    }

    private void InitializeInputControls()
    {
        dateTimePickerDepartureTime.Value = DateTime.Today.AddHours(8);
        dateTimePickerArrivalTime.Value = DateTime.Today.AddHours(10);

        checkedListBoxOperatingDays.DisplayMember = nameof(WeekDay.Name);

        foreach (var weekDay in _weekDayRepository.GetAll())
        {
            checkedListBoxOperatingDays.Items.Add(weekDay);
        }
    }

    private string? ValidateInput()
    {
        var flightNumber = textBoxFlightNumber.Text.Trim();

        if (flightNumber.Length == 0)
        {
            return "Укажите номер рейса.";
        }

        if (IsFlightNumberTaken(flightNumber))
        {
            return "Рейс с таким номером уже существует.";
        }

        if (textBoxDestination.Text.Trim().Length == 0)
        {
            return "Укажите пункт назначения.";
        }

        if (GetSelectedTime(dateTimePickerDepartureTime) == GetSelectedTime(dateTimePickerArrivalTime))
        {
            return "Время прибытия не должно совпадать со временем вылета.";
        }

        if (checkedListBoxOperatingDays.CheckedItems.Count == 0)
        {
            return "Выберите хотя бы один день выполнения рейса.";
        }

        return null;
    }

    private bool IsFlightNumberTaken(string flightNumber)
    {
        var editedFlightId = _editedFlight?.Id ?? 0;

        return _flightRepository.GetAll().Any(flight =>
            flight.Id != editedFlightId &&
            string.Equals(flight.Number, flightNumber, StringComparison.OrdinalIgnoreCase));
    }

    private static TimeOnly GetSelectedTime(DateTimePicker picker)
    {
        return new TimeOnly(picker.Value.Hour, picker.Value.Minute);
    }

    private void SaveFlight()
    {
        var flightId = _editedFlight?.Id ?? 0;

        var operatingDays = checkedListBoxOperatingDays.CheckedItems
            .Cast<WeekDay>()
            .Select(weekDay => FlightDayOfWeek.Create(flightId, weekDay.Id));

        var flight = Flight.Create(
            flightId,
            textBoxFlightNumber.Text,
            textBoxDestination.Text,
            GetSelectedTime(dateTimePickerDepartureTime),
            GetSelectedTime(dateTimePickerArrivalTime),
            operatingDays);

        if (_editedFlight is null)
        {
            _flightRepository.Create(flight);
        }
        else
        {
            _flightRepository.Update(flight);
        }
    }
}
