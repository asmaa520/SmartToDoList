using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class RegisterForm : Form
    {
        BDConnect db = new BDConnect();

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill out all fields before proceeding!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Please enter a valid email address (e.g., name@example.com)!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long for better security!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO Users (UserName, Email, Password) VALUES (@username, @email, @password)";

            try
            {
                db.OpenConnection();

                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Account created successfully! Welcome to your Smart Task Manager 🎉", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        string idQuery = "SELECT LAST_INSERT_ID()";
                        using (MySqlCommand idCmd = new MySqlCommand(idQuery, db.GetConnection()))
                        {
                            LoginForm.CurrentUserID = Convert.ToInt32(idCmd.ExecuteScalar());
                        }

                        txtUsername.Clear();
                        txtEmail.Clear();
                        txtPassword.Clear();

                        MainDashboard main = new MainDashboard();
                        main.Show();
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Something went wrong. Registration failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("This email address is already registered! Please use a different one.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                db.CloseConnection();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void lgnlbl_MouseEnter(object sender, EventArgs e)
        {
            lgnlbl.ForeColor = ColorTranslator.FromHtml("#FF85BB");
            lgnlbl.Font = new Font(lgnlbl.Font, FontStyle.Bold | FontStyle.Underline);
            lgnlbl.Cursor = Cursors.Hand;
        }

        private void lgnlbl_MouseLeave(object sender, EventArgs e)
        {
            lgnlbl.ForeColor = ColorTranslator.FromHtml("#021A54");
            lgnlbl.Font = new Font(lgnlbl.Font, FontStyle.Regular);
        }
    }
}