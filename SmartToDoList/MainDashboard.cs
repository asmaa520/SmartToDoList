using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class MainDashboard : Form
    {
        BDConnect db = new BDConnect();
        public MainDashboard()
        {
            InitializeComponent();
            btnTasks.Checked = true;
            btnResetDashboard.Checked = false;
            btnProfile.Checked = false;
            btnLogout.Checked = false;
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {
            openChildForm(new TasksForm());
        }

        private void openChildForm(Form childForm)
        {
            if (mainPanel.Controls.Count > 0)
                mainPanel.Controls[0].Dispose();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            mainPanel.Controls.Add(childForm);
            mainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnTasks_Click(object sender, EventArgs e)
        {
            btnTasks.Checked = true;
            btnResetDashboard.Checked = false;
            btnProfile.Checked = false;
            btnLogout.Checked = false;
            openChildForm(new TasksForm());
        }

        private void btnResetDashboard_Click(object sender, EventArgs e)
        {
            btnTasks.Checked = false;
            btnResetDashboard.Checked = true;
            btnProfile.Checked = false;
            btnLogout.Checked = false;

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            btnTasks.Checked = false;
            btnResetDashboard.Checked = false;
            btnProfile.Checked = true;
            btnLogout.Checked = false;

            openChildForm(new ProfileForm());
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            btnTasks.Checked = false;
            btnResetDashboard.Checked = false;
            btnProfile.Checked = false;
            btnLogout.Checked = true;

            LoginForm login = new LoginForm(this);
            login.Show();

            this.Hide();
        }

        private void btnProfile_Click_1(object sender, EventArgs e)
        {
            btnTasks.Checked = false;
            btnResetDashboard.Checked = false;
            btnProfile.Checked = true;
            btnLogout.Checked = false;

            openChildForm(new ProfileForm());
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnResetDashboard_Click_1(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to clear all completed tasks and reset dashboard?",
                                          "Reset Dashboard", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string resetQuery = "DELETE FROM Tasks WHERE UserID = @userId";

                try
                {
                    db.OpenConnection();
                    using (MySqlCommand cmd = new MySqlCommand(resetQuery, db.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                        cmd.ExecuteNonQuery();
                    }

                    if (mainPanel.Controls.Count > 0 && mainPanel.Controls[0] is TasksForm)
                    {
                        TasksForm currentTasksForm = (TasksForm)mainPanel.Controls[0];

                        currentTasksForm.LoadUserTasks();

                        currentTasksForm.UpdateDashboard();
                    }

                    MessageBox.Show("Dashboard reset successfully. Ready for new challenges.",
                                    "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}