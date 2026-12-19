namespace Pibd_22_Zacharov.K.S_OTP;

partial class FlightOperationListForm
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
        dataGridViewFlightOperations = new DataGridView();
        buttonAdd = new Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFlightOperations).BeginInit();
        SuspendLayout();
        dataGridViewFlightOperations.Name = "dataGridViewFlightOperations";
        dataGridViewFlightOperations.AllowUserToAddRows = false;
        dataGridViewFlightOperations.AllowUserToDeleteRows = false;
        dataGridViewFlightOperations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dataGridViewFlightOperations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewFlightOperations.BackgroundColor = SystemColors.Window;
        dataGridViewFlightOperations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewFlightOperations.Location = new Point(12, 12);
        dataGridViewFlightOperations.MultiSelect = false;
        dataGridViewFlightOperations.ReadOnly = true;
        dataGridViewFlightOperations.RowHeadersVisible = false;
        dataGridViewFlightOperations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewFlightOperations.Size = new Size(736, 350);
        dataGridViewFlightOperations.TabIndex = 0;
        buttonAdd.Name = "buttonAdd";
        buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonAdd.Location = new Point(12, 372);
        buttonAdd.Size = new Size(110, 32);
        buttonAdd.TabIndex = 1;
        buttonAdd.Text = "Добавить";
        buttonAdd.UseVisualStyleBackColor = true;
        buttonAdd.Click += ButtonAdd_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 420);
        MinimumSize = new Size(560, 320);
        Name = "FlightOperationListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Выполнение рейсов";
        Load += FlightOperationListForm_Load;
        Controls.Add(dataGridViewFlightOperations);
        Controls.Add(buttonAdd);
        ((System.ComponentModel.ISupportInitialize)dataGridViewFlightOperations).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dataGridViewFlightOperations;
    private Button buttonAdd;
}
