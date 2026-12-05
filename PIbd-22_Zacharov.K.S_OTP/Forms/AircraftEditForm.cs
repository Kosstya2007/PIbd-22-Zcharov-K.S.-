

namespace Pibd_22_Zacharov.K.S_OTP;

public partial class AircraftEditForm : Form
{
    private readonly IAircraftRepository _aircraftRepository;
    private Aircraft? _editedAircraft;

    public AircraftEditForm(IAircraftRepository aircraftRepository)
    {
        InitializeComponent();

        _aircraftRepository = aircraftRepository;
        FillEquipmentList();
    }

    public void LoadAircraft(Aircraft aircraft)
    {
        _editedAircraft = aircraft;

        Text = "Изменение самолета";
        textBoxModel.Text = aircraft.Model;
        numericUpDownCapacity.Value = aircraft.Capacity;

        for (var index = 0; index < AircraftEquipmentHelper.SingleItems.Count; index++)
        {
            var isInstalled = aircraft.Equipment.HasFlag(AircraftEquipmentHelper.SingleItems[index]);
            checkedListBoxEquipment.SetItemChecked(index, isInstalled);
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

        SaveAircraft();
        DialogResult = DialogResult.OK;
    }

    private void FillEquipmentList()
    {
        foreach (var item in AircraftEquipmentHelper.SingleItems)
        {
            checkedListBoxEquipment.Items.Add(AircraftEquipmentHelper.GetDisplayName(item));
        }
    }

    private string? ValidateInput()
    {
        var model = textBoxModel.Text.Trim();

        if (model.Length == 0)
        {
            return "Укажите модель самолета.";
        }

        if (IsModelTaken(model))
        {
            return "Самолет с такой моделью уже существует.";
        }

        if (numericUpDownCapacity.Value < 1)
        {
            return "Вместимость должна быть больше нуля.";
        }

        return null;
    }

    private bool IsModelTaken(string model)
    {
        var editedAircraftId = _editedAircraft?.Id ?? 0;

        return _aircraftRepository.GetAll().Any(aircraft =>
            aircraft.Id != editedAircraftId &&
            string.Equals(aircraft.Model, model, StringComparison.OrdinalIgnoreCase));
    }

    private AircraftEquipment GetSelectedEquipment()
    {
        var equipment = AircraftEquipment.None;

        for (var index = 0; index < checkedListBoxEquipment.Items.Count; index++)
        {
            if (checkedListBoxEquipment.GetItemChecked(index))
            {
                equipment |= AircraftEquipmentHelper.SingleItems[index];
            }
        }

        return equipment;
    }

    private void SaveAircraft()
    {
        var aircraft = Aircraft.Create(
            _editedAircraft?.Id ?? 0,
            textBoxModel.Text,
            (int)numericUpDownCapacity.Value,
            GetSelectedEquipment());

        if (_editedAircraft is null)
        {
            _aircraftRepository.Create(aircraft);
        }
        else
        {
            _aircraftRepository.Update(aircraft);
        }
    }
}
