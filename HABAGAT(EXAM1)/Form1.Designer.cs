namespace HABAGAT_EXAM1_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnInitialize = new Button();
            btnRun = new Button();
            lstVehicles = new Button();
            rtbLog = new Button();
            SuspendLayout();
            // 
            // btnInitialize
            // 
            btnInitialize.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnInitialize.Location = new Point(27, 32);
            btnInitialize.Name = "btnInitialize";
            btnInitialize.Size = new Size(243, 35);
            btnInitialize.TabIndex = 0;
            btnInitialize.Text = "Initialize Fleet Inventory";
            btnInitialize.UseVisualStyleBackColor = true;
            // 
            // btnRun
            // 
            btnRun.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRun.Location = new Point(318, 32);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(243, 35);
            btnRun.TabIndex = 3;
            btnRun.Text = "Run Fleet Routines";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // lstVehicles
            // 
            lstVehicles.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lstVehicles.Location = new Point(302, 106);
            lstVehicles.Name = "lstVehicles";
            lstVehicles.Size = new Size(114, 57);
            lstVehicles.TabIndex = 4;
            lstVehicles.Text = "ListBox";
            lstVehicles.UseVisualStyleBackColor = true;
            // 
            // rtbLog
            // 
            rtbLog.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rtbLog.Location = new Point(276, 195);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new Size(248, 61);
            rtbLog.TabIndex = 5;
            rtbLog.Text = "RichTextBox";
            rtbLog.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbLog);
            Controls.Add(lstVehicles);
            Controls.Add(btnRun);
            Controls.Add(btnInitialize);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnInitialize;
        private Button btnRun;
        private Button lstVehicles;
        private Button rtbLog;
    }
}
