using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PasswordChecker
{
    public partial class Form1 : Form
    {
        string connString = @"Data Source=.\SQLEXPRESS; Initial Catalog=PasswordManagerDB; Integrated Security=True; TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            int score = CheckStrength(password);
            pbStrength.Value = score;
            UpdateUI(score);
        }

        private int CheckStrength(string password)
        {
            int score = 0;
            if (string.IsNullOrEmpty(password)) return 0;
            if (password.Length >= 8) score += 25;
            if (Regex.IsMatch(password, @"[A-Z]") && Regex.IsMatch(password, @"[a-z]")) score += 25;
            if (Regex.IsMatch(password, @"\d")) score += 25;
            if (Regex.IsMatch(password, @"[!@#$%^&*()]")) score += 25;
            return score;
        }

        private void UpdateUI(int score)
        {
            if (score <= 25)
            {
                lblStatus.Text = "Strength: Weak"; lblStatus.ForeColor = Color.Red;
            }
            else if (score <= 75)
            {
                lblStatus.Text = "Strength: Medium"; lblStatus.ForeColor = Color.Yellow;
            }
            else
            {
                lblStatus.Text = "Strength: Strong"; lblStatus.ForeColor = Color.LightGreen;
            }
        }

        private void btnsuggest_Click(object sender, EventArgs e)
        {
            string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
            Random rand = new Random();
            char[] pass = new char[12];
            for (int i = 0; i < 12; i++)
                pass[i] = chars[rand.Next(chars.Length)];

            txtPassword.Text = new string(pass);
            txtPassword.ForeColor = Color.Red;
            txtPassword.Enabled = false;
            label1.Text = txtPassword.Text;
        }

        private void btnsavetohistory_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Pehle password box mein kuch likhain!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "INSERT INTO SavedPasswords (UserPassword, StrengthLevel, DateSaved) VALUES (@pass, @str, @date)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@str", lblStatus.Text);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show(" Data Entered Successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnshowsavepas_Click_1(object sender, EventArgs e)
        {
            savedata history = new savedata();
            history.Show();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}