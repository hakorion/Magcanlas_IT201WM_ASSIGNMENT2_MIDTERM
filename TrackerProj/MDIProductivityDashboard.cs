using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrackerProj.Child_Forms;

namespace TrackerProj
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<DailyPlannerForm>();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<HabitTrackerForm>();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<NotesForm>();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<FocusTimerForm>();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<AboutForm>();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void btnToolPlanner_Click(object sender, EventArgs e)
        {
            OpenChild<DailyPlannerForm>();
        }

        private void btnToolHabit_Click(object sender, EventArgs e)
        {
            OpenChild<HabitTrackerForm>();
        }

        private void btnToolNotes_Click(object sender, EventArgs e)
        {
            OpenChild<NotesForm>();
        }

        private void btnToolTimer_Click(object sender, EventArgs e)
        {
            OpenChild<FocusTimerForm>();
        }

        private void btnToolAbout_Click(object sender, EventArgs e)
        {
            OpenChild<AboutForm>();
        }

        private void OpenChild<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }
            T form = new T();
            form.MdiParent = this;
            form.Show();
        }
    }
}
