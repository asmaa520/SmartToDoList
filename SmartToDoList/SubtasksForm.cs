using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartToDoList
{
    public partial class SubtasksForm : Form
    {
        BDConnect db = new BDConnect();
        private int _mainTaskId;

        public SubtasksForm(int mainTaskId, string taskTitle)
        {
            InitializeComponent();
            _mainTaskId = mainTaskId;
            lblTaskTitle.Text = $"Subtasks for: {taskTitle}";

            this.Load += new EventHandler(SubtasksForm_Load);
            btnAddSubtask.Click += new EventHandler(btnAddSubtask_Click);
            guna2DataGridView1.CellContentClick += new DataGridViewCellEventHandler(guna2DataGridView1_CellContentClick);

            guna2DataGridView1.RowPostPaint += new DataGridViewRowPostPaintEventHandler(guna2DataGridView1_RowPostPaint);
        }

        private void LoadSubtasks()
        {
            string query = "SELECT SubTaskID, Title, IsDone FROM SubTasks WHERE TaskID = @taskId";
            try
            {
                db.OpenConnection();
                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@taskId", _mainTaskId);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        guna2DataGridView1.Columns.Clear();
                        guna2DataGridView1.AutoGenerateColumns = false;

                        guna2DataGridView1.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
                        guna2DataGridView1.RowsDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                        guna2DataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(26, 53, 122);
                        guna2DataGridView1.RowsDefaultCellStyle.ForeColor = Color.White;

                        guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRowNumber", HeaderText = "#", Width = 50 });
                        guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubTaskID", DataPropertyName = "SubTaskID", Visible = false });
                        guna2DataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTitle", HeaderText = "Subtask Name", DataPropertyName = "Title", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                        guna2DataGridView1.Columns.Add(new DataGridViewCheckBoxColumn { Name = "colIsCompleted", HeaderText = "Done", DataPropertyName = "IsDone", Width = 70 });

                        DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn { Name = "colDelete", HeaderText = "Delete", Text = "⛔", UseColumnTextForButtonValue = true, Width = 70 };
                        colDelete.DefaultCellStyle.ForeColor = Color.Red;
                        guna2DataGridView1.Columns.Add(colDelete);

                        guna2DataGridView1.DataSource = table;

                        for (int i = 0; i < guna2DataGridView1.Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(guna2DataGridView1.Rows[i].Cells["colIsCompleted"].Value))
                            {
                                guna2DataGridView1.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
                                guna2DataGridView1.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Strikeout | FontStyle.Bold);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading: " + ex.Message); }
            finally { db.CloseConnection(); }
        }

        private void guna2DataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex >= 0)
                guna2DataGridView1.Rows[e.RowIndex].Cells["colRowNumber"].Value = (e.RowIndex + 1).ToString();
        }

        private void SubtasksForm_Load(object sender, EventArgs e) => LoadSubtasks();

        private void btnAddSubtask_Click(object sender, EventArgs e)
        {
            string title = txtSubtaskTitle.Text.Trim();
            if (string.IsNullOrEmpty(title)) return;

            string query = "INSERT INTO SubTasks (TaskID, Title, IsDone) VALUES (@taskId, @title, false)";
            try
            {
                db.OpenConnection();
                using (MySqlCommand cmd = new MySqlCommand(query, db.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@taskId", _mainTaskId);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.ExecuteNonQuery();
                }
                txtSubtaskTitle.Clear();
                LoadSubtasks();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            finally { db.CloseConnection(); }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "colIsCompleted")
            {
                int subTaskId = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["colSubTaskID"].Value);
                bool newStatus = !Convert.ToBoolean(guna2DataGridView1.Rows[e.RowIndex].Cells["colIsCompleted"].Value);

                try
                {
                    db.OpenConnection();
                    new MySqlCommand($"UPDATE SubTasks SET IsDone = {newStatus} WHERE SubTaskID = {subTaskId}", db.GetConnection()).ExecuteNonQuery();

                    object count = new MySqlCommand($"SELECT COUNT(*) FROM SubTasks WHERE TaskID = {_mainTaskId} AND IsDone = 0", db.GetConnection()).ExecuteScalar();
                    if (Convert.ToInt32(count) == 0)
                    {
                        new MySqlCommand($"UPDATE Tasks SET Status = 'Done' WHERE TaskID = {_mainTaskId}", db.GetConnection()).ExecuteNonQuery();
                        MessageBox.Show("All subtasks done! Main task completed.");
                        this.Close();
                        return;
                    }
                    LoadSubtasks();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally { db.CloseConnection(); }
            }

            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "colDelete")
            {
                int subTaskId = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["colSubTaskID"].Value);
                if (MessageBox.Show("Delete this subtask?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        db.OpenConnection();
                        new MySqlCommand($"DELETE FROM SubTasks WHERE SubTaskID = {subTaskId}", db.GetConnection()).ExecuteNonQuery();
                        LoadSubtasks();
                    }
                    finally { db.CloseConnection(); }
                }
            }
        }

        private void btnAddSubtask_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}