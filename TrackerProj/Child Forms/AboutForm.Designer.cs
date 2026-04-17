namespace TrackerProj.Child_Forms
{
    partial class AboutForm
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
            lblAppName = new Label();
            lblVersion = new Label();
            grpInfo = new GroupBox();
            lblDescription = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.Location = new Point(12, 9);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(310, 20);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Productivity and Habit Tracker MDI System";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(328, 13);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(72, 15);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "Version 1.0.0";
            // 
            // grpInfo
            // 
            grpInfo.Location = new Point(12, 105);
            grpInfo.Name = "grpInfo";
            grpInfo.Size = new Size(388, 126);
            grpInfo.TabIndex = 2;
            grpInfo.TabStop = false;
            grpInfo.Text = "System Information";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 48);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(32, 15);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "label";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(325, 240);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(411, 275);
            Controls.Add(btnClose);
            Controls.Add(lblDescription);
            Controls.Add(grpInfo);
            Controls.Add(lblVersion);
            Controls.Add(lblAppName);
            Name = "AboutForm";
            Text = "AboutForm";
            Load += AboutForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppName;
        private Label lblVersion;
        private GroupBox grpInfo;
        private Label lblDescription;
        private Button btnClose;
    }
}