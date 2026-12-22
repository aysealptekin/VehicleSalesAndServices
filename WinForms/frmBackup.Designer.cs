namespace AracSatisServis
{
    partial class frmBackup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtBackupPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtBackupPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.txtBackupPath.Location = new System.Drawing.Point(20, 24);
            this.txtBackupPath.Size = new System.Drawing.Size(430, 25);

            this.btnBrowse.Location = new System.Drawing.Point(460, 23);
            this.btnBrowse.Size = new System.Drawing.Size(90, 27);
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.btnBackup.Location = new System.Drawing.Point(20, 70);
            this.btnBackup.Size = new System.Drawing.Size(150, 38);
            this.btnBackup.Text = "Backup Database";
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);

            this.btnRestore.Location = new System.Drawing.Point(185, 70);
            this.btnRestore.Size = new System.Drawing.Size(150, 38);
            this.btnRestore.Text = "Restore Database";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.lblStatus.Location = new System.Drawing.Point(20, 125);
            this.lblStatus.Size = new System.Drawing.Size(530, 25);
            this.lblStatus.Text = "Ready.";

            this.ClientSize = new System.Drawing.Size(570, 170);
            this.Controls.Add(this.txtBackupPath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.lblStatus);
            this.Name = "frmBackup";
            this.Text = "Backup / Restore";
            this.Load += new System.EventHandler(this.frmBackup_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
