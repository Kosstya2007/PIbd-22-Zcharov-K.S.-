namespace Pibd_22_Zacharov.K.S_OTP;

public partial class ReferenceBooksReportForm : Form
{
    private readonly ReferenceBooksWordReport _report;

    public ReferenceBooksReportForm(ReferenceBooksWordReport report)
    {
        InitializeComponent();

        _report = report;
    }

    private ReferenceBookSelection GetSelection()
    {
        var selection = ReferenceBookSelection.None;

        if (checkBoxFlights.Checked)
        {
            selection |= ReferenceBookSelection.Flights;
        }

        if (checkBoxAircrafts.Checked)
        {
            selection |= ReferenceBookSelection.Aircrafts;
        }

        if (checkBoxWeekDays.Checked)
        {
            selection |= ReferenceBookSelection.WeekDays;
        }

        return selection;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        var selection = GetSelection();

        if (selection == ReferenceBookSelection.None)
        {
            MessageBox.Show("Выберите хотя бы один справочник.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var saveFileDialog = new SaveFileDialog
        {
            Filter = "Документ Word (*.docx)|*.docx",
            DefaultExt = "docx",
            FileName = "Справочники"
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(selection, saveFileDialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
