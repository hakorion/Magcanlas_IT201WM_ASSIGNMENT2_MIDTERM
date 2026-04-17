using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrackerProj.Child_Forms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            lblDescription.Text =
                "A multi-tool MDI application for managing daily tasks, tracking habits,\r\n" +
                "writing journal entries, and running timed focus sessions.";

            AddInfoRow(grpInfo, "System:", "Productivity & Habit Tracker MDI System", 20);
            AddInfoRow(grpInfo, "Framework:", "C# Windows Forms (.NET Framework 4.7.2)", 68);
            AddInfoRow(grpInfo, "Developer:", "Bernard Isaac Mendoza", 92);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddInfoRow(GroupBox parent, string labelText, string valueText, int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new System.Drawing.Point(10, y);
            lbl.Size = new System.Drawing.Size(80, 18);
            lbl.Font = new System.Drawing.Font(this.Font, System.Drawing.FontStyle.Bold);
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            Label val = new Label();
            val.Text = valueText;
            val.Location = new System.Drawing.Point(92, y);
            val.Size = new System.Drawing.Size(278, 18);
            val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            parent.Controls.Add(lbl);
            parent.Controls.Add(val);
        }
    }
}
