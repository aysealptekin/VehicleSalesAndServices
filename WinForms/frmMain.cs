using System;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            mnuSystem.Visible = CurrentUser.IsAdmin;

            bool hasRead = CurrentUser.IsAdmin || CurrentUser.CanRead;
            mnuBrands.Enabled = hasRead;
            mnuVehicles.Enabled = hasRead;
            mnuEmployees.Enabled = hasRead;
            mnuParts.Enabled = hasRead;
            mnuImportExport.Enabled = hasRead;
            mnuCustomers.Enabled = hasRead;
            mnuSales.Enabled = hasRead;
            mnuServices.Enabled = hasRead;
            mnuReports.Enabled = hasRead;

            Text = $"Vehicle Sales & Service Tracking - {CurrentUser.Username} ({CurrentUser.Role})";



        }
        private void mnuVehicles_Click(object sender, EventArgs e)
        {
            using (var f = new frmVehicles())
            {
                f.ShowDialog(this);
            }
        }

        private void mnuUsers_Click(object sender, EventArgs e)
        {
            using (var f = new frmUsers())
            {
                f.ShowDialog(this);
            }
        }

        private void mnuBackup_Click(object sender, EventArgs e)
        {
            using (var f = new frmBackup())
            {
                f.ShowDialog(this);
            }
        }
        private void ShowNotAddedYet(string moduleName)
        {
            MessageBox.Show($"{moduleName} is not added yet.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuBrands_Click(object sender, EventArgs e)
        {
            using (var f = new frmBrands())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuEmployees_Click(object sender, EventArgs e)
        {
            using (var f = new frmEmployees())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuCustomers_Click(object sender, EventArgs e)
        {
            using (var f = new frmCustomers())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuSales_Click(object sender, EventArgs e)
        {
            using (var f = new frmSales())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuParts_Click(object sender, EventArgs e)
        {
            using (var f = new frmParts())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuServices_Click(object sender, EventArgs e) => ShowNotAddedYet("Service");

        private void mnuReport1_Click(object sender, EventArgs e)
        {
            using (var f = new frmReportVehicles())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuReport2_Click(object sender, EventArgs e)
        {
            using (var f = new frmReportCustomers())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuReport3_Click(object sender, EventArgs e)
        {
            using (var f = new frmReportMonthlySales())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuReport4_Click(object sender, EventArgs e)
        {
            using (var f = new frmReportServiceHistory())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuReport5_Click(object sender, EventArgs e)
        {
            using (var f = new frmReportMonthlyService())
            {
                f.ShowDialog(this);
            }
        }

        private void mnuImportExport_Click(object sender, EventArgs e)
        {
            using (var f = new frmImportExport())
            {
                f.ShowDialog(this);
            }
        }
        private void mnuDeletedRecords_Click(object sender, EventArgs e)
        {
            using (var f = new frmDeletedRecords())
            {
                f.ShowDialog(this);
            }
        }
    }
}

