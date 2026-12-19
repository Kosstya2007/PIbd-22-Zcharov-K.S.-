namespace Pibd_22_Zacharov.K.S_OTP;

partial class FlightEditForm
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
        labelFlightNumber = new Label();
        textBoxFlightNumber = new TextBox();
        labelDestination = new Label();
        textBoxDestination = new TextBox();
        labelDepartureTime = new Label();
        dateTimePickerDepartureTime = new DateTimePicker();
        labelArrivalTime = new Label();
        dateTimePickerArrivalTime = new DateTimePicker();
        labelOperatingDays = new Label();
        checkedListBoxOperatingDays = new CheckedListBox();
        buttonSave = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        labelFlightNumber.Name = "labelFlightNumber";
        labelFlightNumber.AutoSize = true;
        labelFlightNumber.Location = new Point(20, 23);
        labelFlightNumber.Text = "Номер рейса:";
        labelFlightNumber.TabIndex = 0;
        textBoxFlightNumber.Name = "textBoxFlightNumber";
        textBoxFlightNumber.Location = new Point(170, 20);
        textBoxFlightNumber.MaxLength = 10;
        textBoxFlightNumber.Size = new Size(220, 23);
        textBoxFlightNumber.TabIndex = 1;
        labelDestination.Name = "labelDestination";
        labelDestination.AutoSize = true;
        labelDestination.Location = new Point(20, 58);
        labelDestination.Text = "Пункт назначения:";
        labelDestination.TabIndex = 2;
        textBoxDestination.Name = "textBoxDestination";
        textBoxDestination.Location = new Point(170, 55);
        textBoxDestination.MaxLength = 255;
        textBoxDestination.Size = new Size(220, 23);
        textBoxDestination.TabIndex = 3;
        labelDepartureTime.Name = "labelDepartureTime";
        labelDepartureTime.AutoSize = true;
        labelDepartureTime.Location = new Point(20, 93);
        labelDepartureTime.Text = "Время вылета:";
        labelDepartureTime.TabIndex = 4;
        dateTimePickerDepartureTime.Name = "dateTimePickerDepartureTime";
        dateTimePickerDepartureTime.CustomFormat = "HH:mm";
        dateTimePickerDepartureTime.Format = DateTimePickerFormat.Custom;
        dateTimePickerDepartureTime.Location = new Point(170, 90);
        dateTimePickerDepartureTime.Size = new Size(80, 23);
        dateTimePickerDepartureTime.ShowUpDown = true;
        dateTimePickerDepartureTime.TabIndex = 5;
        labelArrivalTime.Name = "labelArrivalTime";
        labelArrivalTime.AutoSize = true;
        labelArrivalTime.Location = new Point(20, 128);
        labelArrivalTime.Text = "Время прибытия:";
        labelArrivalTime.TabIndex = 6;
        dateTimePickerArrivalTime.Name = "dateTimePickerArrivalTime";
        dateTimePickerArrivalTime.CustomFormat = "HH:mm";
        dateTimePickerArrivalTime.Format = DateTimePickerFormat.Custom;
        dateTimePickerArrivalTime.Location = new Point(170, 125);
        dateTimePickerArrivalTime.Size = new Size(80, 23);
        dateTimePickerArrivalTime.ShowUpDown = true;
        dateTimePickerArrivalTime.TabIndex = 7;
        labelOperatingDays.Name = "labelOperatingDays";
        labelOperatingDays.AutoSize = true;
        labelOperatingDays.Location = new Point(20, 163);
        labelOperatingDays.Text = "Дни выполнения:";
        labelOperatingDays.TabIndex = 8;
        checkedListBoxOperatingDays.Name = "checkedListBoxOperatingDays";
        checkedListBoxOperatingDays.CheckOnClick = true;
        checkedListBoxOperatingDays.FormattingEnabled = true;
        checkedListBoxOperatingDays.IntegralHeight = false;
        checkedListBoxOperatingDays.Location = new Point(170, 160);
        checkedListBoxOperatingDays.Size = new Size(220, 130);
        checkedListBoxOperatingDays.TabIndex = 9;
        buttonSave.Name = "buttonSave";
        buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonSave.Location = new Point(200, 310);
        buttonSave.Size = new Size(95, 30);
        buttonSave.TabIndex = 10;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(305, 310);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 11;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(420, 360);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FlightEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавление рейса";
        Controls.Add(labelFlightNumber);
        Controls.Add(textBoxFlightNumber);
        Controls.Add(labelDestination);
        Controls.Add(textBoxDestination);
        Controls.Add(labelDepartureTime);
        Controls.Add(dateTimePickerDepartureTime);
        Controls.Add(labelArrivalTime);
        Controls.Add(dateTimePickerArrivalTime);
        Controls.Add(labelOperatingDays);
        Controls.Add(checkedListBoxOperatingDays);
        Controls.Add(buttonSave);
        Controls.Add(buttonCancel);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelFlightNumber;
    private TextBox textBoxFlightNumber;
    private Label labelDestination;
    private TextBox textBoxDestination;
    private Label labelDepartureTime;
    private DateTimePicker dateTimePickerDepartureTime;
    private Label labelArrivalTime;
    private DateTimePicker dateTimePickerArrivalTime;
    private Label labelOperatingDays;
    private CheckedListBox checkedListBoxOperatingDays;
    private Button buttonSave;
    private Button buttonCancel;
}
