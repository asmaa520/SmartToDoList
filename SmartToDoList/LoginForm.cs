using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class LoginForm : Form
    {
        BDConnect db = new BDConnect();

        public static int CurrentUserID = 0;

        private MainDashboard _dashboard;

        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(MainDashboard dashboard)
        {
            InitializeComponent();
            _dashboard = dashboard;
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT UserID, UserName FROM Users WHERE Email = @email AND Password = @password";

            try
            {
                db.OpenConnection();

                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CurrentUserID = Convert.ToInt32(reader["UserID"]);
                            string username = reader["UserName"].ToString();

                            MessageBox.Show($"Welcome back, {username}", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (_dashboard != null)
                            {
                                _dashboard.Show();
                            }
                            else
                            {
                                MainDashboard main = new MainDashboard();
                                main.Show();
                            }

                            this.Hide(); 
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password! Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.CloseConnection();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void label6_MouseHover(object sender, EventArgs e) { }

        private void regislbl_MouseEnter(object sender, EventArgs e)
        {
            regislbl.ForeColor = ColorTranslator.FromHtml("#FF85BB");
            regislbl.Font = new Font(regislbl.Font, FontStyle.Bold);
            regislbl.Cursor = Cursors.Hand;
        }

        private void regislbl_MouseLeave(object sender, EventArgs e)
        {
            regislbl.ForeColor = ColorTranslator.FromHtml("#021A54");
            regislbl.Font = new Font(regislbl.Font, FontStyle.Regular);
        }
    }
}