using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    // Top list: service records. Bottom list: parts used in the selected service.
    public partial class frmService : Form
    {
        public frmService()
        {
            InitializeComponent();

            Shown += frmService_Shown;
            dgvServices.SelectionChanged += dgvServices_SelectionChanged;
            cmbVehicle.SelectedIndexChanged += cmbVehicle_SelectedIndexChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnAddPart.Click += btnAddPart_Click;
            btnRemovePart.Click += btnRemovePart_Click;
        }

        private void frmService_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;
            btnAddPart.Enabled = btnAdd.Enabled;
            btnRemovePart.Enabled = btnDelete.Enabled;

            try
            {
                LoadCombos();
                LoadServices();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Loading ----------

        private void LoadCombos()
        {
            // Only sold vehicles are listed: the customer is the owner of the vehicle
            FillCombo(cmbVehicle, "VehicleID",
                "SELECT v.VehicleID, s.CustomerID, c.FirstName + ' ' + c.LastName AS CustomerName, " +
                "b.BrandName + ' ' + v.Model + ' - ' + v.VIN AS DisplayText " +
                "FROM dbo.Sales s " +
                "JOIN dbo.Vehicles v ON v.VehicleID = s.VehicleID " +
                "JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "ORDER BY DisplayText;");

            FillCombo(cmbTechnician, "EmployeeID",
                "SELECT EmployeeID, FirstName + ' ' + LastName AS DisplayText " +
                "FROM dbo.Employees WHERE Position = 'Technician' ORDER BY DisplayText;");

            LoadPartCombo();
        }

        private void LoadPartCombo()
        {
            FillCombo(cmbPart, "PartID",
                "SELECT PartID, PartName + ' (stock: ' + CAST(StockQty AS NVARCHAR(10)) + ')' AS DisplayText " +
                "FROM dbo.Parts ORDER BY PartName;");
        }

        // The user sees DisplayText, SelectedValue gives the ID
        private void FillCombo(ComboBox combo, string idColumn, string sql)
        {
            combo.DisplayMember = "DisplayText";
            combo.ValueMember = idColumn;
            combo.DataSource = Db.Query(sql);
            combo.SelectedIndex = -1;
        }

        private void LoadServices()
        {
            dgvServices.DataSource = Db.Query(
                "SELECT r.ServiceID, r.VehicleID, r.EmployeeID, b.BrandName + ' ' + v.Model AS Vehicle, v.VIN, " +
                "c.FirstName + ' ' + c.LastName AS Customer, e.FirstName + ' ' + e.LastName AS Technician, " +
                "r.ServiceDate, r.ServiceType, r.Description, r.LaborCost, r.Status " +
                "FROM dbo.ServiceRecords r " +
                "JOIN dbo.Vehicles v ON v.VehicleID = r.VehicleID " +
                "JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                "JOIN dbo.Customers c ON c.CustomerID = r.CustomerID " +
                "JOIN dbo.Employees e ON e.EmployeeID = r.EmployeeID " +
                "ORDER BY r.ServiceDate DESC;");
            dgvServices.Columns["ServiceID"].Visible = false;
            dgvServices.Columns["VehicleID"].Visible = false;
            dgvServices.Columns["EmployeeID"].Visible = false;
            dgvServices.Columns["LaborCost"].DefaultCellStyle.Format = "N2";
            ClearInputs();
        }

        private void LoadServiceParts(int serviceId)
        {
            dgvParts.DataSource = Db.Query(
                "SELECT sp.PartID, p.PartName, sp.Quantity, sp.UnitPrice, sp.Quantity * sp.UnitPrice AS Total " +
                "FROM dbo.ServiceParts sp JOIN dbo.Parts p ON p.PartID = sp.PartID " +
                "WHERE sp.ServiceID = @id ORDER BY p.PartName;",
                new SqlParameter("@id", serviceId));
            dgvParts.Columns["PartID"].Visible = false;
            dgvParts.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            dgvParts.Columns["Total"].DefaultCellStyle.Format = "N2";
        }

        private void ClearInputs()
        {
            dgvServices.ClearSelection();
            dgvParts.DataSource = null;
            cmbVehicle.SelectedIndex = -1;
            cmbTechnician.SelectedIndex = -1;
            cmbServiceType.SelectedIndex = -1;
            cmbStatus.Text = "Open";
            dtpServiceDate.Value = DateTime.Today;
            numLaborCost.Value = 0;
            txtDescription.Clear();
            cmbPart.SelectedIndex = -1;
            numQuantity.Value = 1;
        }

        // Selecting a service copies its values into the inputs and lists its parts
        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvServices.SelectedRows[0];
            cmbVehicle.SelectedValue = row.Cells["VehicleID"].Value;
            cmbTechnician.SelectedValue = row.Cells["EmployeeID"].Value;
            cmbServiceType.Text = row.Cells["ServiceType"].Value.ToString();
            cmbStatus.Text = row.Cells["Status"].Value.ToString();
            dtpServiceDate.Value = Convert.ToDateTime(row.Cells["ServiceDate"].Value);
            numLaborCost.Value = Convert.ToDecimal(row.Cells["LaborCost"].Value);
            txtDescription.Text = row.Cells["Description"].Value.ToString();

            try
            {
                LoadServiceParts(SelectedServiceId());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // The customer is not chosen by hand, it comes with the vehicle
        private void cmbVehicle_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView vehicle = cmbVehicle.SelectedItem as DataRowView;
            txtCustomer.Text = vehicle == null ? "" : vehicle["CustomerName"].ToString();
        }

        // ---------- Service records ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!InputsAreFilled()) return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.ServiceRecords " +
                    "(VehicleID, CustomerID, EmployeeID, ServiceDate, ServiceType, Description, LaborCost, Status) " +
                    "VALUES (@vehicleId, @customerId, @employeeId, @serviceDate, @serviceType, @description, @laborCost, @status);",
                    ServiceParameters());

                LoadServices();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ServiceIsSelected() || !InputsAreFilled()) return;

            try
            {
                // ServiceID is a number from the list, not a text typed by the user
                Db.Execute(
                    "UPDATE dbo.ServiceRecords SET VehicleID = @vehicleId, CustomerID = @customerId, " +
                    "EmployeeID = @employeeId, ServiceDate = @serviceDate, ServiceType = @serviceType, " +
                    "Description = @description, LaborCost = @laborCost, Status = @status " +
                    "WHERE ServiceID = " + SelectedServiceId() + ";",
                    ServiceParameters());

                LoadServices();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ServiceIsSelected()) return;

            DialogResult answer = MessageBox.Show("Delete the selected service and its parts?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                // Parts are deleted first because of the foreign key.
                // trg_ServiceParts_Delete gives their stock back.
                // Transaction: both deletes happen, or none of them.
                Db.Execute(
                    "SET XACT_ABORT ON; BEGIN TRANSACTION; " +
                    "DELETE FROM dbo.ServiceParts WHERE ServiceID = @id; " +
                    "DELETE FROM dbo.ServiceRecords WHERE ServiceID = @id; " +
                    "COMMIT TRANSACTION;",
                    new SqlParameter("@id", SelectedServiceId()));

                LoadPartCombo();
                LoadServices();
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

        // Add and Update use the same values
        private SqlParameter[] ServiceParameters()
        {
            DataRowView vehicle = (DataRowView)cmbVehicle.SelectedItem;
            string description = txtDescription.Text.Trim();

            return new SqlParameter[]
            {
                new SqlParameter("@vehicleId", vehicle["VehicleID"]),
                new SqlParameter("@customerId", vehicle["CustomerID"]),
                new SqlParameter("@employeeId", cmbTechnician.SelectedValue),
                new SqlParameter("@serviceDate", dtpServiceDate.Value.Date),
                new SqlParameter("@serviceType", cmbServiceType.Text),
                new SqlParameter("@description", description == "" ? (object)DBNull.Value : description),
                new SqlParameter("@laborCost", numLaborCost.Value),
                new SqlParameter("@status", cmbStatus.Text)
            };
        }

        // ---------- Parts of the selected service ----------

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (!ServiceIsSelected()) return;
            if (cmbPart.SelectedIndex < 0)
            {
                ShowWarning("Select a part first.");
                return;
            }

            try
            {
                // The current price of the part is copied to ServiceParts.
                // trg_ServiceParts_Insert decreases the stock, or raises an error if it is not enough.
                Db.Execute(
                    "INSERT INTO dbo.ServiceParts (ServiceID, PartID, Quantity, UnitPrice) " +
                    "SELECT @serviceId, PartID, @quantity, UnitPrice FROM dbo.Parts WHERE PartID = @partId;",
                    new SqlParameter("@serviceId", SelectedServiceId()),
                    new SqlParameter("@partId", cmbPart.SelectedValue),
                    new SqlParameter("@quantity", (int)numQuantity.Value));

                LoadServiceParts(SelectedServiceId());
                LoadPartCombo();
                numQuantity.Value = 1;
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                // 2627 = primary key error: (ServiceID, PartID) is already in the table
                ShowWarning("This part is already in the service. Remove it first to change the quantity.");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnRemovePart_Click(object sender, EventArgs e)
        {
            if (!ServiceIsSelected()) return;
            if (dgvParts.SelectedRows.Count == 0)
            {
                ShowWarning("Select a part from the bottom list first.");
                return;
            }

            try
            {
                // trg_ServiceParts_Delete gives the stock back
                Db.Execute(
                    "DELETE FROM dbo.ServiceParts WHERE ServiceID = @serviceId AND PartID = @partId;",
                    new SqlParameter("@serviceId", SelectedServiceId()),
                    new SqlParameter("@partId", dgvParts.SelectedRows[0].Cells["PartID"].Value));

                LoadServiceParts(SelectedServiceId());
                LoadPartCombo();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Helpers ----------

        private int SelectedServiceId()
        {
            return Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceID"].Value);
        }

        private bool ServiceIsSelected()
        {
            if (dgvServices.SelectedRows.Count > 0) return true;

            ShowWarning("Select a service from the top list first.");
            return false;
        }

        private bool InputsAreFilled()
        {
            if (cmbVehicle.SelectedIndex >= 0 && cmbTechnician.SelectedIndex >= 0 &&
                cmbServiceType.SelectedIndex >= 0) return true;

            ShowWarning("Vehicle, technician and service type are required.");
            return false;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
