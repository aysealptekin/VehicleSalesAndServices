using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmParts : Form
    {
        public frmParts()
        {
            InitializeComponent();

            Shown += frmParts_Shown;
            dgvParts.SelectionChanged += dgvParts_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmParts_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadParts();
        }

        private void LoadParts()
        {
            try
            {
                dgvParts.DataSource = Db.Query(
                    "SELECT PartID, PartName, UnitPrice, StockQty FROM dbo.Parts ORDER BY PartName;");
                dgvParts.Columns["PartID"].Visible = false;
                dgvParts.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ClearInputs()
        {
            dgvParts.ClearSelection();
            txtPartName.Clear();
            numUnitPrice.Value = 0;
            numStockQty.Value = 0;
        }

        // Selecting a row copies its values into the inputs
        private void dgvParts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvParts.SelectedRows[0];
            txtPartName.Text = row.Cells["PartName"].Value.ToString();
            numUnitPrice.Value = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
            numStockQty.Value = Convert.ToInt32(row.Cells["StockQty"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!InputsAreFilled()) return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Parts (PartName, UnitPrice, StockQty) VALUES (@partName, @unitPrice, @stockQty);",
                    new SqlParameter("@partName", txtPartName.Text.Trim()),
                    new SqlParameter("@unitPrice", numUnitPrice.Value),
                    new SqlParameter("@stockQty", (int)numStockQty.Value));

                LoadParts();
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
                Db.Execute(
                    "UPDATE dbo.Parts SET PartName = @partName, UnitPrice = @unitPrice, StockQty = @stockQty " +
                    "WHERE PartID = @id;",
                    new SqlParameter("@partName", txtPartName.Text.Trim()),
                    new SqlParameter("@unitPrice", numUnitPrice.Value),
                    new SqlParameter("@stockQty", (int)numStockQty.Value),
                    new SqlParameter("@id", SelectedPartID()));

                LoadParts();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected()) return;

            DialogResult answer = MessageBox.Show("Delete the selected part?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                Db.Execute("DELETE FROM dbo.Parts WHERE PartID = @id;",
                    new SqlParameter("@id", SelectedPartID()));

                LoadParts();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // 547 = foreign key error: other tables still use this part
                MessageBox.Show("This part was used in a service and cannot be deleted.",
                    "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private int SelectedPartID()
        {
            return Convert.ToInt32(dgvParts.SelectedRows[0].Cells["PartID"].Value);
        }

        private bool RowIsSelected()
        {
            if (dgvParts.SelectedRows.Count > 0) return true;

            MessageBox.Show("Select a part from the list first.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool InputsAreFilled()
        {
            if (txtPartName.Text.Trim() != "" && numUnitPrice.Value > 0) return true;

            MessageBox.Show("Part name and unit price are required.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
