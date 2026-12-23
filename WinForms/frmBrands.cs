using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmBrands : Form
    {
        public frmBrands()
        {
            InitializeComponent();

            // Events are connected here, so no double-click in the designer is needed.
            Load += frmBrands_Load;
            dgvBrands.SelectionChanged += dgvBrands_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmBrands_Load(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadBrands();
        }

        private void LoadBrands()
        {
            try
            {
                DataTable table = Db.Query(
                    "SELECT BrandID, BrandName, Country FROM dbo.Brands ORDER BY BrandName;");

                dgvBrands.DataSource = table;
                dgvBrands.Columns["BrandID"].Visible = false;
                dgvBrands.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Brands could not be loaded:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedBrandId()
        {
            if (dgvBrands.SelectedRows.Count == 0) return null;
            return Convert.ToInt32(dgvBrands.SelectedRows[0].Cells["BrandID"].Value);
        }

        private object CountryValue()
        {
            string country = txtCountry.Text.Trim();
            return country.Length == 0 ? (object)DBNull.Value : country;
        }

        private void ClearInputs()
        {
            txtBrandName.Clear();
            txtCountry.Clear();
            dgvBrands.ClearSelection();
            txtBrandName.Focus();
        }

        // Selecting a row copies its values into the text boxes
        private void dgvBrands_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBrands.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvBrands.SelectedRows[0];
            txtBrandName.Text = Convert.ToString(row.Cells["BrandName"].Value);
            txtCountry.Text = Convert.ToString(row.Cells["Country"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtBrandName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Brand name is required.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Brands (BrandName, Country) VALUES (@name, @country);",
                    new SqlParameter("@name", SqlDbType.NVarChar, 50) { Value = name },
                    new SqlParameter("@country", SqlDbType.NVarChar, 50) { Value = CountryValue() });

                ClearInputs();
                LoadBrands();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A brand with this name already exists.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The brand could not be added:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedBrandId();
            if (id == null)
            {
                MessageBox.Show("Select a brand from the list first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtBrandName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Brand name is required.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.Execute(
                    "UPDATE dbo.Brands SET BrandName = @name, Country = @country WHERE BrandID = @id;",
                    new SqlParameter("@name", SqlDbType.NVarChar, 50) { Value = name },
                    new SqlParameter("@country", SqlDbType.NVarChar, 50) { Value = CountryValue() },
                    new SqlParameter("@id", SqlDbType.Int) { Value = id.Value });

                ClearInputs();
                LoadBrands();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A brand with this name already exists.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The brand could not be updated:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedBrandId();
            if (id == null)
            {
                MessageBox.Show("Select a brand from the list first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete the selected brand?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                Db.Execute(
                    "DELETE FROM dbo.Brands WHERE BrandID = @id;",
                    new SqlParameter("@id", SqlDbType.Int) { Value = id.Value });

                ClearInputs();
                LoadBrands();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // 547 = foreign key violation: vehicles still use this brand
                MessageBox.Show("This brand has vehicles and cannot be deleted. (Bu markaya ait araçlar var.)",
                    "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The brand could not be deleted:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }
    }
}
