

using System.Windows.Forms;

namespace CRMSafeBulkDelete
{
    partial class JobMonitor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        

        #region Windows Form Designer generated code

        private Label lblTitle;
        private Label lblJobLabel;
        private Label lblJobId;
        private Label lblEntityLabel;
        private Label lblEntity;
        private Label lblStatusLabel;
        private Label lblStatus;
        private ProgressBar progressBar;
        private Button btnClose;
        private Label lblResultsLabel;
        private Label lblResults;
        private Button btnCancel;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Job Monitor";

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblJobLabel = new System.Windows.Forms.Label();
            this.lblJobId = new System.Windows.Forms.Label();
            this.lblEntityLabel = new System.Windows.Forms.Label();
            this.lblEntity = new System.Windows.Forms.Label();
            this.lblStatusLabel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblResultsLabel = new System.Windows.Forms.Label();
            this.lblResults = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(126, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Job Monitor";
            // lblJobLabel
            // 
            this.lblJobLabel.AutoSize = true;
            this.lblJobLabel.Location = new System.Drawing.Point(12, 45);
            this.lblJobLabel.Name = "lblJobLabel";
            this.lblJobLabel.Size = new System.Drawing.Size(45, 13);
            this.lblJobLabel.TabIndex = 1;
            this.lblJobLabel.Text = "Job ID:";
            // 
            // lblJobId
            // 
            this.lblJobId.AutoSize = true;
            this.lblJobId.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJobId.Location = new System.Drawing.Point(63, 45);
            this.lblJobId.Name = "lblJobId";
            this.lblJobId.Size = new System.Drawing.Size(329, 13);
            this.lblJobId.TabIndex = 2;
            this.lblJobId.Text = "d0e1f2a3-b4c5-6d7e-8f9a-0b1c2d3e4f5a";
            // 
            // lblEntityLabel
            // 
            this.lblEntityLabel.AutoSize = true;
            this.lblEntityLabel.Location = new System.Drawing.Point(12, 65);
            this.lblEntityLabel.Name = "lblEntityLabel";
            this.lblEntityLabel.Size = new System.Drawing.Size(43, 13);
            this.lblEntityLabel.TabIndex = 3;
            this.lblEntityLabel.Text = "Entity:";
            // 
            // lblEntity
            // 
            this.lblEntity.AutoSize = true;
            this.lblEntity.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntity.Location = new System.Drawing.Point(63, 65);
            this.lblEntity.Name = "lblEntity";
            this.lblEntity.Size = new System.Drawing.Size(42, 13);
            this.lblEntity.TabIndex = 4;
            this.lblEntity.Text = "account";
            // 
            // lblStatusLabel
            // 
            this.lblStatusLabel.AutoSize = true;
            this.lblStatusLabel.Location = new System.Drawing.Point(12, 90);
            this.lblStatusLabel.Name = "lblStatusLabel";
            this.lblStatusLabel.Size = new System.Drawing.Size(43, 13);
            this.lblStatusLabel.TabIndex = 5;
            this.lblStatusLabel.Text = "Status:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(63, 90);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(72, 15);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "⏳ In Progress";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(15, 115);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(420, 23);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 7;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(360, 150);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // lblResultsLabel
            // 
            this.lblResultsLabel.AutoSize = true;
            this.lblResultsLabel.Location = new System.Drawing.Point(12, 155);
            this.lblResultsLabel.Name = "lblResultsLabel";
            this.lblResultsLabel.Size = new System.Drawing.Size(47, 13);
            this.lblResultsLabel.TabIndex = 9;
            this.lblResultsLabel.Text = "Results:";
            // 
            // lblResults
            // 
            this.lblResults.AutoSize = true;
            this.lblResults.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResults.Location = new System.Drawing.Point(63, 155);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(0, 13);
            this.lblResults.TabIndex = 10;

            this.btnCancel = new System.Windows.Forms.Button();

            this.btnCancel.Location = new System.Drawing.Point(279, 150);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel Job";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            this.btnCancel.Enabled = true; // Enabled while job is running
            // 
            // JobMonitorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 185);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.lblResultsLabel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStatusLabel);
            this.Controls.Add(this.lblEntity);
            this.Controls.Add(this.lblEntityLabel);
            this.Controls.Add(this.lblJobId);
            this.Controls.Add(this.lblJobLabel);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCancel);



            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "JobMonitorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Job Monitor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}