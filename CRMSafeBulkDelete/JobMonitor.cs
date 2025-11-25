using CRMSafeBulkDelete.Services;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRMSafeBulkDelete
{
    public partial class JobMonitor : Form
    {
        private readonly ICrmService _crmService;
        private readonly Guid _jobId;
        private readonly string _entityName;
        private System.Timers.Timer _pollTimer;

        public JobMonitor(ICrmService crmService, Guid jobId, string entityName)
        {
            _crmService = crmService;
            _jobId = jobId;
            _entityName = entityName;
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            Text = $"Job Monitor - {_entityName}";
            lblJobId.Text = _jobId.ToString();
            lblEntity.Text = _entityName;

            // Poll every 60 seconds (matches Microsoft sample)
            _pollTimer = new System.Timers.Timer(60000);
            _pollTimer.Elapsed += async (s, e) => await CheckStatusAsync();
            _pollTimer.Start();

            // Initial check
            _ = CheckStatusAsync();
        }

        private async Task CheckStatusAsync()
        {
            try
            {
                var job = _crmService.OrganizationService.Retrieve("asyncoperation", _jobId,
                    new ColumnSet("statecode", "statuscode"));

                var stateCode = job.GetAttributeValue<OptionSetValue>("statecode")?.Value;
                var statusCode = job.GetAttributeValue<OptionSetValue>("statuscode")?.Value;

                string statusText = (stateCode, statusCode) switch
                {
                    (3, 30) => "✅ Succeeded",
                    (3, 31) => "❌ Failed",
                    (3, 32) => "⏹️ Cancelled",
                    (2, _) => "⏳ In Progress",
                    (0, _) => "📋 Waiting",
                    _ => $"State:{stateCode} Status:{statusCode}"
                };

                // Update UI on main thread
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate {
                        UpdateUI(statusText, stateCode == 3);
                    });
                }
                else
                {
                    UpdateUI(statusText, stateCode == 3);
                }

                // If completed, get results
                if (stateCode == 3 && statusCode == 30)
                {
                    var results = await GetBulkDeleteResultsAsync(_jobId);
                    if (InvokeRequired)
                    {
                        Invoke((MethodInvoker)delegate {
                            lblResults.Text = $"✅ Success: {results.successCount:N0} | ❌ Failed: {results.failureCount:N0}";
                        });
                    }
                    else
                    {
                        lblResults.Text = $"✅ Success: {results.successCount:N0} | ❌ Failed: {results.failureCount:N0}";
                    }
                }
            }
            catch (Exception ex)
            {
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate {
                        lblStatus.Text = $"⚠️ Error: {ex.Message}";
                        lblStatus.ForeColor = Color.Red;
                    });
                }
                else
                {
                    lblStatus.Text = $"⚠️ Error: {ex.Message}";
                    lblStatus.ForeColor = Color.Red;
                }
            }
        }

        private void UpdateUI(string statusText, bool isComplete)
        {
            lblStatus.Text = statusText;
            lblStatus.ForeColor = statusText.Contains("✅") ? Color.Green :
                               statusText.Contains("❌") ? Color.Red :
                               statusText.Contains("⚠️") ? Color.Orange :
                               SystemColors.ControlText;

            progressBar.Style = isComplete ? ProgressBarStyle.Blocks : ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = isComplete ? 0 : 30;

            if (isComplete)
            {
                _pollTimer?.Stop();
                btnCancel.Enabled = false; // ✅ Disable cancel after completion
                btnClose.Text = "Close";
            }
        }

        private async Task<(int successCount, int failureCount)> GetBulkDeleteResultsAsync(Guid jobId)
        {
            var query = new QueryExpression("bulkdeleteoperation")
            {
                ColumnSet = new ColumnSet("successcount", "failurecount")
            };
            query.Criteria.AddCondition("asyncoperationid", ConditionOperator.Equal, jobId);

            var results = await Task.Run(()=> _crmService.OrganizationService.RetrieveMultiple(query));
            if (results.Entities.Count > 0)
            {
                var op = results.Entities[0];
                return (
                    op.GetAttributeValue<int>("successcount"),
                    op.GetAttributeValue<int>("failurecount")
                );
            }
            return (0, 0);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            _pollTimer?.Stop();
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to cancel the job for '{_entityName}'?\n\n" +
                "This will stop the bulk delete immediately.",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                _pollTimer?.Stop();
                _ = CancelJobAsync();
            }
        }

        private async Task CancelJobAsync()
        {
            try
            {
                // ✅ Per Microsoft: Use SetStateRequest to cancel asyncoperation
                var setStateRequest = new SetStateRequest
                {
                    EntityMoniker = new EntityReference("asyncoperation", _jobId),
                    State = new OptionSetValue(3),   // Completed
                    Status = new OptionSetValue(32)  // Cancelled
                };

                await Task.Run(() => _crmService.OrganizationService.Execute(setStateRequest));

                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate {
                        lblStatus.Text = "⏹️ Cancelled by user";
                        lblStatus.ForeColor = Color.Gray;
                        btnCancel.Enabled = false;
                        btnClose.Text = "Close";
                        progressBar.Style = ProgressBarStyle.Blocks;
                    });
                }
                else
                {
                    lblStatus.Text = "⏹️ Cancelled by user";
                    lblStatus.ForeColor = Color.Gray;
                    btnCancel.Enabled = false;
                    btnClose.Text = "Close";
                    progressBar.Style = ProgressBarStyle.Blocks;
                }
            }
            catch (Exception ex)
            {
                var msg = $"Failed to cancel job: {ex.Message}";
                if (InvokeRequired)
                {
                    Invoke((MethodInvoker)delegate {
                        lblStatus.Text = $"⚠️ {msg}";
                        lblStatus.ForeColor = Color.Red;
                    });
                }
                else
                {
                    lblStatus.Text = $"⚠️ {msg}";
                    lblStatus.ForeColor = Color.Red;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _pollTimer?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
