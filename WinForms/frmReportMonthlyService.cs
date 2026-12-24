using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Report 5: number of services and labor/parts revenue per month for one year
    public partial class frmReportMonthlyService : Form
    {
        public frmReportMonthlyService()
        {
            InitializeComponent();

            numYear.Value = DateTime.Today.Year;
            btnShow.Click += btnShow_Click;
            btnExport.Click += btnExport_Click;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                dgvReport.DataSource = Db.QueryStoredProcedure("dbo.sp_MonthlyServiceRevenue",
                    new SqlParameter("@Year", (int)numYear.Value));
                dgvReport.Columns["LaborRevenue"].DefaultCellStyle.Format = "N2";
                dgvReport.Columns["PartsRevenue"].DefaultCellStyle.Format = "N2";
                dgvReport.Columns["TotalRevenue"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExcelExport.SaveWithDialog(dgvReport.DataSource as DataTable, "MonthlyServiceRevenue.xlsx");
        }
    }
}
