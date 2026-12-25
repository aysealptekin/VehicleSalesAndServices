using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmEmployees : Form
    {
        public frmEmployees()
        {
            InitializeComponent();

            Shown += frmEmployees_Shown;
            dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmEmployees_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                dgvEmployees.DataSource = Db.Query(
                    "SELECT EmployeeID, FirstName, LastName, Position, Phone " +
                    "FROM dbo.Employees ORDER BY FirstName, LastName;");
                dgvEmployees.Columns["EmployeeID"].Visible = false;
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ClearInputs()
        {
            dgvEmployees.ClearSelection();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            cmbPosition.SelectedIndex = -1;
        }

        // Selecting a row copies its values into the inputs
        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvEmployees.SelectedRows[0];
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            cmbPosition.Text = row.Cells["Position"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!InputsAreFilled()) return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Employees (FirstName, LastName, Position, Phone) " +
                    "VALUES (@firstName, @lastName, @position, @phone);",
                    new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@lastName", txtLastName.Text.Trim()),
                    new SqlParameter("@position", cmbPosition.Text),
                    new SqlParameter("@phone", txtPhone.Text.Trim()));

                LoadEmployees();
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
                    "UPDATE dbo.Employees SET FirstName = @firstName, LastName = @lastName, " +
                    "Position = @position, Phone = @phone WHERE EmployeeID = @id;",
                    new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@lastName", txtLastName.Text.Trim()),
                    new SqlParameter("@position", cmbPosition.Text),
                    new SqlParameter("@phone", txtPhone.Text.Trim()),
                    new SqlParameter("@id", SelectedEmployeeID()));

                LoadEmployees();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected()) return;

            DialogResult answer = MessageBox.Show("Delete the selected employee?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                Db.Execute("DELETE FROM dbo.Employees WHERE EmployeeID = @id;",
                    new SqlParameter("@id", SelectedEmployeeID()));

                LoadEmployees();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // 547 = foreign key error: other tables still use this employee
                MessageBox.Show("This employee has sales, service records or a user account and cannot be deleted.",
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

        private int SelectedEmployeeID()
        {
            return Convert.ToInt32(dgvEmployees.SelectedRows[0].Cells["EmployeeID"].Value);
        }

        private bool RowIsSelected()
        {
            if (dgvEmployees.SelectedRows.Count > 0) return true;

            MessageBox.Show("Select an employee from the list first.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool InputsAreFilled()
        {
            if (txtFirstName.Text.Trim() != "" && txtLastName.Text.Trim() != "" && cmbPosition.SelectedIndex >= 0) return true;

            MessageBox.Show("First name, last name and position are required.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
