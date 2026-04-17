namespace TrackerProj.Child_Forms
{
    partial class DailyPlannerForm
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
            lstTasks = new ListBox();
            grpList = new GroupBox();
            lblCount = new Label();
            grpInput = new GroupBox();
            btnRemoveSelected = new Button();
            btnClear = new Button();
            btnAddTask = new Button();
            cboPriority = new ComboBox();
            lblPriority = new Label();
            txtTaskName = new TextBox();
            lblTaskName = new Label();
            grpList.SuspendLayout();
            grpInput.SuspendLayout();
            SuspendLayout();
            // 
            // lstTasks
            // 
            lstTasks.FormattingEnabled = true;
            lstTasks.Location = new Point(6, 22);
            lstTasks.Name = "lstTasks";
            lstTasks.Size = new Size(281, 139);
            lstTasks.TabIndex = 0;
            // 
            // grpList
            // 
            grpList.Controls.Add(lblCount);
            grpList.Controls.Add(lstTasks);
            grpList.Location = new Point(12, 12);
            grpList.Name = "grpList";
            grpList.Size = new Size(360, 168);
            grpList.TabIndex = 1;
            grpList.TabStop = false;
            grpList.Text = "Task List";
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Bottom;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(298, 81);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(50, 15);
            lblCount.TabIndex = 1;
            lblCount.Text = "0 task(s)";
            // 
            // grpInput
            // 
            grpInput.Controls.Add(btnRemoveSelected);
            grpInput.Controls.Add(btnClear);
            grpInput.Controls.Add(btnAddTask);
            grpInput.Controls.Add(cboPriority);
            grpInput.Controls.Add(lblPriority);
            grpInput.Controls.Add(txtTaskName);
            grpInput.Controls.Add(lblTaskName);
            grpInput.Location = new Point(12, 186);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(360, 131);
            grpInput.TabIndex = 2;
            grpInput.TabStop = false;
            grpInput.Text = "Add New Task";
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(273, 98);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(75, 23);
            btnRemoveSelected.TabIndex = 6;
            btnRemoveSelected.Text = "Remove";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(192, 98);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear All";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAddTask
            // 
            btnAddTask.Location = new Point(111, 98);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(75, 23);
            btnAddTask.TabIndex = 4;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // cboPriority
            // 
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.FormattingEnabled = true;
            cboPriority.Items.AddRange(new object[] { "High", "Medium", "Low" });
            cboPriority.Location = new Point(79, 56);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(145, 23);
            cboPriority.TabIndex = 3;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(6, 59);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(48, 15);
            lblPriority.TabIndex = 2;
            lblPriority.Text = "Priority:";
            // 
            // txtTaskName
            // 
            txtTaskName.Location = new Point(79, 27);
            txtTaskName.Name = "txtTaskName";
            txtTaskName.Size = new Size(269, 23);
            txtTaskName.TabIndex = 1;
            // 
            // lblTaskName
            // 
            lblTaskName.AutoSize = true;
            lblTaskName.Location = new Point(6, 30);
            lblTaskName.Name = "lblTaskName";
            lblTaskName.Size = new Size(67, 15);
            lblTaskName.TabIndex = 0;
            lblTaskName.Text = "Task Name:";
            // 
            // DailyPlannerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 329);
            Controls.Add(grpInput);
            Controls.Add(grpList);
            Name = "DailyPlannerForm";
            Text = "DailyPlannerForm";
            grpList.ResumeLayout(false);
            grpList.PerformLayout();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstTasks;
        private GroupBox grpList;
        private Label lblCount;
        private GroupBox grpInput;
        private Button btnRemoveSelected;
        private Button btnClear;
        private Button btnAddTask;
        private ComboBox cboPriority;
        private Label lblPriority;
        private TextBox txtTaskName;
        private Label lblTaskName;
    }
}