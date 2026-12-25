namespace AracSatisServis
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuVehicles = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSales = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuServices = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBrands = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuParts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport2 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport3 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport4 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport5 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDeletedRecords = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBrands,
            this.mnuVehicles,
            this.mnuEmployees,
            this.mnuCustomers,
            this.mnuSales,
            this.mnuParts,
            this.mnuServices,
            this.mnuImportExport,
            this.mnuReports,
            this.mnuSystem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuVehicles
            // 
            this.mnuVehicles.Name = "mnuVehicles";
            this.mnuVehicles.Size = new System.Drawing.Size(76, 24);
            this.mnuVehicles.Text = "Vehicles";
            this.mnuVehicles.Click += new System.EventHandler(this.mnuVehicles_Click);
            // 
            // mnuCustomers
            // 
            this.mnuCustomers.Name = "mnuCustomers";
            this.mnuCustomers.Size = new System.Drawing.Size(92, 24);
            this.mnuCustomers.Text = "Customers";
            this.mnuCustomers.Click += new System.EventHandler(this.mnuCustomers_Click);
            // 
            // mnuSales
            // 
            this.mnuSales.Name = "mnuSales";
            this.mnuSales.Size = new System.Drawing.Size(57, 24);
            this.mnuSales.Text = "Sales";
            this.mnuSales.Click += new System.EventHandler(this.mnuSales_Click);
            // 
            // mnuServices
            // 
            this.mnuServices.Name = "mnuServices";
            this.mnuServices.Size = new System.Drawing.Size(76, 24);
            this.mnuServices.Text = "Services";
            this.mnuServices.Click += new System.EventHandler(this.mnuServices_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(78, 24);
            this.mnuReports.Text = "Reports ";
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuReport1,
            this.mnuReport2,
            this.mnuReport3,
            this.mnuReport4,
            this.mnuReport5});
            // 
            // mnuSystem
            // 
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Size = new System.Drawing.Size(70, 24);
            this.mnuSystem.Text = "System";
            this.mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBackup = new System.Windows.Forms.ToolStripMenuItem();

            // mnuUsers
            this.mnuUsers.Name = "mnuUsers";
            this.mnuUsers.Text = "Users";
            this.mnuUsers.Click += new System.EventHandler(this.mnuUsers_Click);

            // mnuBackup
            this.mnuBackup.Name = "mnuBackup";
            this.mnuBackup.Text = "Backup / Restore";
            this.mnuBackup.Click += new System.EventHandler(this.mnuBackup_Click);

            // mnuSystem
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
    this.mnuUsers,
    this.mnuBackup,
    this.mnuDeletedRecords
});
            // 
            // mnuBrands
            // 
            this.mnuBrands.Name = "mnuBrands";
            this.mnuBrands.Text = "Brands";
            this.mnuBrands.Click += new System.EventHandler(this.mnuBrands_Click);
            // 
            // mnuEmployees
            // 
            this.mnuEmployees.Name = "mnuEmployees";
            this.mnuEmployees.Text = "Employees";
            this.mnuEmployees.Click += new System.EventHandler(this.mnuEmployees_Click);
            // 
            // mnuParts
            // 
            this.mnuParts.Name = "mnuParts";
            this.mnuParts.Text = "Parts";
            this.mnuParts.Click += new System.EventHandler(this.mnuParts_Click);
            // 
            // mnuImportExport
            // 
            this.mnuImportExport.Name = "mnuImportExport";
            this.mnuImportExport.Text = "Import / Export";
            this.mnuImportExport.Click += new System.EventHandler(this.mnuImportExport_Click);
            // 
            // mnuReport1
            // 
            this.mnuReport1.Name = "mnuReport1";
            this.mnuReport1.Text = "1 - Vehicle Search";
            this.mnuReport1.Click += new System.EventHandler(this.mnuReport1_Click);
            // 
            // mnuReport2
            // 
            this.mnuReport2.Name = "mnuReport2";
            this.mnuReport2.Text = "2 - Customer Search";
            this.mnuReport2.Click += new System.EventHandler(this.mnuReport2_Click);
            // 
            // mnuReport3
            // 
            this.mnuReport3.Name = "mnuReport3";
            this.mnuReport3.Text = "3 - Monthly Sales";
            this.mnuReport3.Click += new System.EventHandler(this.mnuReport3_Click);
            // 
            // mnuReport4
            // 
            this.mnuReport4.Name = "mnuReport4";
            this.mnuReport4.Text = "4 - Service History";
            this.mnuReport4.Click += new System.EventHandler(this.mnuReport4_Click);
            // 
            // mnuReport5
            // 
            this.mnuReport5.Name = "mnuReport5";
            this.mnuReport5.Text = "5 - Monthly Service Revenue";
            this.mnuReport5.Click += new System.EventHandler(this.mnuReport5_Click);
            // 
            // mnuDeletedRecords
            // 
            this.mnuDeletedRecords.Name = "mnuDeletedRecords";
            this.mnuDeletedRecords.Text = "Deleted Records";
            this.mnuDeletedRecords.Click += new System.EventHandler(this.mnuDeletedRecords_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 500);
            this.Controls.Add(this.menuStrip1);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMain";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuVehicles;
        private System.Windows.Forms.ToolStripMenuItem mnuCustomers;
        private System.Windows.Forms.ToolStripMenuItem mnuSales;
        private System.Windows.Forms.ToolStripMenuItem mnuServices;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.ToolStripMenuItem mnuBackup;
        private System.Windows.Forms.ToolStripMenuItem mnuBrands;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployees;
        private System.Windows.Forms.ToolStripMenuItem mnuParts;
        private System.Windows.Forms.ToolStripMenuItem mnuImportExport;
        private System.Windows.Forms.ToolStripMenuItem mnuReport1;
        private System.Windows.Forms.ToolStripMenuItem mnuReport2;
        private System.Windows.Forms.ToolStripMenuItem mnuReport3;
        private System.Windows.Forms.ToolStripMenuItem mnuReport4;
        private System.Windows.Forms.ToolStripMenuItem mnuReport5;
        private System.Windows.Forms.ToolStripMenuItem mnuDeletedRecords;
    }
}
