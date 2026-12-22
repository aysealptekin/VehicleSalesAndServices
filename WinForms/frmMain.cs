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
            mnuVehicles.Enabled = hasRead;
            mnuCustomers.Enabled = hasRead;
            mnuSales.Enabled = hasRead;
            mnuServices.Enabled = hasRead;
            mnuReports.Enabled = hasRead;

            Text = $"Vehicle Sales & Service Tracking - {CurrentUser.Username} ({CurrentUser.Role})";



        }
        private void mnuVehicles_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vehicles screen is owned by Member 1 and not added yet.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
