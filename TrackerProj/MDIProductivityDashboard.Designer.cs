namespace TrackerProj
{
    partial class MDIProductivityDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDIProductivityDashboard));
            menuStrip1 = new MenuStrip();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            dailyPlannerToolStripMenuItem = new ToolStripMenuItem();
            habitTrackerToolStripMenuItem = new ToolStripMenuItem();
            notesToolStripMenuItem = new ToolStripMenuItem();
            focusTimerToolStripMenuItem = new ToolStripMenuItem();
            windowsToolStripMenuItem = new ToolStripMenuItem();
            cascadeToolStripMenuItem = new ToolStripMenuItem();
            tileHorizontalToolStripMenuItem = new ToolStripMenuItem();
            tileVerticalToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolStrip = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            toolStripSeparator1 = new ToolStripSeparator();
            btnToolPlanner = new ToolStripButton();
            btnToolHabit = new ToolStripButton();
            btnToolNotes = new ToolStripButton();
            btnToolTimer = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnToolAbout = new ToolStripButton();
            menuStrip1.SuspendLayout();
            toolStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { dashboardToolStripMenuItem, windowsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dailyPlannerToolStripMenuItem, habitTrackerToolStripMenuItem, notesToolStripMenuItem, focusTimerToolStripMenuItem });
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new Size(76, 20);
            dashboardToolStripMenuItem.Text = "Dashboard";
            // 
            // dailyPlannerToolStripMenuItem
            // 
            dailyPlannerToolStripMenuItem.Name = "dailyPlannerToolStripMenuItem";
            dailyPlannerToolStripMenuItem.Size = new Size(143, 22);
            dailyPlannerToolStripMenuItem.Text = "Daily Planner";
            dailyPlannerToolStripMenuItem.Click += dailyPlannerToolStripMenuItem_Click;
            // 
            // habitTrackerToolStripMenuItem
            // 
            habitTrackerToolStripMenuItem.Name = "habitTrackerToolStripMenuItem";
            habitTrackerToolStripMenuItem.Size = new Size(143, 22);
            habitTrackerToolStripMenuItem.Text = "Habit Tracker";
            habitTrackerToolStripMenuItem.Click += habitTrackerToolStripMenuItem_Click;
            // 
            // notesToolStripMenuItem
            // 
            notesToolStripMenuItem.Name = "notesToolStripMenuItem";
            notesToolStripMenuItem.Size = new Size(143, 22);
            notesToolStripMenuItem.Text = "Notes";
            notesToolStripMenuItem.Click += notesToolStripMenuItem_Click;
            // 
            // focusTimerToolStripMenuItem
            // 
            focusTimerToolStripMenuItem.Name = "focusTimerToolStripMenuItem";
            focusTimerToolStripMenuItem.Size = new Size(143, 22);
            focusTimerToolStripMenuItem.Text = "Focus Timer";
            focusTimerToolStripMenuItem.Click += focusTimerToolStripMenuItem_Click;
            // 
            // windowsToolStripMenuItem
            // 
            windowsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cascadeToolStripMenuItem, tileHorizontalToolStripMenuItem, tileVerticalToolStripMenuItem });
            windowsToolStripMenuItem.Name = "windowsToolStripMenuItem";
            windowsToolStripMenuItem.Size = new Size(68, 20);
            windowsToolStripMenuItem.Text = "Windows";
            // 
            // cascadeToolStripMenuItem
            // 
            cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            cascadeToolStripMenuItem.Size = new Size(150, 22);
            cascadeToolStripMenuItem.Text = "Cascade";
            cascadeToolStripMenuItem.Click += cascadeToolStripMenuItem_Click;
            // 
            // tileHorizontalToolStripMenuItem
            // 
            tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            tileHorizontalToolStripMenuItem.Size = new Size(150, 22);
            tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            tileHorizontalToolStripMenuItem.Click += tileHorizontalToolStripMenuItem_Click;
            // 
            // tileVerticalToolStripMenuItem
            // 
            tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            tileVerticalToolStripMenuItem.Size = new Size(150, 22);
            tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            tileVerticalToolStripMenuItem.Click += tileVerticalToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // toolStrip
            // 
            toolStrip.Items.AddRange(new ToolStripItem[] { toolStripLabel1, toolStripSeparator1, btnToolPlanner, btnToolHabit, btnToolNotes, btnToolTimer, toolStripSeparator2, btnToolAbout });
            toolStrip.Location = new Point(0, 24);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(800, 25);
            toolStrip.TabIndex = 2;
            toolStrip.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(65, 22);
            toolStripLabel1.Text = "Quick Nav:";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // btnToolPlanner
            // 
            btnToolPlanner.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnToolPlanner.Image = (Image)resources.GetObject("btnToolPlanner.Image");
            btnToolPlanner.ImageTransparentColor = Color.Magenta;
            btnToolPlanner.Name = "btnToolPlanner";
            btnToolPlanner.Size = new Size(80, 22);
            btnToolPlanner.Text = "Daily Planner";
            btnToolPlanner.Click += btnToolPlanner_Click;
            // 
            // btnToolHabit
            // 
            btnToolHabit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnToolHabit.Image = (Image)resources.GetObject("btnToolHabit.Image");
            btnToolHabit.ImageTransparentColor = Color.Magenta;
            btnToolHabit.Name = "btnToolHabit";
            btnToolHabit.Size = new Size(80, 22);
            btnToolHabit.Text = "Habit Tracker";
            btnToolHabit.Click += btnToolHabit_Click;
            // 
            // btnToolNotes
            // 
            btnToolNotes.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnToolNotes.Image = (Image)resources.GetObject("btnToolNotes.Image");
            btnToolNotes.ImageTransparentColor = Color.Magenta;
            btnToolNotes.Name = "btnToolNotes";
            btnToolNotes.Size = new Size(42, 22);
            btnToolNotes.Text = "Notes";
            btnToolNotes.Click += btnToolNotes_Click;
            // 
            // btnToolTimer
            // 
            btnToolTimer.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnToolTimer.Image = (Image)resources.GetObject("btnToolTimer.Image");
            btnToolTimer.ImageTransparentColor = Color.Magenta;
            btnToolTimer.Name = "btnToolTimer";
            btnToolTimer.Size = new Size(75, 22);
            btnToolTimer.Text = "Focus Timer";
            btnToolTimer.Click += btnToolTimer_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // btnToolAbout
            // 
            btnToolAbout.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnToolAbout.Image = (Image)resources.GetObject("btnToolAbout.Image");
            btnToolAbout.ImageTransparentColor = Color.Magenta;
            btnToolAbout.Name = "btnToolAbout";
            btnToolAbout.Size = new Size(44, 22);
            btnToolAbout.Text = "About";
            btnToolAbout.Click += btnToolAbout_Click;
            // 
            // MDIProductivityDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MDIProductivityDashboard";
            Text = "Dashboard";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem dashboardToolStripMenuItem;
        private ToolStripMenuItem windowsToolStripMenuItem;
        private ToolStripMenuItem cascadeToolStripMenuItem;
        private ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private ToolStripMenuItem tileVerticalToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem dailyPlannerToolStripMenuItem;
        private ToolStripMenuItem habitTrackerToolStripMenuItem;
        private ToolStripMenuItem notesToolStripMenuItem;
        private ToolStripMenuItem focusTimerToolStripMenuItem;
        private ToolStrip toolStrip;
        private ToolStripLabel toolStripLabel1;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnToolPlanner;
        private ToolStripButton btnToolHabit;
        private ToolStripButton btnToolNotes;
        private ToolStripButton btnToolTimer;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnToolAbout;
    }
}