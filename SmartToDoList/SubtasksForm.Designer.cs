namespace SmartToDoList
{
    partial class SubtasksForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTaskTitle = new Label();
            txtSubtaskTitle = new Guna.UI2.WinForms.Guna2TextBox();
            btnAddSubtask = new Guna.UI2.WinForms.Guna2Button();
            guna2DataGridView1 = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)guna2DataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTaskTitle
            // 
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTaskTitle.ForeColor = Color.White;
            lblTaskTitle.Location = new Point(25, 25);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Size = new Size(161, 31);
            lblTaskTitle.TabIndex = 0;
            lblTaskTitle.Text = "Task Subtasks";
            // 
            // txtSubtaskTitle
            // 
            txtSubtaskTitle.BorderColor = Color.FromArgb(163, 177, 204);
            txtSubtaskTitle.BorderRadius = 6;
            txtSubtaskTitle.CustomizableEdges = customizableEdges1;
            txtSubtaskTitle.DefaultText = "";
            txtSubtaskTitle.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSubtaskTitle.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSubtaskTitle.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSubtaskTitle.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSubtaskTitle.FocusedState.BorderColor = Color.FromArgb(255, 133, 187);
            txtSubtaskTitle.Font = new Font("Segoe UI", 9F);
            txtSubtaskTitle.ForeColor = Color.FromArgb(2, 26, 84);
            txtSubtaskTitle.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSubtaskTitle.Location = new Point(25, 80);
            txtSubtaskTitle.Margin = new Padding(3, 4, 3, 4);
            txtSubtaskTitle.Name = "txtSubtaskTitle";
            txtSubtaskTitle.PlaceholderText = "Enter subtask title.";
            txtSubtaskTitle.SelectedText = "";
            txtSubtaskTitle.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSubtaskTitle.Size = new Size(350, 38);
            txtSubtaskTitle.TabIndex = 1;
            // 
            // btnAddSubtask
            // 
            btnAddSubtask.BorderRadius = 6;
            btnAddSubtask.CustomizableEdges = customizableEdges3;
            btnAddSubtask.DisabledState.BorderColor = Color.DarkGray;
            btnAddSubtask.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAddSubtask.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAddSubtask.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAddSubtask.FillColor = Color.FromArgb(255, 133, 187);
            btnAddSubtask.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSubtask.ForeColor = Color.White;
            btnAddSubtask.Location = new Point(385, 80);
            btnAddSubtask.Name = "btnAddSubtask";
            btnAddSubtask.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAddSubtask.Size = new Size(130, 38);
            btnAddSubtask.TabIndex = 2;
            btnAddSubtask.Text = "Add";
            btnAddSubtask.Click += btnAddSubtask_Click_1;
            // 
            // guna2DataGridView1
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(34, 65, 147);
            guna2DataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            guna2DataGridView1.BackgroundColor = Color.FromArgb(17, 45, 114);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(2, 26, 84);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            guna2DataGridView1.ColumnHeadersHeight = 4;
            guna2DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            guna2DataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            guna2DataGridView1.GridColor = Color.FromArgb(31, 62, 138);
            guna2DataGridView1.Location = new Point(25, 145);
            guna2DataGridView1.Name = "guna2DataGridView1";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(26, 53, 122);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 133, 187);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(2, 26, 84);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            guna2DataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.RowHeadersWidth = 51;
            guna2DataGridView1.RowTemplate.Height = 38;
            guna2DataGridView1.Size = new Size(490, 380);
            guna2DataGridView1.TabIndex = 3;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.Font = null;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.BackColor = Color.FromArgb(17, 45, 114);
            guna2DataGridView1.ThemeStyle.GridColor = Color.FromArgb(31, 62, 138);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(2, 26, 84);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2DataGridView1.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            guna2DataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Height = 4;
            guna2DataGridView1.ThemeStyle.ReadOnly = false;
            guna2DataGridView1.ThemeStyle.RowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            guna2DataGridView1.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            guna2DataGridView1.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            guna2DataGridView1.ThemeStyle.RowsStyle.Height = 38;
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            guna2DataGridView1.CellContentClick += guna2DataGridView1_CellContentClick_1;
            // 
            // SubtasksForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(2, 26, 84);
            ClientSize = new Size(532, 553);
            Controls.Add(guna2DataGridView1);
            Controls.Add(btnAddSubtask);
            Controls.Add(txtSubtaskTitle);
            Controls.Add(lblTaskTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SubtasksForm";
            Padding = new Padding(20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SubtasksForm";
            ((System.ComponentModel.ISupportInitialize)guna2DataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTaskTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtSubtaskTitle;
        private Guna.UI2.WinForms.Guna2Button btnAddSubtask;
        private Guna.UI2.WinForms.Guna2DataGridView guna2DataGridView1;
    }
}