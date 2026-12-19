namespace Pibd_22_Zacharov.K.S_OTP;

public partial class MainForm : Form
{
    private readonly Func<FlightListForm> _flightListFormFactory;
    private readonly Func<AircraftListForm> _aircraftListFormFactory;
    private readonly Func<FlightOperationListForm> _flightOperationListFormFactory;
    private readonly Func<DailySalesListForm> _dailySalesListFormFactory;
    private readonly Func<ReferenceBooksReportForm> _referenceBooksReportFormFactory;
    private readonly Func<FlightOperationsReportForm> _flightOperationsReportFormFactory;
    private readonly Func<DailySalesReportForm> _dailySalesReportFormFactory;

    public MainForm(
        Func<FlightListForm> flightListFormFactory,
        Func<AircraftListForm> aircraftListFormFactory,
        Func<FlightOperationListForm> flightOperationListFormFactory,
        Func<DailySalesListForm> dailySalesListFormFactory,
        Func<ReferenceBooksReportForm> referenceBooksReportFormFactory,
        Func<FlightOperationsReportForm> flightOperationsReportFormFactory,
        Func<DailySalesReportForm> dailySalesReportFormFactory)
    {
        InitializeComponent();

        _flightListFormFactory = flightListFormFactory;
        _aircraftListFormFactory = aircraftListFormFactory;
        _flightOperationListFormFactory = flightOperationListFormFactory;
        _dailySalesListFormFactory = dailySalesListFormFactory;
        _referenceBooksReportFormFactory = referenceBooksReportFormFactory;
        _flightOperationsReportFormFactory = flightOperationsReportFormFactory;
        _dailySalesReportFormFactory = dailySalesReportFormFactory;
    }

    private void MenuItemFlights_Click(object sender, EventArgs e)
    {
        using var flightListForm = _flightListFormFactory();
        flightListForm.ShowDialog(this);
    }

    private void MenuItemAircrafts_Click(object sender, EventArgs e)
    {
        using var aircraftListForm = _aircraftListFormFactory();
        aircraftListForm.ShowDialog(this);
    }

    private void MenuItemFlightOperations_Click(object sender, EventArgs e)
    {
        using var flightOperationListForm = _flightOperationListFormFactory();
        flightOperationListForm.ShowDialog(this);
    }

    private void MenuItemDailySales_Click(object sender, EventArgs e)
    {
        using var dailySalesListForm = _dailySalesListFormFactory();
        dailySalesListForm.ShowDialog(this);
    }

    private void MenuItemReferenceBooksReport_Click(object sender, EventArgs e)
    {
        using var referenceBooksReportForm = _referenceBooksReportFormFactory();
        referenceBooksReportForm.ShowDialog(this);
    }

    private void MenuItemFlightOperationsReport_Click(object sender, EventArgs e)
    {
        using var flightOperationsReportForm = _flightOperationsReportFormFactory();
        flightOperationsReportForm.ShowDialog(this);
    }

    private void MenuItemDailySalesReport_Click(object sender, EventArgs e)
    {
        using var dailySalesReportForm = _dailySalesReportFormFactory();
        dailySalesReportForm.ShowDialog(this);
    }
}
