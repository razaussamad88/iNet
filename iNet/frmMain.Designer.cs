namespace iNet
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.grpbxInetPing = new System.Windows.Forms.GroupBox();
            this.txtPing1 = new System.Windows.Forms.TextBox();
            this.txtPing3 = new System.Windows.Forms.TextBox();
            this.lblPing1 = new System.Windows.Forms.Label();
            this.lblPing3 = new System.Windows.Forms.Label();
            this.lblPing2 = new System.Windows.Forms.Label();
            this.txtPing2 = new System.Windows.Forms.TextBox();
            this.chkbxIsEditing = new System.Windows.Forms.CheckBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.rdbtnIP1red = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbtnIP1grn = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdbtnIP2grn = new System.Windows.Forms.RadioButton();
            this.rdbtnIP2red = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdbtnIP3grn = new System.Windows.Forms.RadioButton();
            this.rdbtnIP3red = new System.Windows.Forms.RadioButton();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.txtbxTimer = new System.Windows.Forms.TextBox();
            this.btnShowLogs = new System.Windows.Forms.Button();
            this.grpbxInetPing.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbxInetPing
            // 
            this.grpbxInetPing.Controls.Add(this.txtPing1);
            this.grpbxInetPing.Controls.Add(this.txtPing3);
            this.grpbxInetPing.Controls.Add(this.lblPing1);
            this.grpbxInetPing.Controls.Add(this.lblPing3);
            this.grpbxInetPing.Controls.Add(this.lblPing2);
            this.grpbxInetPing.Controls.Add(this.txtPing2);
            this.grpbxInetPing.Enabled = false;
            this.grpbxInetPing.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbxInetPing.Location = new System.Drawing.Point(12, 12);
            this.grpbxInetPing.Name = "grpbxInetPing";
            this.grpbxInetPing.Size = new System.Drawing.Size(322, 163);
            this.grpbxInetPing.TabIndex = 2;
            this.grpbxInetPing.TabStop = false;
            this.grpbxInetPing.Text = "      Internet Ping  ";
            // 
            // txtPing1
            // 
            this.txtPing1.BackColor = System.Drawing.Color.White;
            this.txtPing1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPing1.Font = new System.Drawing.Font("Courier New", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPing1.Location = new System.Drawing.Point(107, 28);
            this.txtPing1.MaxLength = 20;
            this.txtPing1.Name = "txtPing1";
            this.txtPing1.Size = new System.Drawing.Size(185, 22);
            this.txtPing1.TabIndex = 1;
            this.txtPing1.Text = "google.com";
            this.txtPing1.Validated += new System.EventHandler(this.txtPing1_Validated);
            // 
            // txtPing3
            // 
            this.txtPing3.BackColor = System.Drawing.Color.White;
            this.txtPing3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPing3.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtPing3.Location = new System.Drawing.Point(107, 108);
            this.txtPing3.MaxLength = 20;
            this.txtPing3.Name = "txtPing3";
            this.txtPing3.Size = new System.Drawing.Size(185, 22);
            this.txtPing3.TabIndex = 1;
            this.txtPing3.Text = "twitter.com";
            this.txtPing3.Validated += new System.EventHandler(this.txtPing3_Validated);
            // 
            // lblPing1
            // 
            this.lblPing1.AutoSize = true;
            this.lblPing1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPing1.Location = new System.Drawing.Point(31, 33);
            this.lblPing1.Name = "lblPing1";
            this.lblPing1.Size = new System.Drawing.Size(60, 13);
            this.lblPing1.TabIndex = 0;
            this.lblPing1.Text = "Ping IP # 1";
            // 
            // lblPing3
            // 
            this.lblPing3.AutoSize = true;
            this.lblPing3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPing3.Location = new System.Drawing.Point(31, 113);
            this.lblPing3.Name = "lblPing3";
            this.lblPing3.Size = new System.Drawing.Size(60, 13);
            this.lblPing3.TabIndex = 0;
            this.lblPing3.Text = "Ping IP # 3";
            // 
            // lblPing2
            // 
            this.lblPing2.AutoSize = true;
            this.lblPing2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPing2.Location = new System.Drawing.Point(31, 73);
            this.lblPing2.Name = "lblPing2";
            this.lblPing2.Size = new System.Drawing.Size(60, 13);
            this.lblPing2.TabIndex = 0;
            this.lblPing2.Text = "Ping IP # 2";
            // 
            // txtPing2
            // 
            this.txtPing2.BackColor = System.Drawing.Color.White;
            this.txtPing2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPing2.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtPing2.Location = new System.Drawing.Point(107, 68);
            this.txtPing2.MaxLength = 20;
            this.txtPing2.Name = "txtPing2";
            this.txtPing2.Size = new System.Drawing.Size(185, 22);
            this.txtPing2.TabIndex = 1;
            this.txtPing2.Text = "fast.com";
            this.txtPing2.Validated += new System.EventHandler(this.txtPing2_Validated);
            // 
            // chkbxIsEditing
            // 
            this.chkbxIsEditing.AutoSize = true;
            this.chkbxIsEditing.Location = new System.Drawing.Point(27, 14);
            this.chkbxIsEditing.Name = "chkbxIsEditing";
            this.chkbxIsEditing.Size = new System.Drawing.Size(15, 14);
            this.chkbxIsEditing.TabIndex = 4;
            this.chkbxIsEditing.UseVisualStyleBackColor = true;
            this.chkbxIsEditing.CheckedChanged += new System.EventHandler(this.chkbxIsEditing_CheckedChanged);
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRun.ForeColor = System.Drawing.Color.White;
            this.btnRun.Location = new System.Drawing.Point(351, 152);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(54, 23);
            this.btnRun.TabIndex = 3;
            this.btnRun.Text = "Run";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // rdbtnIP1red
            // 
            this.rdbtnIP1red.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP1red.BackColor = System.Drawing.Color.Red;
            this.rdbtnIP1red.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP1red.Location = new System.Drawing.Point(3, 4);
            this.rdbtnIP1red.Name = "rdbtnIP1red";
            this.rdbtnIP1red.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP1red.TabIndex = 4;
            this.rdbtnIP1red.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbtnIP1grn);
            this.panel1.Controls.Add(this.rdbtnIP1red);
            this.panel1.Enabled = false;
            this.panel1.Location = new System.Drawing.Point(361, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(34, 20);
            this.panel1.TabIndex = 5;
            // 
            // rdbtnIP1grn
            // 
            this.rdbtnIP1grn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP1grn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.rdbtnIP1grn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP1grn.Location = new System.Drawing.Point(19, 4);
            this.rdbtnIP1grn.Name = "rdbtnIP1grn";
            this.rdbtnIP1grn.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP1grn.TabIndex = 4;
            this.rdbtnIP1grn.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdbtnIP2grn);
            this.panel2.Controls.Add(this.rdbtnIP2red);
            this.panel2.Enabled = false;
            this.panel2.Location = new System.Drawing.Point(361, 80);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(34, 20);
            this.panel2.TabIndex = 6;
            // 
            // rdbtnIP2grn
            // 
            this.rdbtnIP2grn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP2grn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.rdbtnIP2grn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP2grn.Location = new System.Drawing.Point(19, 4);
            this.rdbtnIP2grn.Name = "rdbtnIP2grn";
            this.rdbtnIP2grn.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP2grn.TabIndex = 4;
            this.rdbtnIP2grn.UseVisualStyleBackColor = false;
            // 
            // rdbtnIP2red
            // 
            this.rdbtnIP2red.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP2red.BackColor = System.Drawing.Color.Red;
            this.rdbtnIP2red.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP2red.Location = new System.Drawing.Point(3, 4);
            this.rdbtnIP2red.Name = "rdbtnIP2red";
            this.rdbtnIP2red.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP2red.TabIndex = 4;
            this.rdbtnIP2red.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.rdbtnIP3grn);
            this.panel3.Controls.Add(this.rdbtnIP3red);
            this.panel3.Enabled = false;
            this.panel3.Location = new System.Drawing.Point(361, 120);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(34, 20);
            this.panel3.TabIndex = 6;
            // 
            // rdbtnIP3grn
            // 
            this.rdbtnIP3grn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP3grn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.rdbtnIP3grn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP3grn.Location = new System.Drawing.Point(19, 4);
            this.rdbtnIP3grn.Name = "rdbtnIP3grn";
            this.rdbtnIP3grn.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP3grn.TabIndex = 4;
            this.rdbtnIP3grn.UseVisualStyleBackColor = false;
            // 
            // rdbtnIP3red
            // 
            this.rdbtnIP3red.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbtnIP3red.BackColor = System.Drawing.Color.Red;
            this.rdbtnIP3red.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.rdbtnIP3red.Location = new System.Drawing.Point(3, 4);
            this.rdbtnIP3red.Name = "rdbtnIP3red";
            this.rdbtnIP3red.Size = new System.Drawing.Size(10, 10);
            this.rdbtnIP3red.TabIndex = 4;
            this.rdbtnIP3red.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.CadetBlue;
            this.btnStop.Enabled = false;
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(351, 181);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(54, 23);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.btnAbout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbout.ForeColor = System.Drawing.Color.White;
            this.btnAbout.Location = new System.Drawing.Point(12, 181);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(54, 23);
            this.btnAbout.TabIndex = 3;
            this.btnAbout.Text = "About";
            this.btnAbout.UseVisualStyleBackColor = false;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // txtbxTimer
            // 
            this.txtbxTimer.BackColor = System.Drawing.Color.White;
            this.txtbxTimer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtbxTimer.Enabled = false;
            this.txtbxTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbxTimer.HideSelection = false;
            this.txtbxTimer.Location = new System.Drawing.Point(219, 181);
            this.txtbxTimer.MaxLength = 50;
            this.txtbxTimer.Name = "txtbxTimer";
            this.txtbxTimer.ReadOnly = true;
            this.txtbxTimer.ShortcutsEnabled = false;
            this.txtbxTimer.Size = new System.Drawing.Size(115, 13);
            this.txtbxTimer.TabIndex = 8;
            this.txtbxTimer.Text = "[ELAPSED_TIMER]";
            this.txtbxTimer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtbxTimer.WordWrap = false;
            // 
            // btnShowLogs
            // 
            this.btnShowLogs.BackColor = System.Drawing.Color.Teal;
            this.btnShowLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowLogs.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShowLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowLogs.ForeColor = System.Drawing.Color.White;
            this.btnShowLogs.Location = new System.Drawing.Point(72, 182);
            this.btnShowLogs.Name = "btnShowLogs";
            this.btnShowLogs.Size = new System.Drawing.Size(72, 20);
            this.btnShowLogs.TabIndex = 3;
            this.btnShowLogs.Text = "Show Logs";
            this.btnShowLogs.UseVisualStyleBackColor = false;
            this.btnShowLogs.Click += new System.EventHandler(this.btnShowLogs_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(421, 216);
            this.Controls.Add(this.txtbxTimer);
            this.Controls.Add(this.chkbxIsEditing);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnShowLogs);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.grpbxInetPing);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iNet";
            this.TopMost = true;
            this.grpbxInetPing.ResumeLayout(false);
            this.grpbxInetPing.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbxInetPing;
        private System.Windows.Forms.TextBox txtPing1;
        private System.Windows.Forms.TextBox txtPing3;
        private System.Windows.Forms.Label lblPing1;
        private System.Windows.Forms.Label lblPing3;
        private System.Windows.Forms.Label lblPing2;
        private System.Windows.Forms.TextBox txtPing2;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.CheckBox chkbxIsEditing;
        private System.Windows.Forms.RadioButton rdbtnIP1red;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdbtnIP1grn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbtnIP2grn;
        private System.Windows.Forms.RadioButton rdbtnIP2red;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rdbtnIP3grn;
        private System.Windows.Forms.RadioButton rdbtnIP3red;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.TextBox txtbxTimer;
        private System.Windows.Forms.Button btnShowLogs;
    }
}

