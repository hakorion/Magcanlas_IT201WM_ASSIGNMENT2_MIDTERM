using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrackerProj.Child_Forms
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            AddTask();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            RemoveSelected();
        }

        private void AddTask()
        {
            try
            {
                string taskName = txtTaskName.Text.Trim();

                if (string.IsNullOrEmpty(taskName))
                {
                    MessageBox.Show(
                        "Task name cannot be empty.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtTaskName.Focus();
                    return;
                }

                string priority = cboPriority.SelectedItem != null ? cboPriority.SelectedItem.ToString() : "Medium";

                string entry = string.Format("[{0}] {1}  (added {2})",
                    priority, taskName, DateTime.Now.ToString("hh:mm tt"));

                lstTasks.Items.Insert(0, entry);
                txtTaskName.Clear();
                txtTaskName.Focus();
                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearAll()
        {
            if (lstTasks.Items.Count == 0) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all tasks?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lstTasks.Items.Clear();
                UpdateCount();
            }
        }

        private void RemoveSelected()
        {
            if (lstTasks.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a task to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            lstTasks.Items.RemoveAt(lstTasks.SelectedIndex);
            UpdateCount();
        }

        private void UpdateCount()
        {
            lblCount.Text = lstTasks.Items.Count + " task(s)";
        }
    }
}
