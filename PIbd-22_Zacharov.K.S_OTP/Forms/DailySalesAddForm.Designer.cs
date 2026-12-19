namespace Pibd_22_Zacharov.K.S_OTP;

partial class DailySalesAddForm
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
        labelFlightOperation = new Label();
        comboBoxFlightOperation = new ComboBox();
        labelSalesDate = new Label();
        dateTimePickerSalesDate = new DateTimePicker();
        labelTicketsSold = new Label();
        numericUpDownTicketsSold = new NumericUpDown();
        labelRevenue = new Label();
        numericUpDownRevenue = new NumericUpDown();
        buttonSave = new Button();
        buttonCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numericUpDownTicketsSold).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDownRevenue).BeginInit();
        SuspendLayout();
        labelFlightOperation.Name = "labelFlightOperation";
        labelFlightOperation.AutoSize = true;
        labelFlightOperation.Location = new Point(20, 23);
        labelFlightOperation.Text = "Выполнение рейса:";
        labelFlightOperation.TabIndex = 0;
        comboBoxFlightOperation.Name = "comboBoxFlightOperation";
        comboBoxFlightOperation.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxFlightOperation.FormattingEnabled = true;
        comboBoxFlightOperation.Location = new Point(180, 20);
        comboBoxFlightOperation.Size = new Size(320, 23);
        comboBoxFlightOperation.TabIndex = 1;
        comboBoxFlightOperation.Format += ComboBoxFlightOperation_Format;
        labelSalesDate.Name = "labelSalesDate";
        labelSalesDate.AutoSize = true;
        labelSalesDate.Location = new Point(20, 61);
        labelSalesDate.Text = "Дата продаж:";
        labelSalesDate.TabIndex = 2;
        dateTimePickerSalesDate.Name = "dateTimePickerSalesDate";
        dateTimePickerSalesDate.Format = DateTimePickerFormat.Short;
        dateTimePickerSalesDate.Location = new Point(180, 58);
        dateTimePickerSalesDate.Size = new Size(130, 23);
        dateTimePickerSalesDate.TabIndex = 3;
        labelTicketsSold.Name = "labelTicketsSold";
        labelTicketsSold.AutoSize = true;
        labelTicketsSold.Location = new Point(20, 99);
        labelTicketsSold.Text = "Продано билетов:";
        labelTicketsSold.TabIndex = 4;
        numericUpDownTicketsSold.Name = "numericUpDownTicketsSold";
        numericUpDownTicketsSold.Location = new Point(180, 96);
        numericUpDownTicketsSold.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numericUpDownTicketsSold.Size = new Size(100, 23);
        numericUpDownTicketsSold.TabIndex = 5;
        labelRevenue.Name = "labelRevenue";
        labelRevenue.AutoSize = true;
        labelRevenue.Location = new Point(20, 137);
        labelRevenue.Text = "Выручка, руб.:";
        labelRevenue.TabIndex = 6;
        numericUpDownRevenue.Name = "numericUpDownRevenue";
        numericUpDownRevenue.Location = new Point(180, 134);
        numericUpDownRevenue.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numericUpDownRevenue.Size = new Size(140, 23);
        numericUpDownRevenue.TabIndex = 7;
        numericUpDownRevenue.DecimalPlaces = 2;
        numericUpDownRevenue.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numericUpDownRevenue.ThousandsSeparator = true;
        buttonSave.Name = "buttonSave";
        buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonSave.Location = new Point(300, 200);
        buttonSave.Size = new Size(95, 30);
        buttonSave.TabIndex = 8;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(405, 200);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 9;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(520, 250);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DailySalesAddForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавление ежедневных продаж";
        Controls.Add(labelFlightOperation);
        Controls.Add(comboBoxFlightOperation);
        Controls.Add(labelSalesDate);
        Controls.Add(dateTimePickerSalesDate);
        Controls.Add(labelTicketsSold);
        Controls.Add(numericUpDownTicketsSold);
        Controls.Add(labelRevenue);
        Controls.Add(numericUpDownRevenue);
        Controls.Add(buttonSave);
        Controls.Add(buttonCancel);
        ((System.ComponentModel.ISupportInitialize)numericUpDownTicketsSold).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDownRevenue).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelFlightOperation;
    private ComboBox comboBoxFlightOperation;
    private Label labelSalesDate;
    private DateTimePicker dateTimePickerSalesDate;
    private Label labelTicketsSold;
    private NumericUpDown numericUpDownTicketsSold;
    private Label labelRevenue;
    private NumericUpDown numericUpDownRevenue;
    private Button buttonSave;
    private Button buttonCancel;
}
