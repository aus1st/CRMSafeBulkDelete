
using System.Drawing;
using System.Windows.Forms;

namespace CRMSafeBulkDelete
{
    partial class MainForm
    {



        private System.ComponentModel.IContainer components = null;
        private TextBox txtCrmUrl;
        private Button btnConnect;
        private TextBox txtEntities;
        private TextBox txtWhereClause;
        private CheckBox chkLimit;
        private TextBox txtLimit;
        private TextBox txtEmail;
        private Button btnDelete;
        private Label lblStatus;
        private TextBox txtLog;
        private Button btnValidate;

        private CheckBox chkDeleteAll;
        private Label lblWarning;
        private Button btnPreviewCount;
        private CheckBox chkSkipCount;
        

    


        private void InitializeComponent()
        {

            // Form setup
            this.Text = "CRM Safe Bulk Delete";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // CRM URL
            var lblCrmUrl = new Label { Text = "CRM URL:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtCrmUrl = new TextBox { Location = new System.Drawing.Point(120, 20), Width = 500 };
            btnConnect = new Button { Text = "Connect", Location = new System.Drawing.Point(630, 20), Width = 80 };

           

            // Entities
            var lblEntities = new Label { Text = "Entities (comma-separated):", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            txtEntities = new TextBox { Location = new System.Drawing.Point(20, 80), Width = 700, Height = 60, Multiline = true };
            txtEntities.Text = "annotations";

            // Where Clause
            var lblWhere = new Label { Text = "Where Clause (OData):", Location = new System.Drawing.Point(20, 150), AutoSize = true };
            txtWhereClause = new TextBox { Location = new System.Drawing.Point(20, 170), Width = 700 };
            txtWhereClause.Text = "createdon le 2020-01-01T00:00:00Z";


           
           


            // Options
            chkLimit = new CheckBox { Text = "Limit records:", Location = new System.Drawing.Point(20, 215), AutoSize = true };
            txtLimit = new TextBox { Location = new System.Drawing.Point(140, 215), Width = 60 };
            txtLimit.Text = "1000";

            var lblEmail = new Label { Text = "Notification Email:", Location = new System.Drawing.Point(220, 215), AutoSize = true };
            txtEmail = new TextBox { Location = new System.Drawing.Point(340, 215), Width = 200 };

            // Buttons
            btnValidate = new Button { Text = "Validate Entities", Location = new System.Drawing.Point(20, 260), Width = 120 };
            btnDelete = new Button { Text = "Start Bulk Delete", Location = new System.Drawing.Point(150, 260), Width = 120 };
            btnDelete.Enabled = false;

            chkDeleteAll = new CheckBox
            {
                Text = "⚠️ Delete ALL records (no WHERE clause)",
                Location = new System.Drawing.Point(20, 195),
                AutoSize = true
            };

            lblWarning = new Label
            {
                Text = "❗ This will delete EVERY record in the entity!",
                Location = new System.Drawing.Point(20, 230),
                ForeColor = Color.Red,
                AutoSize = true,
                Visible = false
            };

            chkSkipCount = new CheckBox
            {
                Text = "⚠️ Skip record count (for large entities)",
                Location = new Point(20, 240),
                AutoSize = true
            };



            btnPreviewCount = new Button
            {
                Text = "Preview Record Count",
                Location = new System.Drawing.Point(580, 190),
                Width = 140
            };



            // Status
            lblStatus = new Label { Text = "Status: Not Connected", Location = new System.Drawing.Point(20, 290), Width = 700, AutoSize = false };

            // Log
            var lblLog = new Label { Text = "Execution Log:", Location = new System.Drawing.Point(20, 320), AutoSize = true };
            txtLog = new TextBox
            {
                Location = new System.Drawing.Point(20, 340),
                Width = 740,
                Height = 200,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };

            // Event handlers
            this.btnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            this.btnValidate.Click += new System.EventHandler(this.BtnValidate_Click);
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.chkDeleteAll.CheckedChanged += new System.EventHandler(this.ChkDeleteAll_CheckedChanged);
            this.btnPreviewCount.Click += new System.EventHandler(this.BtnPreviewCount_Click);


            
          

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblCrmUrl, txtCrmUrl, btnConnect,
                lblEntities, txtEntities,
                lblWhere, txtWhereClause,
                chkLimit, txtLimit, lblEmail, txtEmail,
                btnValidate, btnDelete,
                lblStatus, lblLog, txtLog,
                chkDeleteAll, lblWarning, btnPreviewCount
                ,chkSkipCount
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    

}

