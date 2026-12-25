using System;
using System.Windows.Forms;
using MySqlConnector;
using Garage_Management_system.Data;
using Garage_Management_system.Helpers;

namespace Garage_Management_system
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Wire up form and button events
            this.Load += LoginForm_Load;
            this.btnLogin.Click += btnLogin_Click;
            this.btnClear.Click += btnClear_Click;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            EnsureDefaultAdminExists();
            txtUsername.Focus();
        }

        /// <summary>
        /// Creates a default admin user if the Users table has no records yet.
        /// </summary>
        private void EnsureDefaultAdminExists()
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string countQuery = "SELECT COUNT(*) FROM Users;";
                    using (MySqlCommand countCmd = new MySqlCommand(countQuery, conn))
                    {
                        long userCount = Convert.ToInt64(countCmd.ExecuteScalar());
                        if (userCount == 0)
                        {
                            string insertQuery = @"INSERT INTO Users (Username, PasswordHash, FullName, Role)
                                                   VALUES (@Username, @PasswordHash, @FullName, @Role);";

                            using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@Username", "admin");
                                insertCmd.Parameters.AddWithValue("@PasswordHash", SecurityHelper.HashPassword("admin123"));
                                insertCmd.Parameters.AddWithValue("@FullName", "System Administrator");
                                insertCmd.Parameters.AddWithValue("@Role", "Admin");
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing user accounts:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                string passwordHash = SecurityHelper.HashPassword(password);

                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT UserID, FullName, Role
                                     FROM Users
                                     WHERE Username = @Username AND PasswordHash = @PasswordHash
                                     LIMIT 1;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["FullName"].ToString();
                                string role = reader["Role"].ToString();

                                MessageBox.Show($"Welcome back, {fullName} ({role})!", "Login Successful",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                using (DashboardForm dashboard = new DashboardForm())
                                {
                                    dashboard.ShowDialog();
                                }
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password. Please try again.",
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPassword.Clear();
                                txtPassword.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while logging in:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}