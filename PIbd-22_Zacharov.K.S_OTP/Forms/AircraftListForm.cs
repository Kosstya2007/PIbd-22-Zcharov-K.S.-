

namespace Pibd_22_Zacharov.K.S_OTP;

public partial class AircraftListForm : Form
{
    private readonly IAircraftRepository _aircraftRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly Func<AircraftEditForm> _aircraftEditFormFactory;

    public AircraftListForm(
        IAircraftRepository aircraftRepository,
        IFlightOperationRepository flightOperationRepository,
        Func<AircraftEditForm> aircraftEditFormFactory)
    {
        InitializeComponent();

        _aircraftRepository = aircraftRepository;
        _flightOperationRepository = flightOperationRepository;
        _aircraftEditFormFactory = aircraftEditFormFactory;
    }

    private void AircraftListForm_Load(object sender, EventArgs e)
    {
        DataGridViewHelper.AddTextColumns(dataGridViewAircrafts, "Модель", "Вместимость", "Оборудование");
        LoadAircrafts();
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        using var aircraftEditForm = _aircraftEditFormFactory();

        if (aircraftEditForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadAircrafts();
        }
    }

    private void ButtonEdit_Click(object sender, EventArgs e)
    {
        var selectedAircraft = GetSelectedAircraft();

        if (selectedAircraft is null)
        {
            return;
        }

        using var aircraftEditForm = _aircraftEditFormFactory();
        aircraftEditForm.LoadAircraft(selectedAircraft);

        if (aircraftEditForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadAircrafts();
        }
    }

    private void ButtonDelete_Click(object sender, EventArgs e)
    {
        var selectedAircraft = GetSelectedAircraft();

        if (selectedAircraft is null)
        {
            return;
        }

        if (_flightOperationRepository.GetAll().Any(operation => operation.AircraftId == selectedAircraft.Id))
        {
            MessageBox.Show(
                "Нельзя удалить самолет: он используется в выполнении рейсов.",
                "Удаление самолета",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить самолет «{selectedAircraft.Model}»?",
            "Удаление самолета",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            _aircraftRepository.Delete(selectedAircraft.Id);
            LoadAircrafts();
        }
    }

    private Aircraft? GetSelectedAircraft()
    {
        var selectedAircraft = dataGridViewAircrafts.CurrentRow?.Tag as Aircraft;

        if (selectedAircraft is null)
        {
            MessageBox.Show(
                "Выберите самолет из списка.",
                "Выбор записи",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        return selectedAircraft;
    }

    private void LoadAircrafts()
    {
        dataGridViewAircrafts.Rows.Clear();

        foreach (var aircraft in _aircraftRepository.GetAll())
        {
            var rowIndex = dataGridViewAircrafts.Rows.Add(
                aircraft.Model,
                aircraft.Capacity,
                AircraftEquipmentHelper.ToDisplayString(aircraft.Equipment));

            dataGridViewAircrafts.Rows[rowIndex].Tag = aircraft;
        }
    }
}
