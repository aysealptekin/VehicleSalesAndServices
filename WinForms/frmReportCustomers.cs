using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Report 2: search customers by first/last name and list the vehicles they bought
    public partial class frmReportCustomers : Form
    {
        public frmReportCustomers()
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
                dgvReport.DataSource = Db.QueryStoredProcedure("dbo.sp_SearchCustomer",
                    new SqlParameter("@FirstName", txtFirstName.Text),
                    new SqlParameter("@LastName", txtLastName.Text));
                dgvReport.Columns["SalePrice"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExcelExport.SaveWithDialog(dgvReport.DataSource as DataTable, "CustomerSearch.xlsx");
        }
    }
}
