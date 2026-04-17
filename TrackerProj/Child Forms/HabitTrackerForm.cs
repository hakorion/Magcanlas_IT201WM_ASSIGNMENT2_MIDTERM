using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrackerProj.Child_Forms
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            AddHabit();
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            MarkDone();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveHabit();
        }

        private void AddHabit()
        {
            try
            {
                string habit = txtHabitName.Text.Trim();

                if (string.IsNullOrEmpty(habit))
                {
                    MessageBox.Show(
                        "Habit name cannot be empty.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtHabitName.Focus();
                    return;
                }

                lstPending.Items.Add(habit);
                txtHabitName.Clear();
                txtHabitName.Focus();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarkDone()
        {
            try
            {
                if (lstPending.SelectedIndex < 0)
                {
                    MessageBox.Show(
                        "Please select a habit from the Pending list to mark as done.",
                        "No Selection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string habitName = lstPending.SelectedItem.ToString();
                string entry = string.Format("{0}  (done at {1})",
                    habitName, DateTime.Now.ToString("hh:mm tt"));

                lstCompleted.Items.Insert(0, entry);
                lstPending.Items.RemoveAt(lstPending.SelectedIndex);
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveHabit()
        {
            if (lstPending.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a pending habit to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            lstPending.Items.RemoveAt(lstPending.SelectedIndex);
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            lblSummary.Text = string.Format(
                "{0} pending  |  {1} completed",
                lstPending.Items.Count,
                lstCompleted.Items.Count);
        }
    }
}
