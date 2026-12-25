using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmSales : Form
    {
        public frmSales()
        {
            InitializeComponent();

            Shown += frmSales_Shown;
            cmbVehicle.SelectedIndexChanged += cmbVehicle_SelectedIndexChanged;
            dgvSales.SelectionChanged += dgvSales_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmSales_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadData();
        }

        // Runs when the form opens and after every add/delete,
        // so the vehicle list always shows only the cars in stock.
        private void LoadData()
        {
            try
            {
                FillCombo(cmbCustomer, "CustomerID",
                    "SELECT CustomerID, FirstName + ' ' + LastName AS DisplayText " +
                    "FROM dbo.Customers WHERE IsActive = 1 ORDER BY DisplayText;");

                FillCombo(cmbVehicle, "VehicleID",
                    "SELECT v.VehicleID, v.ListPrice, b.BrandName + ' ' + v.Model + ' - ' + v.VIN AS DisplayText " +
                    "FROM dbo.Vehicles v JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                    "WHERE v.Status = 'InStock' ORDER BY DisplayText;");

                FillCombo(cmbEmployee, "EmployeeID",
                    "SELECT EmployeeID, FirstName + ' ' + LastName AS DisplayText " +
                    "FROM dbo.Employees WHERE Position = 'Sales' ORDER BY DisplayText;");

                dgvSales.DataSource = Db.Query(
                    "SELECT s.SaleID, s.CustomerID, s.EmployeeID, c.FirstName + ' ' + c.LastName AS Customer, " +
                    "b.BrandName + ' ' + v.Model AS Vehicle, v.VIN, " +
                    "e.FirstName + ' ' + e.LastName AS Employee, s.SaleDate, s.SalePrice, s.PaymentType " +
                    "FROM dbo.Sales s " +
                    "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                    "JOIN dbo.Vehicles v ON v.VehicleID = s.VehicleID " +
                    "JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                    "JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID " +
                    "ORDER BY s.SaleDate DESC;");
                dgvSales.Columns["SaleID"].Visible = false;
                dgvSales.Columns["CustomerID"].Visible = false;
                dgvSales.Columns["EmployeeID"].Visible = false;
                dgvSales.Columns["SalePrice"].DefaultCellStyle.Format = "N2";

                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // The user sees DisplayText, SelectedValue gives the ID
        private void FillCombo(ComboBox combo, string idColumn, string sql)
        {
            combo.DisplayMember = "DisplayText";
            combo.ValueMember = idColumn;
            combo.DataSource = Db.Query(sql);
        }

        private void ClearInputs()
        {
            dgvSales.ClearSelection();
            cmbCustomer.Enabled = true;
            cmbVehicle.Enabled = true;
            cmbCustomer.SelectedIndex = -1;
            cmbVehicle.SelectedIndex = -1;
            cmbEmployee.SelectedIndex = -1;
            cmbPaymentType.SelectedIndex = -1;
            dtpSaleDate.Value = DateTime.Today;
            numSalePrice.Value = 0;
        }

        // Selecting a row copies its values into the inputs.
        // Customer and vehicle are locked: another customer or vehicle means a new sale.
        private void dgvSales_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvSales.SelectedRows[0];
            cmbCustomer.SelectedValue = row.Cells["CustomerID"].Value;
            cmbVehicle.SelectedIndex = -1;   // a sold vehicle is not in the InStock list
            cmbCustomer.Enabled = false;
            cmbVehicle.Enabled = false;

            cmbEmployee.SelectedValue = row.Cells["EmployeeID"].Value;
            cmbPaymentType.Text = row.Cells["PaymentType"].Value.ToString();
            dtpSaleDate.Value = Convert.ToDateTime(row.Cells["SaleDate"].Value);
            numSalePrice.Value = Convert.ToDecimal(row.Cells["SalePrice"].Value);
        }

        // Suggest the list price of the selected vehicle; the user can change it
        private void cmbVehicle_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView vehicle = cmbVehicle.SelectedItem as DataRowView;
            if (vehicle != null) numSalePrice.Value = Convert.ToDecimal(vehicle["ListPrice"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count > 0)
            {
                MessageBox.Show("Press Clear first to add a new sale.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCustomer.SelectedIndex < 0 || cmbVehicle.SelectedIndex < 0 ||
                cmbEmployee.SelectedIndex < 0 || cmbPaymentType.SelectedIndex < 0 ||
                numSalePrice.Value <= 0)
            {
                MessageBox.Show("Select a customer, vehicle, employee and payment type, and enter a price.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // trg_Sales_Insert sets the vehicle to 'Sold'
                Db.Execute(
                    "INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SaleDate, SalePrice, PaymentType) " +
                    "VALUES (@customerId, @vehicleId, @employeeId, @saleDate, @salePrice, @paymentType);",
                    new SqlParameter("@customerId", cmbCustomer.SelectedValue),
                    new SqlParameter("@vehicleId", cmbVehicle.SelectedValue),
                    new SqlParameter("@employeeId", cmbEmployee.SelectedValue),
                    new SqlParameter("@saleDate", dtpSaleDate.Value.Date),
                    new SqlParameter("@salePrice", numSalePrice.Value),
                    new SqlParameter("@paymentType", cmbPaymentType.Text));

                LoadData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a sale from the list first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbEmployee.SelectedIndex < 0 || cmbPaymentType.SelectedIndex < 0 || numSalePrice.Value <= 0)
            {
                MessageBox.Show("Select an employee and payment type, and enter a price.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.Execute(
                    "UPDATE dbo.Sales SET EmployeeID = @employeeId, SaleDate = @saleDate, " +
                    "SalePrice = @salePrice, PaymentType = @paymentType WHERE SaleID = @id;",
                    new SqlParameter("@employeeId", cmbEmployee.SelectedValue),
                    new SqlParameter("@saleDate", dtpSaleDate.Value.Date),
                    new SqlParameter("@salePrice", numSalePrice.Value),
                    new SqlParameter("@paymentType", cmbPaymentType.Text),
                    new SqlParameter("@id", dgvSales.SelectedRows[0].Cells["SaleID"].Value));

                LoadData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a sale from the list first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete the selected sale?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                // trg_Sales_Delete archives the sale and sets the vehicle back to 'InStock',
                // or raises an error if the vehicle was serviced.
                Db.Execute(
                    "DELETE FROM dbo.Sales WHERE SaleID = @id;",
                    new SqlParameter("@id", dgvSales.SelectedRows[0].Cells["SaleID"].Value));

                LoadData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
