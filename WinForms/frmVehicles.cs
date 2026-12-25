using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmVehicles : Form
    {
        public frmVehicles()
        {
            InitializeComponent();

            Shown += frmVehicles_Shown;
            dgvVehicles.SelectionChanged += dgvVehicles_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmVehicles_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadBrands();
            LoadVehicles();
        }

        // The user sees BrandName, SelectedValue gives the BrandID
        private void LoadBrands()
        {
            try
            {
                cmbBrand.DisplayMember = "BrandName";
                cmbBrand.ValueMember = "BrandID";
                cmbBrand.DataSource = Db.Query("SELECT BrandID, BrandName FROM dbo.Brands ORDER BY BrandName;");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadVehicles()
        {
            try
            {
                dgvVehicles.DataSource = Db.Query(
                    "SELECT v.VehicleID, v.BrandID, b.BrandName, v.Model, v.ModelYear, v.VIN, v.Color, v.ListPrice, v.Status " +
                    "FROM dbo.Vehicles v JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                    "ORDER BY b.BrandName, v.Model;");
                dgvVehicles.Columns["VehicleID"].Visible = false;
                dgvVehicles.Columns["BrandID"].Visible = false;
                dgvVehicles.Columns["ListPrice"].DefaultCellStyle.Format = "N2";
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ClearInputs()
        {
            dgvVehicles.ClearSelection();
            cmbBrand.SelectedIndex = -1;
            txtModel.Clear();
            txtVIN.Clear();
            txtColor.Clear();
            numModelYear.Value = DateTime.Today.Year;
            numListPrice.Value = 0;
        }

        // Selecting a row copies its values into the inputs
        private void dgvVehicles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVehicles.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvVehicles.SelectedRows[0];
            cmbBrand.SelectedValue = row.Cells["BrandID"].Value;
            txtModel.Text = row.Cells["Model"].Value.ToString();
            txtVIN.Text = row.Cells["VIN"].Value.ToString();
            txtColor.Text = row.Cells["Color"].Value.ToString();
            numListPrice.Value = Convert.ToDecimal(row.Cells["ListPrice"].Value);

            // ModelYear can be NULL in the table
            if (row.Cells["ModelYear"].Value != DBNull.Value)
                numModelYear.Value = Convert.ToInt32(row.Cells["ModelYear"].Value);
            else
                numModelYear.Value = DateTime.Today.Year;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!InputsAreFilled()) return;

            try
            {
                // Status is not written: its default value is 'InStock'
                Db.Execute(
                    "INSERT INTO dbo.Vehicles (BrandID, Model, ModelYear, VIN, Color, ListPrice) " +
                    "VALUES (@brandId, @model, @modelYear, @vin, @color, @listPrice);",
                    new SqlParameter("@brandId", cmbBrand.SelectedValue),
                    new SqlParameter("@model", txtModel.Text.Trim()),
                    new SqlParameter("@modelYear", (int)numModelYear.Value),
                    new SqlParameter("@vin", txtVIN.Text.Trim()),
                    new SqlParameter("@color", TextOrNull(txtColor)),
                    new SqlParameter("@listPrice", numListPrice.Value));

                LoadVehicles();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected() || !InputsAreFilled()) return;

            try
            {
                // If the price changes, trg_Vehicles_PriceUpdate writes a row to PriceChangeLog
                Db.Execute(
                    "UPDATE dbo.Vehicles SET BrandID = @brandId, Model = @model, ModelYear = @modelYear, " +
                    "VIN = @vin, Color = @color, ListPrice = @listPrice WHERE VehicleID = @id;",
                    new SqlParameter("@brandId", cmbBrand.SelectedValue),
                    new SqlParameter("@model", txtModel.Text.Trim()),
                    new SqlParameter("@modelYear", (int)numModelYear.Value),
                    new SqlParameter("@vin", txtVIN.Text.Trim()),
                    new SqlParameter("@color", TextOrNull(txtColor)),
                    new SqlParameter("@listPrice", numListPrice.Value),
                    new SqlParameter("@id", SelectedVehicleId()));

                LoadVehicles();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected()) return;

            DialogResult answer = MessageBox.Show("Delete the selected vehicle?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                // trg_Vehicles_Delete archives the vehicle, or raises an error
                // if the vehicle was sold or has a service record.
                Db.Execute("EXEC dbo.sp_DeleteVehicle @VehicleID = @id;",
                    new SqlParameter("@id", SelectedVehicleId()));

                LoadVehicles();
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

        private int SelectedVehicleId()
        {
            return Convert.ToInt32(dgvVehicles.SelectedRows[0].Cells["VehicleID"].Value);
        }

        private bool RowIsSelected()
        {
            if (dgvVehicles.SelectedRows.Count > 0) return true;

            MessageBox.Show("Select a vehicle from the list first.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool InputsAreFilled()
        {
            if (cmbBrand.SelectedIndex >= 0 && txtModel.Text.Trim() != "" &&
                txtVIN.Text.Trim() != "" && numListPrice.Value > 0) return true;

            MessageBox.Show("Brand, model, VIN and list price are required.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // An empty box is saved as NULL
        private object TextOrNull(TextBox box)
        {
            string text = box.Text.Trim();
            if (text == "") return DBNull.Value;
            return text;
        }

        private void ShowError(Exception ex)
        {
            string message = ex.Message;

            // 2627 = UNIQUE constraint error: the VIN is already in the table
            SqlException sqlError = ex as SqlException;
            if (sqlError != null && sqlError.Number == 2627)
                message = "A vehicle with this VIN already exists.";

            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
