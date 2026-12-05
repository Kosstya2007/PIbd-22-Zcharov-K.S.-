namespace Pibd_22_Zacharov.K.S_OTP;

public static class DataGridViewHelper
{
    public static void AddTextColumns(DataGridView grid, params string[] headers)
    {
        foreach (var header in headers)
        {
            var columnIndex = grid.Columns.Add(header, header);
            grid.Columns[columnIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }
}
