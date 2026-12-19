namespace Pibd_22_Zacharov.K.S_OTP;

public partial class DailySalesListForm : Form
{
    private readonly IDailySalesRepository _dailySalesRepository;
    private readonly IFlightOperationRepository _flightOperationRepository;
    private readonly IFlightRepository _flightRepository;
    private readonly Func<DailySalesAddForm> _dailySalesAddFormFactory;

    public DailySalesListForm(
        IDailySalesRepository dailySalesRepository,
        IFlightOperationRepository flightOperationRepository,
        IFlightRepository flightRepository,
        Func<DailySalesAddForm> dailySalesAddFormFactory)
    {
        InitializeComponent();

        _dailySalesRepository = dailySalesRepository;
        _flightOperationRepository = flightOperationRepository;
        _flightRepository = flightRepository;
        _dailySalesAddFormFactory = dailySalesAddFormFactory;
    }

    private void DailySalesListForm_Load(object sender, EventArgs e)
    {
        DataGridViewHelper.AddTextColumns(
            dataGridViewDailySales,
            "Дата продаж",
            "Рейс",
            "Дата рейса",
            "Продано билетов",
            "Выручка, руб.");

        LoadDailySales();
    }

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        using var dailySalesAddForm = _dailySalesAddFormFactory();

        if (dailySalesAddForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadDailySales();
        }
    }

    private void LoadDailySales()
    {
        dataGridViewDailySales.Rows.Clear();

        foreach (var sales in _dailySalesRepository.GetAll().OrderBy(item => item.Date))
        {
            var operation = _flightOperationRepository.GetById(sales.FlightOperationId);
            var flight = operation is null ? null : _flightRepository.GetById(operation.FlightId);

            dataGridViewDailySales.Rows.Add(
                sales.Date.ToString("dd.MM.yyyy"),
                flight?.Number,
                operation?.Date.ToString("dd.MM.yyyy"),
                sales.TicketsSold,
                sales.Revenue.ToString("N2"));
        }
    }
}
