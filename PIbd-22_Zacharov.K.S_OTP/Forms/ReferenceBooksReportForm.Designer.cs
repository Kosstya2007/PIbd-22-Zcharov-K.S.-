namespace Pibd_22_Zacharov.K.S_OTP;

partial class ReferenceBooksReportForm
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
        labelReferenceBooks = new Label();
        checkBoxFlights = new CheckBox();
        checkBoxAircrafts = new CheckBox();
        checkBoxWeekDays = new CheckBox();
        buttonGenerate = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        labelReferenceBooks.Name = "labelReferenceBooks";
        labelReferenceBooks.AutoSize = true;
        labelReferenceBooks.Location = new Point(20, 23);
        labelReferenceBooks.Text = "Справочники:";
        labelReferenceBooks.TabIndex = 0;
        checkBoxFlights.Name = "checkBoxFlights";
        checkBoxFlights.AutoSize = true;
        checkBoxFlights.Checked = true;
        checkBoxFlights.CheckState = CheckState.Checked;
        checkBoxFlights.Location = new Point(200, 22);
        checkBoxFlights.Text = "Рейсы";
        checkBoxFlights.UseVisualStyleBackColor = true;
        checkBoxFlights.TabIndex = 1;
        checkBoxAircrafts.Name = "checkBoxAircrafts";
        checkBoxAircrafts.AutoSize = true;
        checkBoxAircrafts.Checked = true;
        checkBoxAircrafts.CheckState = CheckState.Checked;
        checkBoxAircrafts.Location = new Point(200, 52);
        checkBoxAircrafts.Text = "Самолеты";
        checkBoxAircrafts.UseVisualStyleBackColor = true;
        checkBoxAircrafts.TabIndex = 2;
        checkBoxWeekDays.Name = "checkBoxWeekDays";
        checkBoxWeekDays.AutoSize = true;
        checkBoxWeekDays.Checked = true;
        checkBoxWeekDays.CheckState = CheckState.Checked;
        checkBoxWeekDays.Location = new Point(200, 82);
        checkBoxWeekDays.Text = "Дни недели";
        checkBoxWeekDays.UseVisualStyleBackColor = true;
        checkBoxWeekDays.TabIndex = 3;
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonGenerate.Location = new Point(250, 130);
        buttonGenerate.Size = new Size(120, 30);
        buttonGenerate.TabIndex = 4;
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.UseVisualStyleBackColor = true;
        buttonGenerate.Click += ButtonGenerate_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(380, 130);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 5;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonGenerate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(495, 180);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReferenceBooksReportForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчет по справочникам";
        Controls.Add(labelReferenceBooks);
        Controls.Add(checkBoxFlights);
        Controls.Add(checkBoxAircrafts);
        Controls.Add(checkBoxWeekDays);
        Controls.Add(buttonGenerate);
        Controls.Add(buttonCancel);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelReferenceBooks;
    private CheckBox checkBoxFlights;
    private CheckBox checkBoxAircrafts;
    private CheckBox checkBoxWeekDays;
    private Button buttonGenerate;
    private Button buttonCancel;
}
