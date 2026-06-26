using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class AddTaskForm : Form
    {
        BDConnect db = new BDConnect();

        public AddTaskForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string description = txtDescription.Text.Trim();
            DateTime dueDate = dtpDueDate.Value;
            string status = "Pending";

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a task title!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO Tasks (UserID, Title, Description, DueDate, Status) VALUES (@userId, @title, @desc, @date, @status)";

            try
            {
                db.OpenConnection();

                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@date", dueDate);
                    cmd.Parameters.AddWithValue("@status", status);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Task Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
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

        private void txtTitle_TextChanged(object sender, EventArgs e) { }
    }
}