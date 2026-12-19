

namespace Pibd_22_Zacharov.K.S_OTP;

public partial class FlightOperationListForm : Form
{
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IFlightRepository _flightRepository;
    private readonly IAircraftRepository _aircraftRepository;
    private readonly Func<FlightOperationAddForm> _flightOperationAddFormFactory;

    public FlightOperationListForm(
        IFlightOperationRepository flightOperationRepository,
        IFlightRepository flightRepository,
        IAircraftRepository aircraftRepository,
        Func<FlightOperationAddForm> flightOperationAddFormFactory)
    {
        InitializeComponent();

        _flightOperationRepository = flightOperationRepository;
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        _flightOperationAddFormFactory = flightOperationAddFormFactory;
    }

    private void FlightOperationListForm_Load(object sender, EventArgs e)
    {
        DataGridViewHelper.AddTextColumns(
            dataGridViewFlightOperations,
            "Дата",
            "Рейс",
            "Пункт назначения",
            "Самолет",
            "Занято мест",
            "Вместимость",
            "Статус");

        LoadFlightOperations();
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        using var flightOperationAddForm = _flightOperationAddFormFactory();

        if (flightOperationAddForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadFlightOperations();
        }
    }

    private void LoadFlightOperations()
    {
        dataGridViewFlightOperations.Rows.Clear();

        var operations = _flightOperationRepository.GetAll()
            .OrderBy(operation => operation.Date)
            .ThenBy(operation => operation.FlightId);

        foreach (var operation in operations)
        {
            var flight = _flightRepository.GetById(operation.FlightId);
            var aircraft = _aircraftRepository.GetById(operation.AircraftId);

            dataGridViewFlightOperations.Rows.Add(
                operation.Date.ToString("dd.MM.yyyy"),
                flight?.Number,
                flight?.Destination,
                aircraft?.Model,
                operation.OccupiedSeats,
                operation.Capacity,
                FlightStatusHelper.GetDisplayName(operation.Status));
        }
    }
}
