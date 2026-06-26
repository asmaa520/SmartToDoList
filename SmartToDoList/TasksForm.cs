using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class TasksForm : Form
    {
        BDConnect db = new BDConnect();
        int timeLeft = 1500;
        bool isWorking = true;

        public TasksForm()
        {
            InitializeComponent();


            guna2DataGridView1.AutoGenerateColumns = false;
            lblTotalValue.Text = "0";
            lblPendingValue.Text = "0";
            lblDoneValue.Text = "0";

            LoadUserTasks();
            UpdateDashboard();
            guna2TextBox2.TextChanged += new EventHandler(guna2TextBox1_TextChanged);
            guna2DataGridView1.CellDoubleClick += new DataGridViewCellEventHandler(guna2DataGridView1_CellDoubleClick);
        }

        public void LoadUserTasks()
        {
            string query = "SELECT TaskID, Title, Description, DueDate, Status FROM Tasks WHERE UserID = @userId AND Status = 'Pending'";

            try
            {
                db.OpenConnection();
                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        guna2DataGridView1.AutoGenerateColumns = false;


                        colTaskID.DataPropertyName = "TaskID";
                        colTitle.DataPropertyName = "Title";
                        colDescription.DataPropertyName = "Description";
                        colDueDate.DataPropertyName = "DueDate";
                        colStatus.DataPropertyName = "Status";

                        guna2DataGridView1.DataSource = table;


                        UpdateDashboard();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading tasks: " + ex.Message); }
            finally { db.CloseConnection(); }
        }
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = guna2TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || searchText == "Search for a task..")
            {
                LoadUserTasks();
                return;
            }

            string searchQuery = "SELECT TaskID, Title, Description, DueDate, Status FROM Tasks WHERE UserID = @userId AND Status = 'Pending' AND Title LIKE @searchPattern";

            try
            {
                db.OpenConnection();
                using (MySqlCommand cmd = new MySqlCommand(searchQuery, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                    cmd.Parameters.AddWithValue("@searchPattern", "%" + searchText + "%");

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        guna2DataGridView1.DataSource = table;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error during search: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.CloseConnection();
            }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataTable dt = (DataTable)guna2DataGridView1.DataSource;
            int taskId = Convert.ToInt32(dt.Rows[e.RowIndex]["TaskID"]);

            if (guna2DataGridView1.Columns[e.ColumnIndex].HeaderText == "Complete" || e.ColumnIndex == 5)
            {
                string checkSubtasksQuery = "SELECT COUNT(*) FROM SubTasks WHERE TaskID = @taskId AND IsDone = 0";

                try
                {
                    db.OpenConnection();
                    using (MySqlCommand checkCmd = new MySqlCommand(checkSubtasksQuery, db.GetConnection()))
                    {
                        checkCmd.Parameters.AddWithValue("@taskId", taskId);
                        int pendingSubtasks = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (pendingSubtasks > 0)
                        {
                            MessageBox.Show($"You cannot complete this task yet! You still have {pendingSubtasks} pending subtask(s).",
                                            "Incomplete Subtasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string updateQuery = "UPDATE Tasks SET Status = 'Done' WHERE TaskID = @taskId";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, db.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@taskId", taskId);
                        cmd.ExecuteNonQuery();
                    }

                    string checkRemaining = "SELECT COUNT(*) FROM Tasks WHERE UserID = @userId AND Status = 'Pending'";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkRemaining, db.GetConnection()))
                    {
                        checkCmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                        int remaining = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (remaining == 0)
                        {
                            MessageBox.Show("Congratulations You have completed all your tasks", "All Tasks Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            lblTotalValue.Text = "0";
                            lblPendingValue.Text = "0";
                            lblDoneValue.Text = "0";
                        }
                        else
                        {
                            MessageBox.Show("Great job! Task completed. ", "Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    LoadUserTasks();
                }
                catch (MySqlException ex) { MessageBox.Show("Error: " + ex.Message); }
                finally { db.CloseConnection(); }
            }

            if (guna2DataGridView1.Columns[e.ColumnIndex].HeaderText == "Delete" || e.ColumnIndex == 6)
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this task? ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    string deleteQuery = "DELETE FROM Tasks WHERE TaskID = @taskId";
                    try
                    {
                        db.OpenConnection();
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, db.GetConnection()))
                        {
                            cmd.Parameters.AddWithValue("@taskId", taskId);
                            cmd.ExecuteNonQuery();
                        }
                        LoadUserTasks();
                    }
                    catch (MySqlException ex) { MessageBox.Show("Error: " + ex.Message); }
                    finally { db.CloseConnection(); }
                }
            }
        }

        private void guna2DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (guna2DataGridView1.Columns[e.ColumnIndex].HeaderText == "Complete" ||
                guna2DataGridView1.Columns[e.ColumnIndex].HeaderText == "Delete")
                return;

            try
            {
                DataTable dt = (DataTable)guna2DataGridView1.DataSource;
                int taskId = Convert.ToInt32(dt.Rows[e.RowIndex]["TaskID"]);
                string taskTitle = dt.Rows[e.RowIndex]["Title"].ToString();

                SubtasksForm subtasksForm = new SubtasksForm(taskId, taskTitle);
                subtasksForm.FormClosed += (s, args) => { LoadUserTasks(); };
                subtasksForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            AddTaskForm addTask = new AddTaskForm();
            if (addTask.ShowDialog() == DialogResult.OK)
            {
                LoadUserTasks();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e) { }
        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e) { }

        public void UpdateDashboard()
        {
            string query = @"SELECT 
                        COUNT(*) AS TotalCount,
                        SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingCount,
                        SUM(CASE WHEN Status = 'Done' THEN 1 ELSE 0 END) AS DoneCount
                     FROM Tasks WHERE UserID = @userId";

            try
            {
                db.OpenConnection();
                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@userId", LoginForm.CurrentUserID);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            double total = reader["TotalCount"] != DBNull.Value ? Convert.ToDouble(reader["TotalCount"]) : 0;
                            double pending = reader["PendingCount"] != DBNull.Value ? Convert.ToDouble(reader["PendingCount"]) : 0;
                            double done = reader["DoneCount"] != DBNull.Value ? Convert.ToDouble(reader["DoneCount"]) : 0;

                            lblTotalValue.Text = total.ToString();
                            lblPendingValue.Text = pending.ToString();
                            lblDoneValue.Text = done.ToString();

                            int score = (total == 0) ? 0 : (int)Math.Round((done / total) * 100);
                            pbScore.Value = score;
                            pbScore.Text = score.ToString() + "%";


                            if (score < 30) pbScore.ProgressColor = Color.Red;
                            else if (score < 70) pbScore.ProgressColor = Color.Orange;
                            else pbScore.ProgressColor = Color.Green;
                        }
                    }
                }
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

        private void guna2DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();

                if (priority == "High")
                {
                    e.CellStyle.BackColor = Color.LightPink;
                    e.CellStyle.ForeColor = Color.DarkRed;
                }
                else if (priority == "Medium")
                {
                    e.CellStyle.BackColor = Color.LightYellow;
                    e.CellStyle.ForeColor = Color.Orange;
                }
                else if (priority == "Low")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void guna2DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && guna2DataGridView1.Columns[e.ColumnIndex].Name == "Priority")
            {
                string newPriority = guna2DataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                string taskId = guna2DataGridView1.Rows[e.RowIndex].Cells["TaskID"].Value.ToString();

                string query = "UPDATE Tasks SET Priority = @priority WHERE TaskID = @taskId";

                try
                {
                    db.OpenConnection();
                    using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                    {
                        cmd.Parameters.AddWithValue("@priority", newPriority);
                        cmd.Parameters.AddWithValue("@taskId", taskId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error" + ex.Message);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == guna2DataGridView1.Columns["Priority"].Index && e.RowIndex >= 0)
            {
                guna2DataGridView1.BeginEdit(true); // بيبدأ التعديل فوراً
                ((ComboBox)guna2DataGridView1.EditingControl).DroppedDown = true; // بيفتح القائمة أوتوماتيك
            }
        }

        private void TasksForm_Load(object sender, EventArgs e)
        {
            if (guna2DataGridView1.Columns.Contains("Priority"))
            {
                DataGridViewComboBoxColumn cmb = (DataGridViewComboBoxColumn)guna2DataGridView1.Columns["Priority"];
                cmb.Items.Clear();
                cmb.Items.Add("High");
                cmb.Items.Add("Medium");
                cmb.Items.Add("Low");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                int minutes = timeLeft / 60;
                int seconds = timeLeft % 60;

                label1.Text = string.Format("{0:00}:{1:00}", minutes, seconds);

                guna2CircleProgressBar1.Value = timeLeft;

              
                if (timeLeft <= 60) 
                {
                    guna2CircleProgressBar1.ProgressColor = Color.Red;
                    guna2CircleProgressBar1.ProgressColor2 = Color.DarkRed;
                }
                else if (isWorking)
                {
                    guna2CircleProgressBar1.ProgressColor = Color.DodgerBlue;
                    guna2CircleProgressBar1.ProgressColor2 = Color.Blue;
                }
                else 
                {
                    guna2CircleProgressBar1.ProgressColor = Color.LimeGreen;
                    guna2CircleProgressBar1.ProgressColor2 = Color.Green;
                }
            }
            else
            {
                timer1.Stop();
                MessageBox.Show(isWorking ? "Take a break" : "Break has been ended , back to work!");

                timeLeft = isWorking ? 300 : 1500;
                isWorking = !isWorking;
                timer1.Start();
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) 
            {
                timer1.Stop();
                btnStart.Text = "Start"; 
                btnStart.FillColor = Color.FromArgb(94, 148, 255); 
            }
            else
            {
                timer1.Start();
                btnStart.Text = "Stop"; 
                btnStart.FillColor = Color.Red; 
            }
        }
    }
}
