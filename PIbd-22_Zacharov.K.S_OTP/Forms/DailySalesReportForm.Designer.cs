namespace Pibd_22_Zacharov.K.S_OTP;

partial class DailySalesReportForm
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
        labelReportDate = new Label();
        dateTimePickerReportDate = new DateTimePicker();
        buttonGenerate = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        labelReportDate.Name = "labelReportDate";
        labelReportDate.AutoSize = true;
        labelReportDate.Location = new Point(20, 23);
        labelReportDate.Text = "Дата продаж:";
        labelReportDate.TabIndex = 0;
        dateTimePickerReportDate.Name = "dateTimePickerReportDate";
        dateTimePickerReportDate.Format = DateTimePickerFormat.Short;
        dateTimePickerReportDate.Location = new Point(200, 20);
        dateTimePickerReportDate.Size = new Size(130, 23);
        dateTimePickerReportDate.TabIndex = 1;
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonGenerate.Location = new Point(250, 70);
        buttonGenerate.Size = new Size(120, 30);
        buttonGenerate.TabIndex = 2;
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.UseVisualStyleBackColor = true;
        buttonGenerate.Click += ButtonGenerate_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(380, 70);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 3;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonGenerate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(495, 120);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DailySalesReportForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Продажи по рейсам";
        Controls.Add(labelReportDate);
        Controls.Add(dateTimePickerReportDate);
        Controls.Add(buttonGenerate);
        Controls.Add(buttonCancel);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelReportDate;
    private DateTimePicker dateTimePickerReportDate;
    private Button buttonGenerate;
    private Button buttonCancel;
}
