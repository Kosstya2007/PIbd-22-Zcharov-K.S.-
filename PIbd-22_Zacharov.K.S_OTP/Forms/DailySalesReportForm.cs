namespace Pibd_22_Zacharov.K.S_OTP;

public partial class DailySalesReportForm : Form
{
    private readonly DailySalesPdfReport _report;

    public DailySalesReportForm(DailySalesPdfReport report)
    {
        InitializeComponent();

        _report = report;
        dateTimePickerReportDate.Value = DateTime.Today;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        using var saveFileDialog = new SaveFileDialog
        {
            Filter = "Документ PDF (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            FileName = "Продажи по рейсам"
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(DateOnly.FromDateTime(dateTimePickerReportDate.Value), saveFileDialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
