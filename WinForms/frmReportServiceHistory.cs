using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Report 4: search by VIN/model and list the services of the matching vehicles
    public partial class frmReportServiceHistory : Form
    {
        public frmReportServiceHistory()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            btnExport.Click += btnExport_Click;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // An empty box means "no filter" in the procedure
                dgvReport.DataSource = Db.QueryStoredProcedure("dbo.sp_VehicleServiceHistory",
                    new SqlParameter("@VIN", txtVIN.Text),
                    new SqlParameter("@Model", txtModel.Text));
                dgvReport.Columns["LaborCost"].DefaultCellStyle.Format = "N2";
                dgvReport.Columns["PartsCost"].DefaultCellStyle.Format = "N2";
                dgvReport.Columns["TotalCost"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExcelExport.SaveWithDialog(dgvReport.DataSource as DataTable, "ServiceHistory.xlsx");
        }
    }
}
