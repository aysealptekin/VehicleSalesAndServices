using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Report 3: number and total of sales per employee per month for one year
    public partial class frmReportMonthlySales : Form
    {
        public frmReportMonthlySales()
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
                dgvReport.DataSource = Db.QueryStoredProcedure("dbo.sp_MonthlySales",
                    new SqlParameter("@Year", (int)numYear.Value));
                dgvReport.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExcelExport.SaveWithDialog(dgvReport.DataSource as DataTable, "MonthlySales.xlsx");
        }
    }
}
