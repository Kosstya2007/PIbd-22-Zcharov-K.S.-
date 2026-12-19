namespace Pibd_22_Zacharov.K.S_OTP;

partial class FlightListForm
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
        dataGridViewFlights = new DataGridView();
        buttonAdd = new Button();
        buttonEdit = new Button();
        buttonDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFlights).BeginInit();
        SuspendLayout();
        dataGridViewFlights.Name = "dataGridViewFlights";
        dataGridViewFlights.AllowUserToAddRows = false;
        dataGridViewFlights.AllowUserToDeleteRows = false;
        dataGridViewFlights.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dataGridViewFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewFlights.BackgroundColor = SystemColors.Window;
        dataGridViewFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewFlights.Location = new Point(12, 12);
        dataGridViewFlights.MultiSelect = false;
        dataGridViewFlights.ReadOnly = true;
        dataGridViewFlights.RowHeadersVisible = false;
        dataGridViewFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewFlights.Size = new Size(736, 350);
        dataGridViewFlights.TabIndex = 0;
        buttonAdd.Name = "buttonAdd";
        buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonAdd.Location = new Point(12, 372);
        buttonAdd.Size = new Size(110, 32);
        buttonAdd.TabIndex = 1;
        buttonAdd.Text = "Добавить";
        buttonAdd.UseVisualStyleBackColor = true;
        buttonAdd.Click += ButtonAdd_Click;
        buttonEdit.Name = "buttonEdit";
        buttonEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonEdit.Location = new Point(128, 372);
        buttonEdit.Size = new Size(110, 32);
        buttonEdit.TabIndex = 2;
        buttonEdit.Text = "Изменить";
        buttonEdit.UseVisualStyleBackColor = true;
        buttonEdit.Click += ButtonEdit_Click;
        buttonDelete.Name = "buttonDelete";
        buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonDelete.Location = new Point(244, 372);
        buttonDelete.Size = new Size(110, 32);
        buttonDelete.TabIndex = 3;
        buttonDelete.Text = "Удалить";
        buttonDelete.UseVisualStyleBackColor = true;
        buttonDelete.Click += ButtonDelete_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 420);
        MinimumSize = new Size(560, 320);
        Name = "FlightListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Рейсы";
        Load += FlightListForm_Load;
        Controls.Add(dataGridViewFlights);
        Controls.Add(buttonAdd);
        Controls.Add(buttonEdit);
        Controls.Add(buttonDelete);
        ((System.ComponentModel.ISupportInitialize)dataGridViewFlights).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dataGridViewFlights;
    private Button buttonAdd;
    private Button buttonEdit;
    private Button buttonDelete;
}
