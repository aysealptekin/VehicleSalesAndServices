using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

namespace AracSatisServis
{
    // Reads vehicles from a CSV file into the Vehicles table, and writes the table to a CSV file.
    // Columns: BrandName, Model, ModelYear, VIN, Color, ListPrice, Status
    public partial class frmImportExport : Form
    {
        public frmImportExport()
        {
            InitializeComponent();

            btnImport.Click += btnImport_Click;
            btnExport.Click += btnExport_Click;

            // Import adds rows, so it needs the insert permission
            btnImport.Enabled = CurrentUser.IsAdmin || CurrentUser.CanInsert;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV Files (*.csv)|*.csv";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ImportFile(dialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV Files (*.csv)|*.csv";
                dialog.FileName = "vehicles.csv";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ExportFile(dialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void ImportFile(string path)
        {
            int added = 0;
            int skipped = 0;
            int rowNumber = 1;
            lstSkipped.Items.Clear();

            using (var reader = new TextFieldParser(path, Encoding.UTF8))
            {
                reader.SetDelimiters(",");
                reader.ReadLine();   // the first line has the column names

                while (!reader.EndOfData)
                {
                    rowNumber++;
                    try
                    {
                        AddVehicle(reader.ReadFields());
                        added++;
                    }
                    catch (Exception ex)
                    {
                        // A wrong row is skipped, the other rows continue
                        skipped++;
                        lstSkipped.Items.Add("Row " + rowNumber + " skipped: " + GetReason(ex));
                    }
                }
            }

            lblResult.Text = added + " rows added, " + skipped + " rows skipped.";
        }

        // Adds one CSV row to the Vehicles table, or throws an error if the row is wrong
        private void AddVehicle(string[] fields)
        {
            if (fields.Length != 7) throw new Exception("7 columns expected");

            string model = fields[1].Trim();
            string vin = fields[3].Trim();
            string color = fields[4].Trim();
            if (model == "" || vin == "") throw new Exception("Model or VIN is empty");

            int year;
            if (!int.TryParse(fields[2], out year) || year < 1980 || year > 2100)
                throw new Exception("Wrong model year: " + fields[2]);

            // InvariantCulture: the decimal separator in the file is always a dot
            decimal price;
            if (!decimal.TryParse(fields[5], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price))
                throw new Exception("Wrong price: " + fields[5]);

            // A sold vehicle needs a sale record, so only InStock vehicles are imported
            if (fields[6].Trim() != "InStock") throw new Exception("Status is not InStock");

            // The file has the brand name, the table needs the BrandID.
            // If the brand does not exist, SELECT gives no row and nothing is added.
            int count = Db.Execute(
                "INSERT INTO dbo.Vehicles (BrandID, Model, ModelYear, VIN, Color, ListPrice) " +
                "SELECT BrandID, @model, @year, @vin, @color, @price FROM dbo.Brands WHERE BrandName = @brand;",
                new SqlParameter("@brand", fields[0].Trim()),
                new SqlParameter("@model", model),
                new SqlParameter("@year", year),
                new SqlParameter("@vin", vin),
                new SqlParameter("@color", color == "" ? (object)DBNull.Value : color),
                new SqlParameter("@price", price));

            if (count == 0) throw new Exception("Brand not found: " + fields[0]);
        }

        private string GetReason(Exception ex)
        {
            // 2627 = UNIQUE constraint error
            SqlException sqlError = ex as SqlException;
            if (sqlError != null && sqlError.Number == 2627) return "This VIN already exists";
            return ex.Message;
        }

        private void ExportFile(string path)
        {
            DataTable table = Db.Query(
                "SELECT b.BrandName, v.Model, v.ModelYear, v.VIN, v.Color, v.ListPrice, v.Status " +
                "FROM dbo.Vehicles v JOIN dbo.Brands b ON b.BrandID = v.BrandID " +
                "ORDER BY b.BrandName, v.Model;");

            using (var writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("BrandName,Model,ModelYear,VIN,Color,ListPrice,Status");

                foreach (DataRow row in table.Rows)
                {
                    string price = Convert.ToDecimal(row["ListPrice"]).ToString(CultureInfo.InvariantCulture);

                    writer.WriteLine(Quote(row["BrandName"]) + "," + Quote(row["Model"]) + "," +
                        row["ModelYear"] + "," + Quote(row["VIN"]) + "," + Quote(row["Color"]) + "," +
                        price + "," + row["Status"]);
                }
            }

            lstSkipped.Items.Clear();
            lblResult.Text = table.Rows.Count + " rows exported.";
        }

        // Quotes keep a value together even if it has a comma in it
        private string Quote(object value)
        {
            return "\"" + value.ToString().Replace("\"", "\"\"") + "\"";
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
