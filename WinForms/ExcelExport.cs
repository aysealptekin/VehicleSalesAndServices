using System;
using System.Data;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace AracSatisServis
{
    public static class ExcelExport
    {
        public static void Save(DataTable table, string filePath, string sheetName = "Report")
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(table, string.IsNullOrWhiteSpace(sheetName) ? "Report" : sheetName);
                ws.Columns().AdjustToContents();
                wb.SaveAs(filePath);
            }
        }

        public static bool SaveWithDialog(DataTable table, string defaultFileName = "Report.xlsx", string sheetName = "Report")
        {
            if (table == null || table.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files (*.xlsx)|*.xlsx";
                sfd.DefaultExt = "xlsx";
                sfd.FileName = defaultFileName;

                if (sfd.ShowDialog() != DialogResult.OK)
                    return false;

                try
                {
                    Save(table, sfd.FileName, sheetName);
                    MessageBox.Show("Excel file saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while saving the Excel file:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}