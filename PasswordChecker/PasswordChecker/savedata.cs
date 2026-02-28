using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace PasswordChecker
{
    public partial class savedata : Form
    {
        string connString = @"Data Source=.\SQLEXPRESS; Initial Catalog=PasswordManagerDB; Integrated Security=True; TrustServerCertificate=True";

        public savedata()
        {
            InitializeComponent();
        }

        private void savedata_Load(object sender, EventArgs e)
        {
            LoadDataFromBackend();
        }

        private void LoadDataFromBackend()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT UserPassword AS [Saved Password], StrengthLevel AS [Strength], DateSaved AS [Date] FROM SavedPasswords ORDER BY ID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgview.DataSource = dt;
                    dgview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Retrieve Error: " + ex.Message);
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}