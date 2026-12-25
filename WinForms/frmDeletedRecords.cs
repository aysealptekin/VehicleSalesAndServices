using System;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmDeletedRecords : Form
    {
        public frmDeletedRecords()
        {
            InitializeComponent();
        }

        private void frmDeletedRecords_Load(object sender, EventArgs e)
        {
            ConfigureGrids();
            LoadAllDeletedRecords();
        }

        private void ConfigureGrids()
        {
            foreach (var dgv in new[] { dgvVehicles, dgvCustomers, dgvSales })
            {
                if (dgv == null) continue;
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LoadAllDeletedRecords()
        {
            try
            {
                if (dgvVehicles != null)
                    dgvVehicles.DataSource = Db.Query("SELECT * FROM dbo.DeletedVehicleRecords ORDER BY DeletedAt DESC;");

                if (dgvCustomers != null)
                    dgvCustomers.DataSource = Db.Query("SELECT * FROM dbo.DeletedCustomerRecords ORDER BY DeletedAt DESC;");

                if (dgvSales != null)
                    dgvSales.DataSource = Db.Query("SELECT * FROM dbo.DeletedSalesRecords ORDER BY DeletedAt DESC;");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load deleted records:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
