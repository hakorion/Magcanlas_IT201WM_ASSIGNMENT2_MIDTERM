namespace TrackerProj.Child_Forms
{
    partial class NotesForm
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            btnSaveNote = new Button();
            btnNew = new Button();
            btnClear = new Button();
            rtbNotes = new RichTextBox();
            lblCharCount = new Label();
            grpSaved = new GroupBox();
            lstSavedNotes = new ListBox();
            grpInput.SuspendLayout();
            grpSaved.SuspendLayout();
            SuspendLayout();
            // 
            // grpInput
            // 
            grpInput.Controls.Add(btnClear);
            grpInput.Controls.Add(btnNew);
            grpInput.Controls.Add(btnSaveNote);
            grpInput.Controls.Add(txtTitle);
            grpInput.Controls.Add(lblTitle);
            grpInput.Location = new Point(198, 12);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(590, 58);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "Note";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(6, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(32, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(44, 25);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(313, 23);
            txtTitle.TabIndex = 1;
            // 
            // btnSaveNote
            // 
            btnSaveNote.Location = new Point(387, 24);
            btnSaveNote.Name = "btnSaveNote";
            btnSaveNote.Size = new Size(85, 24);
            btnSaveNote.TabIndex = 2;
            btnSaveNote.Text = "Save Note";
            btnSaveNote.UseVisualStyleBackColor = true;
            btnSaveNote.Click += btnSaveNote_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(478, 24);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(50, 24);
            btnNew.TabIndex = 3;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(534, 23);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(50, 24);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // rtbNotes
            // 
            rtbNotes.Location = new Point(198, 76);
            rtbNotes.Name = "rtbNotes";
            rtbNotes.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbNotes.Size = new Size(590, 206);
            rtbNotes.TabIndex = 1;
            rtbNotes.Text = "";
            rtbNotes.TextChanged += rtbNotes_TextChanged;
            // 
            // lblCharCount
            // 
            lblCharCount.AutoSize = true;
            lblCharCount.Location = new Point(710, 285);
            lblCharCount.Name = "lblCharCount";
            lblCharCount.Size = new Size(78, 15);
            lblCharCount.TabIndex = 2;
            lblCharCount.Text = "0 character(s)";
            // 
            // grpSaved
            // 
            grpSaved.Controls.Add(lstSavedNotes);
            grpSaved.Location = new Point(12, 12);
            grpSaved.Name = "grpSaved";
            grpSaved.Size = new Size(180, 288);
            grpSaved.TabIndex = 3;
            grpSaved.TabStop = false;
            grpSaved.Text = "Saved Notes";
            // 
            // lstSavedNotes
            // 
            lstSavedNotes.FormattingEnabled = true;
            lstSavedNotes.Location = new Point(6, 22);
            lstSavedNotes.Name = "lstSavedNotes";
            lstSavedNotes.Size = new Size(168, 259);
            lstSavedNotes.TabIndex = 0;
            lstSavedNotes.SelectedIndexChanged += lstSavedNotes_SelectedIndexChanged;
            // 
            // NotesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 311);
            Controls.Add(grpSaved);
            Controls.Add(lblCharCount);
            Controls.Add(rtbNotes);
            Controls.Add(grpInput);
            Name = "NotesForm";
            Text = "NotesForm";
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpSaved.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpInput;
        private Button btnClear;
        private Button btnNew;
        private Button btnSaveNote;
        private TextBox txtTitle;
        private Label lblTitle;
        private RichTextBox rtbNotes;
        private Label lblCharCount;
        private GroupBox grpSaved;
        private ListBox lstSavedNotes;
    }
}