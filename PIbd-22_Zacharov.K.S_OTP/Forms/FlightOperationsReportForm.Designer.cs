namespace Pibd_22_Zacharov.K.S_OTP;

partial class FlightOperationsReportForm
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
        labelDateFrom = new Label();
        dateTimePickerDateFrom = new DateTimePicker();
        labelDateTo = new Label();
        dateTimePickerDateTo = new DateTimePicker();
        buttonGenerate = new Button();
        buttonCancel = new Button();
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
        comboBoxFlight.Format += ComboBoxFlight_Format;
        comboBoxFlight.TabIndex = 1;
        labelDateFrom.Name = "labelDateFrom";
        labelDateFrom.AutoSize = true;
        labelDateFrom.Location = new Point(20, 61);
        labelDateFrom.Text = "Дата с:";
        labelDateFrom.TabIndex = 2;
        dateTimePickerDateFrom.Name = "dateTimePickerDateFrom";
        dateTimePickerDateFrom.Format = DateTimePickerFormat.Short;
        dateTimePickerDateFrom.Location = new Point(200, 58);
        dateTimePickerDateFrom.Size = new Size(130, 23);
        dateTimePickerDateFrom.TabIndex = 3;
        labelDateTo.Name = "labelDateTo";
        labelDateTo.AutoSize = true;
        labelDateTo.Location = new Point(20, 99);
        labelDateTo.Text = "Дата по:";
        labelDateTo.TabIndex = 4;
        dateTimePickerDateTo.Name = "dateTimePickerDateTo";
        dateTimePickerDateTo.Format = DateTimePickerFormat.Short;
        dateTimePickerDateTo.Location = new Point(200, 96);
        dateTimePickerDateTo.Size = new Size(130, 23);
        dateTimePickerDateTo.TabIndex = 5;
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonGenerate.Location = new Point(250, 150);
        buttonGenerate.Size = new Size(120, 30);
        buttonGenerate.TabIndex = 6;
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.UseVisualStyleBackColor = true;
        buttonGenerate.Click += ButtonGenerate_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(380, 150);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonGenerate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(495, 200);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FlightOperationsReportForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Выполнение рейсов и продажи";
        Controls.Add(labelFlight);
        Controls.Add(comboBoxFlight);
        Controls.Add(labelDateFrom);
        Controls.Add(dateTimePickerDateFrom);
        Controls.Add(labelDateTo);
        Controls.Add(dateTimePickerDateTo);
        Controls.Add(buttonGenerate);
        Controls.Add(buttonCancel);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelFlight;
    private ComboBox comboBoxFlight;
    private Label labelDateFrom;
    private DateTimePicker dateTimePickerDateFrom;
    private Label labelDateTo;
    private DateTimePicker dateTimePickerDateTo;
    private Button buttonGenerate;
    private Button buttonCancel;
}
