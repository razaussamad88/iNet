namespace iNet
{
    partial class frmLogs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogs));
            this.txtbxLogs = new System.Windows.Forms.TextBox();
            this.txtbxTimer = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtbxLogs
            // 
            this.txtbxLogs.BackColor = System.Drawing.Color.White;
            this.txtbxLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtbxLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtbxLogs.Location = new System.Drawing.Point(0, 20);
            this.txtbxLogs.Multiline = true;
            this.txtbxLogs.Name = "txtbxLogs";
            this.txtbxLogs.ReadOnly = true;
            this.txtbxLogs.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtbxLogs.Size = new System.Drawing.Size(351, 322);
            this.txtbxLogs.TabIndex = 0;
            // 
            // txtbxTimer
            // 
            this.txtbxTimer.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtbxTimer.Location = new System.Drawing.Point(0, 0);
            this.txtbxTimer.Name = "txtbxTimer";
            this.txtbxTimer.Size = new System.Drawing.Size(351, 20);
            this.txtbxTimer.TabIndex = 1;
            this.txtbxTimer.Text = "[ELAPSED_TIMER]";
            this.txtbxTimer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(351, 342);
            this.Controls.Add(this.txtbxLogs);
            this.Controls.Add(this.txtbxTimer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmLogs";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iNet - Logs";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbxLogs;
        private System.Windows.Forms.TextBox txtbxTimer;
    }
}

