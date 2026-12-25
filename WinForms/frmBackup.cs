using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AracSatisServis
{
    public partial class frmBackup : Form
    {
        public frmBackup()
        {
            InitializeComponent();
        }

        private void frmBackup_Load(object sender, EventArgs e)
        {
            // The file is written by the SQL Server service, not by this program.
            // The service has no permission for some user folders, so a common folder is suggested.
            txtBackupPath.Text = @"C:\Backup\VehicleSalesAndServices.bak";
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "SQL Backup Files (*.bak)|*.bak";
                sfd.FileName = Path.GetFileName(txtBackupPath.Text);
                if (sfd.ShowDialog(this) == DialogResult.OK)
                    txtBackupPath.Text = sfd.FileName;
            }
        }
        private string GetMasterConnectionString()
        {
            var baseConn = System.Configuration.ConfigurationManager
                .ConnectionStrings["AracSatisServisConn"].ConnectionString;
            var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(baseConn)
            {
                InitialCatalog = "master"
            };
            return builder.ConnectionString;
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string path = txtBackupPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("Please choose a backup file path.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                using (var conn = new System.Data.SqlClient.SqlConnection(GetMasterConnectionString()))
                using (var cmd = conn.CreateCommand())
                {
                    conn.Open();
                    cmd.CommandTimeout = 120;
                    cmd.CommandText = @"
                BACKUP DATABASE [VehicleSalesAndServices]
                TO DISK = @path
                WITH FORMAT, INIT, NAME = N'VehicleSalesAndServices-Full Backup';";
                    cmd.Parameters.AddWithValue("@path", path);
                    cmd.ExecuteNonQuery();
                }

                lblStatus.Text = $"Backup completed: {DateTime.Now:HH:mm:ss}";
                MessageBox.Show("Backup completed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            string path = txtBackupPath.Text.Trim();
            if (!File.Exists(path))
            {
                MessageBox.Show("Backup file not found.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Restore will overwrite current data. Continue?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(GetMasterConnectionString()))
                {
                    conn.Open();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandTimeout = 120;
                        cmd.CommandText = @"
                    IF DB_ID(N'VehicleSalesAndServices') IS NOT NULL
                        ALTER DATABASE [VehicleSalesAndServices] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";
                        cmd.ExecuteNonQuery();
                    }

                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandTimeout = 300;
                            cmd.CommandText = @"
                        RESTORE DATABASE [VehicleSalesAndServices]
                        FROM DISK = @path
                        WITH REPLACE;";
                            cmd.Parameters.AddWithValue("@path", path);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    finally
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandTimeout = 120;
                            cmd.CommandText = @"
                        IF DB_ID(N'VehicleSalesAndServices') IS NOT NULL
                            ALTER DATABASE [VehicleSalesAndServices] SET MULTI_USER;";
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                lblStatus.Text = $"Restore completed: {DateTime.Now:HH:mm:ss}";
                MessageBox.Show("Restore completed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
