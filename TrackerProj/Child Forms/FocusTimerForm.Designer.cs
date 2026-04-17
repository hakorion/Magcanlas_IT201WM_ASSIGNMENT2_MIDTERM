namespace TrackerProj.Child_Forms
{
    partial class FocusTimerForm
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
            components = new System.ComponentModel.Container();
            lblDisplay = new Label();
            lblStatus = new Label();
            progressBar = new ProgressBar();
            grpInput = new GroupBox();
            lblHint = new Label();
            txtMinutes = new TextBox();
            lblMinutes = new Label();
            btnStart = new Button();
            btnStop = new Button();
            btnReset = new Button();
            countdownTimer = new System.Windows.Forms.Timer(components);
            grpInput.SuspendLayout();
            SuspendLayout();
            // 
            // lblDisplay
            // 
            lblDisplay.AutoSize = true;
            lblDisplay.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDisplay.Location = new Point(84, 9);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(202, 86);
            lblDisplay.TabIndex = 0;
            lblDisplay.Text = "00:00";
            lblDisplay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 124);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(190, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Ready. Set minutes and press Start.";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 98);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(344, 23);
            progressBar.TabIndex = 2;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(lblHint);
            grpInput.Controls.Add(txtMinutes);
            grpInput.Controls.Add(lblMinutes);
            grpInput.Location = new Point(12, 159);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(263, 90);
            grpInput.TabIndex = 3;
            grpInput.TabStop = false;
            grpInput.Text = "Set Timer";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Location = new Point(135, 65);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(122, 15);
            lblHint.TabIndex = 2;
            lblHint.Text = "(Enter whole number)";
            // 
            // txtMinutes
            // 
            txtMinutes.Location = new Point(105, 28);
            txtMinutes.Name = "txtMinutes";
            txtMinutes.Size = new Size(152, 23);
            txtMinutes.TabIndex = 1;
            txtMinutes.Text = "25";
            // 
            // lblMinutes
            // 
            lblMinutes.AutoSize = true;
            lblMinutes.Location = new Point(6, 31);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(93, 15);
            lblMinutes.TabIndex = 0;
            lblMinutes.Text = "Minutes (1-120):";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(281, 168);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(281, 197);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(281, 224);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // countdownTimer
            // 
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += OnTick;
            // 
            // FocusTimerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 272);
            Controls.Add(btnReset);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(grpInput);
            Controls.Add(progressBar);
            Controls.Add(lblStatus);
            Controls.Add(lblDisplay);
            Name = "FocusTimerForm";
            Text = "FocusTimerForm";
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDisplay;
        private Label lblStatus;
        private ProgressBar progressBar;
        private GroupBox grpInput;
        private Label lblHint;
        private TextBox txtMinutes;
        private Label lblMinutes;
        private Button btnStart;
        private Button btnStop;
        private Button btnReset;
        private System.Windows.Forms.Timer countdownTimer;
    }
}