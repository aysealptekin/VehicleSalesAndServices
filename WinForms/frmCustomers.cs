using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmCustomers : Form
    {
        public frmCustomers()
        {
            InitializeComponent();

            Shown += frmCustomers_Shown;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void frmCustomers_Shown(object sender, EventArgs e)
        {
            // Buttons depend on the permissions of the logged-in user
            btnAdd.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
            btnUpdate.Enabled = CurrentUser.IsAdmin || CurrentUser.CanUpdate;
            btnDelete.Enabled = CurrentUser.IsAdmin || CurrentUser.CanDelete;

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.DataSource = Db.Query(
                    "SELECT CustomerID, FirstName, LastName, Phone, Email, City, Address, IsActive " +
                    "FROM dbo.Customers ORDER BY FirstName, LastName;");
                dgvCustomers.Columns["CustomerID"].Visible = false;
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ClearInputs()
        {
            dgvCustomers.ClearSelection();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCity.Clear();
            txtAddress.Clear();
            chkIsActive.Checked = true;
        }

        // Selecting a row copies its values into the inputs
        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvCustomers.SelectedRows[0];
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtCity.Text = row.Cells["City"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!NamesAreFilled()) return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City, Address, IsActive) " +
                    "VALUES (@firstName, @lastName, @phone, @email, @city, @address, @isActive);",
                    new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@lastName", txtLastName.Text.Trim()),
                    new SqlParameter("@phone", TextOrNull(txtPhone)),
                    new SqlParameter("@email", TextOrNull(txtEmail)),
                    new SqlParameter("@city", TextOrNull(txtCity)),
                    new SqlParameter("@address", TextOrNull(txtAddress)),
                    new SqlParameter("@isActive", chkIsActive.Checked));

                LoadCustomers();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected() || !NamesAreFilled()) return;

            try
            {
                Db.Execute(
                    "UPDATE dbo.Customers SET FirstName = @firstName, LastName = @lastName, Phone = @phone, " +
                    "Email = @email, City = @city, Address = @address, IsActive = @isActive " +
                    "WHERE CustomerID = @id;",
                    new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@lastName", txtLastName.Text.Trim()),
                    new SqlParameter("@phone", TextOrNull(txtPhone)),
                    new SqlParameter("@email", TextOrNull(txtEmail)),
                    new SqlParameter("@city", TextOrNull(txtCity)),
                    new SqlParameter("@address", TextOrNull(txtAddress)),
                    new SqlParameter("@isActive", chkIsActive.Checked),
                    new SqlParameter("@id", SelectedCustomerId()));

                LoadCustomers();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!RowIsSelected()) return;

            DialogResult answer = MessageBox.Show("Delete the selected customer?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                // trg_Customers_Delete archives the customer, or raises an error
                // if the customer has a sale or a service record.
                Db.Execute(
                    "DELETE FROM dbo.Customers WHERE CustomerID = @id;",
                    new SqlParameter("@id", SelectedCustomerId()));

                LoadCustomers();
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

        private int SelectedCustomerId()
        {
            return Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value);
        }

        private bool RowIsSelected()
        {
            if (dgvCustomers.SelectedRows.Count > 0) return true;

            MessageBox.Show("Select a customer from the list first.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool NamesAreFilled()
        {
            if (txtFirstName.Text.Trim() != "" && txtLastName.Text.Trim() != "") return true;

            MessageBox.Show("First name and last name are required.", "Warning",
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
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
