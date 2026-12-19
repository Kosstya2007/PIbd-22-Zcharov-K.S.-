namespace Pibd_22_Zacharov.K.S_OTP;

partial class MainForm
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
        menuStripMain = new MenuStrip();
        menuItemReferenceBooks = new ToolStripMenuItem();
        menuItemFlights = new ToolStripMenuItem();
        menuItemAircrafts = new ToolStripMenuItem();
        menuItemOperations = new ToolStripMenuItem();
        menuItemFlightOperations = new ToolStripMenuItem();
        menuItemDailySales = new ToolStripMenuItem();
        menuItemReports = new ToolStripMenuItem();
        menuItemReferenceBooksReport = new ToolStripMenuItem();
        menuItemFlightOperationsReport = new ToolStripMenuItem();
        menuItemDailySalesReport = new ToolStripMenuItem();
        menuStripMain.SuspendLayout();
        SuspendLayout();
        menuStripMain.Items.AddRange(new ToolStripItem[] { menuItemReferenceBooks, menuItemOperations, menuItemReports });
        menuStripMain.Location = new Point(0, 0);
        menuStripMain.Name = "menuStripMain";
        menuStripMain.Size = new Size(800, 24);
        menuStripMain.TabIndex = 0;
        menuItemReferenceBooks.DropDownItems.AddRange(new ToolStripItem[] { menuItemFlights, menuItemAircrafts });
        menuItemReferenceBooks.Name = "menuItemReferenceBooks";
        menuItemReferenceBooks.Text = "Справочники";
        menuItemFlights.Name = "menuItemFlights";
        menuItemFlights.Text = "Рейсы";
        menuItemFlights.Click += MenuItemFlights_Click;
        menuItemAircrafts.Name = "menuItemAircrafts";
        menuItemAircrafts.Text = "Самолеты";
        menuItemAircrafts.Click += MenuItemAircrafts_Click;
        menuItemOperations.DropDownItems.AddRange(new ToolStripItem[] { menuItemFlightOperations, menuItemDailySales });
        menuItemOperations.Name = "menuItemOperations";
        menuItemOperations.Text = "Операции";
        menuItemFlightOperations.Name = "menuItemFlightOperations";
        menuItemFlightOperations.Text = "Выполнение рейсов";
        menuItemFlightOperations.Click += MenuItemFlightOperations_Click;
        menuItemDailySales.Name = "menuItemDailySales";
        menuItemDailySales.Text = "Ежедневные продажи";
        menuItemDailySales.Click += MenuItemDailySales_Click;
        menuItemReports.DropDownItems.AddRange(new ToolStripItem[] { menuItemReferenceBooksReport, menuItemFlightOperationsReport, menuItemDailySalesReport });
        menuItemReports.Name = "menuItemReports";
        menuItemReports.Text = "Отчеты";
        menuItemReferenceBooksReport.Name = "menuItemReferenceBooksReport";
        menuItemReferenceBooksReport.Text = "Справочники (Word)";
        menuItemReferenceBooksReport.Click += MenuItemReferenceBooksReport_Click;
        menuItemFlightOperationsReport.Name = "menuItemFlightOperationsReport";
        menuItemFlightOperationsReport.Text = "Выполнение рейсов и продажи (Excel)";
        menuItemFlightOperationsReport.Click += MenuItemFlightOperationsReport_Click;
        menuItemDailySalesReport.Name = "menuItemDailySalesReport";
        menuItemDailySalesReport.Text = "Продажи по рейсам (PDF)";
        menuItemDailySalesReport.Click += MenuItemDailySalesReport_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(menuStripMain);
        MainMenuStrip = menuStripMain;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Учет работы авиакомпании";
        menuStripMain.ResumeLayout(false);
        menuStripMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStripMain;
    private ToolStripMenuItem menuItemReferenceBooks;
    private ToolStripMenuItem menuItemFlights;
    private ToolStripMenuItem menuItemAircrafts;
    private ToolStripMenuItem menuItemOperations;
    private ToolStripMenuItem menuItemFlightOperations;
    private ToolStripMenuItem menuItemDailySales;
    private ToolStripMenuItem menuItemReports;
    private ToolStripMenuItem menuItemReferenceBooksReport;
    private ToolStripMenuItem menuItemFlightOperationsReport;
    private ToolStripMenuItem menuItemDailySalesReport;
}
