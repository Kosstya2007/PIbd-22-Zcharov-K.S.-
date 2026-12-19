namespace Pibd_22_Zacharov.K.S_OTP;

partial class FlightOperationAddForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        labelFlight = new Label();
        comboBoxFlight = new ComboBox();
        labelAircraft = new Label();
        comboBoxAircraft = new ComboBox();
        labelCapacity = new Label();
        labelCapacityValue = new Label();
        labelFlightDate = new Label();
        dateTimePickerFlightDate = new DateTimePicker();
        labelOccupiedSeats = new Label();
        numericUpDownOccupiedSeats = new NumericUpDown();
        labelStatus = new Label();
        comboBoxStatus = new ComboBox();
        buttonSave = new Button();
        buttonCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numericUpDownOccupiedSeats).BeginInit();
        SuspendLayout();
        labelFlight.Name = "labelFlight";
        labelFlight.AutoSize = true;
        labelFlight.Location = new Point(20, 23);
        labelFlight.Text = "Рейс:";
        labelFlight.TabIndex = 0;
        comboBoxFlight.Name = "comboBoxFlight";
        comboBoxFlight.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxFlight.FormattingEnabled = true;
        comboBoxFlight.Location = new Point(200, 20);
        comboBoxFlight.Size = new Size(260, 23);
        comboBoxFlight.TabIndex = 1;
        comboBoxFlight.Format += ComboBoxFlight_Format;
        labelAircraft.Name = "labelAircraft";
        labelAircraft.AutoSize = true;
        labelAircraft.Location = new Point(20, 61);
        labelAircraft.Text = "Самолет:";
        labelAircraft.TabIndex = 2;
        comboBoxAircraft.Name = "comboBoxAircraft";
        comboBoxAircraft.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxAircraft.FormattingEnabled = true;
        comboBoxAircraft.Location = new Point(200, 58);
        comboBoxAircraft.Size = new Size(260, 23);
        comboBoxAircraft.TabIndex = 3;
        comboBoxAircraft.Format += ComboBoxAircraft_Format;
        comboBoxAircraft.SelectedIndexChanged += ComboBoxAircraft_SelectedIndexChanged;
        labelCapacity.Name = "labelCapacity";
        labelCapacity.AutoSize = true;
        labelCapacity.Location = new Point(20, 99);
        labelCapacity.Text = "Вместимость самолета:";
        labelCapacity.TabIndex = 4;
        labelCapacityValue.Name = "labelCapacityValue";
        labelCapacityValue.AutoSize = true;
        labelCapacityValue.Location = new Point(200, 99);
        labelCapacityValue.Text = "—";
        labelCapacityValue.TabIndex = 5;
        labelFlightDate.Name = "labelFlightDate";
        labelFlightDate.AutoSize = true;
        labelFlightDate.Location = new Point(20, 137);
        labelFlightDate.Text = "Дата выполнения:";
        labelFlightDate.TabIndex = 6;
        dateTimePickerFlightDate.Name = "dateTimePickerFlightDate";
        dateTimePickerFlightDate.Format = DateTimePickerFormat.Short;
        dateTimePickerFlightDate.Location = new Point(200, 134);
        dateTimePickerFlightDate.Size = new Size(130, 23);
        dateTimePickerFlightDate.TabIndex = 7;
        labelOccupiedSeats.Name = "labelOccupiedSeats";
        labelOccupiedSeats.AutoSize = true;
        labelOccupiedSeats.Location = new Point(20, 175);
        labelOccupiedSeats.Text = "Занято мест:";
        labelOccupiedSeats.TabIndex = 8;
        numericUpDownOccupiedSeats.Name = "numericUpDownOccupiedSeats";
        numericUpDownOccupiedSeats.Location = new Point(200, 172);
        numericUpDownOccupiedSeats.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numericUpDownOccupiedSeats.Size = new Size(100, 23);
        numericUpDownOccupiedSeats.TabIndex = 9;
        labelStatus.Name = "labelStatus";
        labelStatus.AutoSize = true;
        labelStatus.Location = new Point(20, 213);
        labelStatus.Text = "Статус:";
        labelStatus.TabIndex = 10;
        comboBoxStatus.Name = "comboBoxStatus";
        comboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxStatus.FormattingEnabled = true;
        comboBoxStatus.Location = new Point(200, 210);
        comboBoxStatus.Size = new Size(260, 23);
        comboBoxStatus.TabIndex = 11;
        comboBoxStatus.Format += ComboBoxStatus_Format;
        buttonSave.Name = "buttonSave";
        buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonSave.Location = new Point(270, 270);
        buttonSave.Size = new Size(95, 30);
        buttonSave.TabIndex = 12;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(375, 270);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 13;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(490, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FlightOperationAddForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавление выполнения рейса";
        Controls.Add(labelFlight);
        Controls.Add(comboBoxFlight);
        Controls.Add(labelAircraft);
        Controls.Add(comboBoxAircraft);
        Controls.Add(labelCapacity);
        Controls.Add(labelCapacityValue);
        Controls.Add(labelFlightDate);
        Controls.Add(dateTimePickerFlightDate);
        Controls.Add(labelOccupiedSeats);
        Controls.Add(numericUpDownOccupiedSeats);
        Controls.Add(labelStatus);
        Controls.Add(comboBoxStatus);
        Controls.Add(buttonSave);
        Controls.Add(buttonCancel);
        ((System.ComponentModel.ISupportInitialize)numericUpDownOccupiedSeats).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelFlight;
    private ComboBox comboBoxFlight;
    private Label labelAircraft;
    private ComboBox comboBoxAircraft;
    private Label labelCapacity;
    private Label labelCapacityValue;
    private Label labelFlightDate;
    private DateTimePicker dateTimePickerFlightDate;
    private Label labelOccupiedSeats;
    private NumericUpDown numericUpDownOccupiedSeats;
    private Label labelStatus;
    private ComboBox comboBoxStatus;
    private Button buttonSave;
    private Button buttonCancel;
}
