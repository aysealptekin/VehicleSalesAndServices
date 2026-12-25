using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
            AcceptButton = btnLogin;
            btnLogin.Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and password are required.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string passwordHash = SecurityHelper.ComputeSha256UnicodeHex(password);

                DataTable result = Db.QueryStoredProcedure(
                    "dbo.sp_Login",
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 256) { Value = passwordHash }
                );

                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("Wrong username or password, or the account is inactive.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow row = result.Rows[0];
                CurrentUser.UserID = Convert.ToInt32(row["UserID"]);
                CurrentUser.EmployeeID = row["EmployeeID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["EmployeeID"]);
                CurrentUser.Username = row["Username"].ToString();
                CurrentUser.Role = row["Role"].ToString();
                CurrentUser.CanRead = Convert.ToBoolean(row["CanRead"]);
                CurrentUser.CanInsert = Convert.ToBoolean(row["CanInsert"]);
                CurrentUser.CanUpdate = Convert.ToBoolean(row["CanUpdate"]);
                CurrentUser.CanDelete = Convert.ToBoolean(row["CanDelete"]);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during login:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     
    }
}
