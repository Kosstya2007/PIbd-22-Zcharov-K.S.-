namespace Pibd_22_Zacharov.K.S_OTP;

partial class AircraftEditForm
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
        labelModel = new Label();
        textBoxModel = new TextBox();
        labelCapacity = new Label();
        numericUpDownCapacity = new NumericUpDown();
        labelEquipment = new Label();
        checkedListBoxEquipment = new CheckedListBox();
        buttonSave = new Button();
        buttonCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity).BeginInit();
        SuspendLayout();
        labelModel.Name = "labelModel";
        labelModel.AutoSize = true;
        labelModel.Location = new Point(20, 23);
        labelModel.Text = "Модель:";
        labelModel.TabIndex = 0;
        textBoxModel.Name = "textBoxModel";
        textBoxModel.Location = new Point(150, 20);
        textBoxModel.MaxLength = 50;
        textBoxModel.Size = new Size(250, 23);
        textBoxModel.TabIndex = 1;
        labelCapacity.Name = "labelCapacity";
        labelCapacity.AutoSize = true;
        labelCapacity.Location = new Point(20, 61);
        labelCapacity.Text = "Вместимость:";
        labelCapacity.TabIndex = 2;
        numericUpDownCapacity.Name = "numericUpDownCapacity";
        numericUpDownCapacity.Location = new Point(150, 58);
        numericUpDownCapacity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        numericUpDownCapacity.Size = new Size(100, 23);
        numericUpDownCapacity.TabIndex = 3;
        numericUpDownCapacity.Value = new decimal(new int[] { 100, 0, 0, 0 });
        labelEquipment.Name = "labelEquipment";
        labelEquipment.AutoSize = true;
        labelEquipment.Location = new Point(20, 99);
        labelEquipment.Text = "Оборудование:";
        labelEquipment.TabIndex = 4;
        checkedListBoxEquipment.Name = "checkedListBoxEquipment";
        checkedListBoxEquipment.CheckOnClick = true;
        checkedListBoxEquipment.FormattingEnabled = true;
        checkedListBoxEquipment.IntegralHeight = false;
        checkedListBoxEquipment.Location = new Point(150, 96);
        checkedListBoxEquipment.Size = new Size(250, 110);
        checkedListBoxEquipment.TabIndex = 5;
        buttonSave.Name = "buttonSave";
        buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonSave.Location = new Point(200, 240);
        buttonSave.Size = new Size(95, 30);
        buttonSave.TabIndex = 6;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonCancel.Location = new Point(305, 240);
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = buttonSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(420, 290);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AircraftEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавление самолета";
        Controls.Add(labelModel);
        Controls.Add(textBoxModel);
        Controls.Add(labelCapacity);
        Controls.Add(numericUpDownCapacity);
        Controls.Add(labelEquipment);
        Controls.Add(checkedListBoxEquipment);
        Controls.Add(buttonSave);
        Controls.Add(buttonCancel);
        ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelModel;
    private TextBox textBoxModel;
    private Label labelCapacity;
    private NumericUpDown numericUpDownCapacity;
    private Label labelEquipment;
    private CheckedListBox checkedListBoxEquipment;
    private Button buttonSave;
    private Button buttonCancel;
}
