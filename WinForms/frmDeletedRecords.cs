using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmDeletedRecords : Form
    {
        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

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
                    dgvVehicles.DataSource = LoadTable("SELECT * FROM dbo.DeletedVehicleRecords");

                if (dgvCustomers != null)
                    dgvCustomers.DataSource = LoadTable("SELECT * FROM dbo.DeletedCustomerRecords");

                if (dgvSales != null)
                    dgvSales.DataSource = LoadTable("SELECT * FROM dbo.DeletedSalesRecords");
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

        private DataTable LoadTable(string query)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}