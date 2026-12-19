namespace Pibd_22_Zacharov.K.S_OTP;

partial class DailySalesListForm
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
        dataGridViewDailySales = new DataGridView();
        buttonAdd = new Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewDailySales).BeginInit();
        SuspendLayout();
        dataGridViewDailySales.Name = "dataGridViewDailySales";
        dataGridViewDailySales.AllowUserToAddRows = false;
        dataGridViewDailySales.AllowUserToDeleteRows = false;
        dataGridViewDailySales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dataGridViewDailySales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewDailySales.BackgroundColor = SystemColors.Window;
        dataGridViewDailySales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewDailySales.Location = new Point(12, 12);
        dataGridViewDailySales.MultiSelect = false;
        dataGridViewDailySales.ReadOnly = true;
        dataGridViewDailySales.RowHeadersVisible = false;
        dataGridViewDailySales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewDailySales.Size = new Size(736, 350);
        dataGridViewDailySales.TabIndex = 0;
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
        Name = "DailySalesListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ежедневные продажи";
        Load += DailySalesListForm_Load;
        Controls.Add(dataGridViewDailySales);
        Controls.Add(buttonAdd);
        ((System.ComponentModel.ISupportInitialize)dataGridViewDailySales).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dataGridViewDailySales;
    private Button buttonAdd;
}
