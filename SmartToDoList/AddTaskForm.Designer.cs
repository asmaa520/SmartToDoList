namespace SmartToDoList
{
    partial class AddTaskForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label1 = new Label();
            txtTitle = new Guna.UI2.WinForms.Guna2TextBox();
            txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            dtpDueDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            btnSave = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(2, 26, 84);
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(250, 41);
            label1.TabIndex = 0;
            label1.Text = "Create New Task";
            // 
            // txtTitle
            // 
            txtTitle.BorderColor = Color.WhiteSmoke;
            txtTitle.BorderRadius = 10;
            txtTitle.CustomizableEdges = customizableEdges1;
            txtTitle.DefaultText = "";
            txtTitle.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtTitle.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtTitle.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtTitle.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtTitle.FillColor = Color.WhiteSmoke;
            txtTitle.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitle.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtTitle.Location = new Point(35, 90);
            txtTitle.Margin = new Padding(3, 5, 3, 5);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter task title..";
            txtTitle.SelectedText = "";
            txtTitle.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtTitle.Size = new Size(370, 40);
            txtTitle.TabIndex = 1;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // txtDescription
            // 
            txtDescription.BorderColor = Color.WhiteSmoke;
            txtDescription.BorderRadius = 15;
            txtDescription.CustomizableEdges = customizableEdges3;
            txtDescription.DefaultText = "";
            txtDescription.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtDescription.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtDescription.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtDescription.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtDescription.FillColor = Color.WhiteSmoke;
            txtDescription.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtDescription.Location = new Point(35, 150);
            txtDescription.Margin = new Padding(3, 5, 3, 5);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter task description..";
            txtDescription.SelectedText = "";
            txtDescription.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtDescription.Size = new Size(370, 120);
            txtDescription.TabIndex = 2;
            // 
            // dtpDueDate
            // 
            dtpDueDate.BorderRadius = 10;
            dtpDueDate.Checked = true;
            dtpDueDate.CustomizableEdges = customizableEdges5;
            dtpDueDate.FillColor = Color.FromArgb(2, 26, 84);
            dtpDueDate.Font = new Font("Segoe UI", 9F);
            dtpDueDate.ForeColor = Color.White;
            dtpDueDate.Format = DateTimePickerFormat.Long;
            dtpDueDate.Location = new Point(35, 290);
            dtpDueDate.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpDueDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.ShadowDecoration.CustomizableEdges = customizableEdges6;
            dtpDueDate.Size = new Size(370, 40);
            dtpDueDate.TabIndex = 3;
            dtpDueDate.Value = new DateTime(2026, 5, 21, 16, 1, 6, 310);
            // 
            // btnSave
            // 
            btnSave.BorderRadius = 15;
            btnSave.CustomizableEdges = customizableEdges7;
            btnSave.DisabledState.BorderColor = Color.DarkGray;
            btnSave.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSave.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSave.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSave.FillColor = Color.FromArgb(255, 133, 187);
            btnSave.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(35, 360);
            btnSave.Name = "btnSave";
            btnSave.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnSave.Size = new Size(370, 45);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save Task";
            btnSave.Click += btnSave_Click;
            // 
            // AddTaskForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(432, 453);
            Controls.Add(btnSave);
            Controls.Add(dtpDueDate);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Location = new Point(35, 90);
            MaximizeBox = false;
            Name = "AddTaskForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Task";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDueDate;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}