using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TrackerProj.Child_Forms
{
    public partial class FocusTimerForm : Form
    {
        private int totalSeconds;
        private int remainingSeconds;

        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            StartTimer();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopTimer();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetTimer();
        }

        private void StartTimer()
        {
            try
            {
                string input = txtMinutes.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show(
                        "Please enter the number of minutes.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMinutes.Focus();
                    return;
                }

                int minutes;
                if (!int.TryParse(input, out minutes))
                {
                    MessageBox.Show(
                        "Minutes must be a whole number (e.g. 25).",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMinutes.Focus();
                    txtMinutes.SelectAll();
                    return;
                }

                if (minutes < 1 || minutes > 120)
                {
                    MessageBox.Show(
                        "Minutes must be between 1 and 120.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtMinutes.Focus();
                    txtMinutes.SelectAll();
                    return;
                }

                totalSeconds = minutes * 60;
                remainingSeconds = totalSeconds;

                progressBar.Maximum = totalSeconds;
                progressBar.Value = 0;

                UpdateDisplay();
                countdownTimer.Start();

                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "Timer running...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting timer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopTimer()
        {
            countdownTimer.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "Paused. Press Start to continue, or Reset to cancel.";
        }

        private void ResetTimer()
        {
            countdownTimer.Stop();
            remainingSeconds = 0;
            totalSeconds = 0;
            progressBar.Value = 0;
            lblDisplay.Text = "00:00";
            lblStatus.Text = "Ready. Set minutes and press Start.";
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtMinutes.Text = "25";
        }

        private void OnTick(object sender, EventArgs e)
        {
            try
            {
                if (remainingSeconds <= 0)
                {
                    countdownTimer.Stop();
                    lblDisplay.Text = "00:00";
                    lblStatus.Text = "Session complete!";
                    progressBar.Value = progressBar.Maximum;
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;

                    MessageBox.Show(
                        "Focus session complete!\nTake a short break.",
                        "Time's Up!",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                remainingSeconds--;
                UpdateDisplay();

                int elapsed = totalSeconds - remainingSeconds;
                if (elapsed <= progressBar.Maximum)
                    progressBar.Value = elapsed;
            }
            catch (Exception ex)
            {
                countdownTimer.Stop();
                MessageBox.Show("Timer error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDisplay()
        {
            int m = remainingSeconds / 60;
            int s = remainingSeconds % 60;
            lblDisplay.Text = string.Format("{0:D2}:{1:D2}", m, s);
        }
    }
}

