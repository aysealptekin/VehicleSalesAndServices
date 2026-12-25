using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmUsers : Form
    {
        private int? _selectedUserId = null;
        private string _selectedPasswordHash = null;

        public frmUsers()
        {
            InitializeComponent();

            Load += frmUsers_Load;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnRefresh.Click += btnRefresh_Click;
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Only Admin can manage users.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            LoadRoles();
            LoadEmployees();
            LoadUsers();
            ClearForm();
        }

        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Admin", "Sales", "Tech" });
            cmbRole.SelectedIndex = 1;
        }

        private void LoadEmployees()
        {
            DataTable dt = Db.Query(@"
                SELECT EmployeeID,
                       FirstName + ' ' + LastName + ' (' + Position + ')' AS DisplayName
                FROM dbo.Employees
                ORDER BY FirstName, LastName;");

            DataRow noneRow = dt.NewRow();
            noneRow["EmployeeID"] = DBNull.Value;
            noneRow["DisplayName"] = "(None - No Employee)";
            dt.Rows.InsertAt(noneRow, 0);

            cmbEmployee.DisplayMember = "DisplayName";
            cmbEmployee.ValueMember = "EmployeeID";
            cmbEmployee.DataSource = dt;
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = Db.Query(@"
                SELECT u.UserID,
                       u.EmployeeID,
                       e.FirstName + ' ' + e.LastName AS EmployeeName,
                       u.Username,
                       u.PasswordHash,
                       u.Role,
                       u.CanRead,
                       u.CanInsert,
                       u.CanUpdate,
                       u.CanDelete,
                       u.IsActive
                FROM dbo.Users u
                LEFT JOIN dbo.Employees e ON e.EmployeeID = u.EmployeeID
                ORDER BY u.UserID;");

            if (dgvUsers.Columns["PasswordHash"] != null)
                dgvUsers.Columns["PasswordHash"].Visible = false;
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            // SelectedRows is used because CurrentRow can still be the previous row here
            if (dgvUsers.SelectedRows.Count == 0) return;

            DataRowView row = (DataRowView)dgvUsers.SelectedRows[0].DataBoundItem;
            _selectedUserId = Convert.ToInt32(row["UserID"]);
            _selectedPasswordHash = row["PasswordHash"]?.ToString();

            txtUsername.Text = row["Username"]?.ToString();
            txtPassword.Clear();
            cmbRole.Text = row["Role"]?.ToString();

            cmbEmployee.SelectedValue = row["EmployeeID"] == DBNull.Value
                ? DBNull.Value
                : row["EmployeeID"];

            chkRead.Checked = Convert.ToBoolean(row["CanRead"]);
            chkInsert.Checked = Convert.ToBoolean(row["CanInsert"]);
            chkUpdate.Checked = Convert.ToBoolean(row["CanUpdate"]);
            chkDelete.Checked = Convert.ToBoolean(row["CanDelete"]);
            chkActive.Checked = Convert.ToBoolean(row["IsActive"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and password are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object empValue = (cmbEmployee.SelectedValue == null || cmbEmployee.SelectedValue == DBNull.Value)
                ? (object)DBNull.Value
                : Convert.ToInt32(cmbEmployee.SelectedValue);

            string hash = SecurityHelper.ComputeSha256UnicodeHex(password); 

            try
            {
                Db.Execute(@"
                    INSERT INTO dbo.Users
                        (EmployeeID, Username, PasswordHash, Role, CanRead, CanInsert, CanUpdate, CanDelete, IsActive)
                    VALUES
                        (@EmployeeID, @Username, @PasswordHash, @Role, @CanRead, @CanInsert, @CanUpdate, @CanDelete, @IsActive);",
                    new SqlParameter("@EmployeeID", empValue),
                    new SqlParameter("@Username", username),
                    new SqlParameter("@PasswordHash", hash),
                    new SqlParameter("@Role", cmbRole.Text),
                    new SqlParameter("@CanRead", chkRead.Checked),
                    new SqlParameter("@CanInsert", chkInsert.Checked),
                    new SqlParameter("@CanUpdate", chkUpdate.Checked),
                    new SqlParameter("@CanDelete", chkDelete.Checked),
                    new SqlParameter("@IsActive", chkActive.Checked));

                MessageBox.Show("User created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                ClearForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string username = txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(username, CurrentUser.Username, StringComparison.OrdinalIgnoreCase) && !chkActive.Checked)
            {
                MessageBox.Show("You cannot deactivate your own active account.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object empValue = (cmbEmployee.SelectedValue == null || cmbEmployee.SelectedValue == DBNull.Value)
                ? (object)DBNull.Value
                : Convert.ToInt32(cmbEmployee.SelectedValue);

            string hashToSave = string.IsNullOrEmpty(txtPassword.Text)
                ? _selectedPasswordHash
                : SecurityHelper.ComputeSha256UnicodeHex(txtPassword.Text);

            try
            {
                Db.Execute(@"
                    UPDATE dbo.Users
                    SET EmployeeID   = @EmployeeID,
                        Username     = @Username,
                        PasswordHash = @PasswordHash,
                        Role         = @Role,
                        CanRead      = @CanRead,
                        CanInsert    = @CanInsert,
                        CanUpdate    = @CanUpdate,
                        CanDelete    = @CanDelete,
                        IsActive     = @IsActive
                    WHERE UserID = @UserID;",
                    new SqlParameter("@UserID", _selectedUserId.Value),
                    new SqlParameter("@EmployeeID", empValue),
                    new SqlParameter("@Username", username),
                    new SqlParameter("@PasswordHash", (object)hashToSave ?? DBNull.Value),
                    new SqlParameter("@Role", cmbRole.Text),
                    new SqlParameter("@CanRead", chkRead.Checked),
                    new SqlParameter("@CanInsert", chkInsert.Checked),
                    new SqlParameter("@CanUpdate", chkUpdate.Checked),
                    new SqlParameter("@CanDelete", chkDelete.Checked),
                    new SqlParameter("@IsActive", chkActive.Checked));

                MessageBox.Show("User updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedUserId == CurrentUser.UserID)
            {
                MessageBox.Show("You cannot delete your own account.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete the selected user?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Db.Execute("DELETE FROM dbo.Users WHERE UserID = @UserID;",
                    new SqlParameter("@UserID", _selectedUserId.Value));

                LoadUsers();
                ClearForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadUsers();
        }

        private void ClearForm()
        {
            dgvUsers.ClearSelection();
            _selectedUserId = null;
            _selectedPasswordHash = null;
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 1;
            if (cmbEmployee.Items.Count > 0) cmbEmployee.SelectedIndex = 0;
            chkRead.Checked = true;
            chkInsert.Checked = false;
            chkUpdate.Checked = false;
            chkDelete.Checked = false;
            chkActive.Checked = true;
        }
    }
}
