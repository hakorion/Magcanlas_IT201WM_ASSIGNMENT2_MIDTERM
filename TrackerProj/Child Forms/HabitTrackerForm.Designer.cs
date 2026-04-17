namespace TrackerProj.Child_Forms
{
    partial class HabitTrackerForm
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
            grpInput = new GroupBox();
            btnRemove = new Button();
            btnMarkDone = new Button();
            btnAddHabit = new Button();
            txtHabitName = new TextBox();
            lblHabitName = new Label();
            lblSummary = new Label();
            grpCompleted = new GroupBox();
            lstCompleted = new ListBox();
            grpPending = new GroupBox();
            lstPending = new ListBox();
            grpInput.SuspendLayout();
            grpCompleted.SuspendLayout();
            grpPending.SuspendLayout();
            SuspendLayout();
            // 
            // grpInput
            // 
            grpInput.Controls.Add(btnRemove);
            grpInput.Controls.Add(btnMarkDone);
            grpInput.Controls.Add(btnAddHabit);
            grpInput.Controls.Add(txtHabitName);
            grpInput.Controls.Add(lblHabitName);
            grpInput.Location = new Point(12, 345);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(392, 105);
            grpInput.TabIndex = 7;
            grpInput.TabStop = false;
            grpInput.Text = "Add Habit";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(254, 68);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(80, 24);
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnMarkDone
            // 
            btnMarkDone.Location = new Point(148, 68);
            btnMarkDone.Name = "btnMarkDone";
            btnMarkDone.Size = new Size(100, 24);
            btnMarkDone.TabIndex = 8;
            btnMarkDone.Text = "Mark as Done";
            btnMarkDone.UseVisualStyleBackColor = true;
            btnMarkDone.Click += btnMarkDone_Click;
            // 
            // btnAddHabit
            // 
            btnAddHabit.Location = new Point(52, 68);
            btnAddHabit.Name = "btnAddHabit";
            btnAddHabit.Size = new Size(90, 24);
            btnAddHabit.TabIndex = 2;
            btnAddHabit.Text = "Add Habit";
            btnAddHabit.UseVisualStyleBackColor = true;
            btnAddHabit.Click += btnAddHabit_Click;
            // 
            // txtHabitName
            // 
            txtHabitName.Location = new Point(86, 29);
            txtHabitName.Name = "txtHabitName";
            txtHabitName.Size = new Size(300, 23);
            txtHabitName.TabIndex = 1;
            // 
            // lblHabitName
            // 
            lblHabitName.AutoSize = true;
            lblHabitName.Location = new Point(6, 32);
            lblHabitName.Name = "lblHabitName";
            lblHabitName.Size = new Size(74, 15);
            lblHabitName.TabIndex = 0;
            lblHabitName.Text = "Habit Name:";
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(263, 327);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(135, 15);
            lblSummary.TabIndex = 6;
            lblSummary.Text = "0 pending | 0 completed";
            // 
            // grpCompleted
            // 
            grpCompleted.Controls.Add(lstCompleted);
            grpCompleted.Location = new Point(12, 12);
            grpCompleted.Name = "grpCompleted";
            grpCompleted.Size = new Size(392, 153);
            grpCompleted.TabIndex = 5;
            grpCompleted.TabStop = false;
            grpCompleted.Text = "Completed Habits";
            // 
            // lstCompleted
            // 
            lstCompleted.FormattingEnabled = true;
            lstCompleted.Location = new Point(6, 22);
            lstCompleted.Name = "lstCompleted";
            lstCompleted.Size = new Size(380, 124);
            lstCompleted.TabIndex = 0;
            // 
            // grpPending
            // 
            grpPending.Controls.Add(lstPending);
            grpPending.Location = new Point(12, 171);
            grpPending.Name = "grpPending";
            grpPending.Size = new Size(392, 153);
            grpPending.TabIndex = 4;
            grpPending.TabStop = false;
            grpPending.Text = "Pending Habits";
            // 
            // lstPending
            // 
            lstPending.FormattingEnabled = true;
            lstPending.Location = new Point(6, 22);
            lstPending.Name = "lstPending";
            lstPending.Size = new Size(380, 124);
            lstPending.TabIndex = 0;
            // 
            // HabitTrackerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 457);
            Controls.Add(grpInput);
            Controls.Add(lblSummary);
            Controls.Add(grpCompleted);
            Controls.Add(grpPending);
            Name = "HabitTrackerForm";
            Text = "HabitTrackerForm";
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpCompleted.ResumeLayout(false);
            grpPending.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpInput;
        private Label lblSummary;
        private GroupBox grpCompleted;
        private ListBox lstCompleted;
        private GroupBox grpPending;
        private ListBox lstPending;
        private Label lblHabitName;
        private Button btnRemove;
        private Button btnMarkDone;
        private Button btnAddHabit;
        private TextBox txtHabitName;
    }
}