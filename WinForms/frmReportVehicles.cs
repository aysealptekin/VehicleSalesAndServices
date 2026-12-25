using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Report 1: search the vehicles in stock by brand and/or model
    public partial class frmReportVehicles : Form
    {
        public frmReportVehicles()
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
                dgvReport.DataSource = Db.QueryStoredProcedure("dbo.sp_SearchVehicle",
                    new SqlParameter("@Brand", txtBrand.Text.Trim()),
                    new SqlParameter("@Model", txtModel.Text.Trim()));
                dgvReport.Columns["ListPrice"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExcelExport.SaveWithDialog(dgvReport.DataSource as DataTable, "VehicleSearch.xlsx");
        }
    }
}
