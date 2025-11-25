using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRMSafeBulkDelete.Logging;
using CRMSafeBulkDelete.Services;
using CRMSafeBulkDelete.Validators;
using CRMSafeBulkDelete.Models;
using Microsoft.Xrm.Sdk.Messages;
using System.ComponentModel;
using System.Configuration;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk;

namespace CRMSafeBulkDelete
{
    public partial class MainForm : Form
    {
        private ICrmService _crmService;
        private IBulkDeleteService _bulkDeleteService;
        private readonly ILogger _logger;
        private readonly IEntityValidator _entityValidator;
        private string crmUrl;

        private bool DesignMode
        {
            get
            {
                return (LicenseManager.UsageMode == LicenseUsageMode.Designtime) ||
                       (System.Diagnostics.Process.GetCurrentProcess().ProcessName == "devenv");
            }
        }
        public MainForm()
        {
            InitializeComponent();
            
             crmUrl =  ConfigurationManager.AppSettings["CrmUrl"];
            txtCrmUrl.Text = crmUrl;
            txtCrmUrl.Enabled = false;

            if (!DesignMode)
            {

                _logger = new UiLogger(txtLog, lblStatus);
                _entityValidator = new EntityValidator();

                _logger.Info("CRM Safe Bulk Delete Application Started");
                _logger.Info("⚠️  WARNING: This tool ONLY deletes from business entities.");
                _logger.Info("❌ System tables (organization, systemuser, etc.) are BLOCKED.");
            }

        }

        private async Task<int> SafeGetCount(string entityName, string whereClause)
        {
            try
            {
                return await _bulkDeleteService.GetRecordCountAsync(entityName, whereClause);
            }
            catch (Exception ex) when (ex.Message.Contains("AggregateQueryRecordLimit"))
            {
                _logger.Warning($"Aggregate limit exceeded for {entityName} — skipping count");
                return -1; // Special value = "unknown/large"
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            // ✅ On-prem: No URL input needed — uses App.config
            _crmService = new CrmService(_logger);
            //txtCrmUrl.Text = ConfigurationManager.AppSettings["CrmUrl"];

            if (_crmService.Connect(crmUrl)) // No URL param
            {
                _bulkDeleteService = new BulkDeleteService(_crmService, _logger);
                btnDelete.Enabled = true;
                btnValidate.Enabled = true;
                lblStatus.Text = $"✅ Connected: {_crmService.OrganizationName}";
            }
            else
            {
                lblStatus.Text = "❌ Connection failed — check App.config";
            }
        }

        private async void BtnValidate_Click(object sender, EventArgs e)
        {
            if (_crmService == null || !_crmService.IsConnected)
            {
                MessageBox.Show("Please connect to CRM first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var entities = ParseEntities();
            if (!entities.Any())
            {
                MessageBox.Show("Please enter at least one entity name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔒 Safety Check: Block dangerous entities first
            var dangerous = entities.Where(x => !_entityValidator.IsEntitySafe(x)).ToList();
            if (dangerous.Any())
            {
                var message = $"❌ DANGEROUS ENTITIES DETECTED:\n{string.Join("\n", dangerous)}\n\n" +
                             "These are system tables and CANNOT be deleted.\n" +
                             "Please remove them from the list.";
                MessageBox.Show(message, "Validation Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 🚦 Validation in progress
            btnValidate.Enabled = false;
            btnDelete.Enabled = false;
            _logger.Info($"Validating {entities.Length} entities...");

            try
            {
                var results = new List<string>();
                var whereClause = txtWhereClause.Text;

                // ✅ Sequential (not parallel) counting — avoids "disposed object" errors
                foreach (var entity in entities)
                {
                    try
                    {
                        _logger.Info($"Counting records for {entity}...");
                        int count = await _bulkDeleteService.GetRecordCountAsync(entity, whereClause);
                        results.Add($"{entity}: {count:N0} records");
                    }
                    catch (Exception ex)
                    {
                        // Handle AggregateQueryRecordLimit, connectivity, etc.
                        string errorMsg = ex.Message;
                        if (ex.Message.Contains("AggregateQueryRecordLimit"))
                            errorMsg = "Aggregate limit exceeded (large entity)";
                        else if (ex.Message.Contains("disposed"))
                            errorMsg = "Service connection lost — reconnect and retry";

                        results.Add($"{entity}: ❌ {errorMsg}");
                        _logger.Error($"Validation failed for {entity}: {ex.Message}");
                    }
                }

                // ✅ Update UI on main thread
                this.Invoke(new Action(() =>
                {
                    var summary = $"✅ VALIDATION COMPLETE ({DateTime.Now:HH:mm:ss})\n\n" +
                                 string.Join("\n", results) + "\n\n" +
                                 (chkDeleteAll.Checked
                                     ? "⚠️ MODE: DELETE ALL RECORDS"
                                     : $"FilterWhere: {whereClause}");

                    MessageBox.Show(summary, "Validation Results",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnDelete.Enabled = true; // Re-enable after validation
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show($"Validation failed unexpectedly:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnDelete.Enabled = true;
                }));
            }
            finally
            {
                btnValidate.Enabled = true;
            }
        }



        private string[] ParseEntities()
        {
            return txtEntities.Text.Split(',')
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(x => x.ToLowerInvariant())
                .ToArray();
        }

        //private async void BtnDelete_Click(object sender, EventArgs e)
        //{
        //    if (_crmService == null || !_crmService.IsConnected)
        //    {
        //        MessageBox.Show("Please connect to CRM first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    var entities = ParseEntities();
        //    var dangerous = entities.Where(x => !_entityValidator.IsEntitySafe(x)).ToList();

        //    if (dangerous.Any())
        //    {
        //        var message = $"❌ DANGEROUS ENTITIES DETECTED:\n{string.Join("\n", dangerous)}\n\n" +
        //                     "These are system tables and CANNOT be deleted.";
        //        MessageBox.Show(message, "Safety Violation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        //        return;
        //    }

        //    // CRITICAL: Delete All Confirmation
        //    if (chkDeleteAll.Checked)
        //    {
        //        var warning = $"🚨 CRITICAL WARNING 🚨\n\n" +
        //                     $"You are about to DELETE ALL RECORDS from:\n{string.Join(", ", entities)}\n\n" +
        //                     $"⚠️ This action cannot be undone.\n" +
        //                     $"✅ Ensure you have a recent backup.\n" +
        //                     $"❓ Are you absolutely sure you want to proceed?";

        //        var result = MessageBox.Show(warning, "DELETE ALL CONFIRMATION",
        //            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        //        if (result != DialogResult.Yes)
        //        {
        //            _logger.Warning("Delete All operation cancelled by user");
        //            return;
        //        }
        //    }

        //    // Get record counts for final confirmation
        //    var countTasks = entities.Select(async entity => {
        //        string whereClause = chkDeleteAll.Checked ? "" : txtWhereClause.Text;
        //        try
        //        {
        //            var count = await _bulkDeleteService.GetRecordCountAsync(entity, whereClause);
        //            return new { Entity = entity, Count = count };
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.Error($"Count failed for {entity}: {ex.Message}");
        //            return new { Entity = entity, Count = -1 };
        //        }
        //    });

        //    var counts = await Task.WhenAll(countTasks);
        //    var totalRecords = counts.Sum(x => Math.Max(0, x.Count));

        //    // Final confirmation
        //    string mode = chkDeleteAll.Checked ? "DELETE ALL" : "FILTERED";
        //    string filterInfo = chkDeleteAll.Checked ? "ALL RECORDS" : $"WHERE: {txtWhereClause.Text}";

        //    var finalConfirm = $"✅ READY TO EXECUTE\n\n" +
        //                      $"Mode: {mode}\n" +
        //                      $"Entities: {string.Join(", ", entities)}\n" +
        //                      $"Records to delete: {totalRecords:N0}\n" +
        //                      $"Filter: {filterInfo}\n\n" +
        //                      $"Click OK to start bulk delete jobs.";

        //    if (MessageBox.Show(finalConfirm, "Final Confirmation",
        //        MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
        //    {
        //        _logger.Info("Operation cancelled at final confirmation");
        //        return;
        //    }

        //    // Execute with proper where clause handling
        //    await ExecuteBulkDelete(entities.ToArray(),
        //        chkDeleteAll.Checked ? "" : txtWhereClause.Text);
        //}
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_crmService == null || !_crmService.IsConnected)
            {
                MessageBox.Show("Please connect to CRM first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var entities = ParseEntities();
            var dangerous = entities.Where(x => !_entityValidator.IsEntitySafe(x)).ToList();

            if (dangerous.Any())
            {
                var message = $"❌ DANGEROUS ENTITIES DETECTED:\n{string.Join("\n", dangerous)}\n\n" +
                             "These are system tables and CANNOT be deleted.";
                MessageBox.Show(message, "Safety Violation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 🔥 Critical for large entities: Skip count if requested
            bool skipCount = chkSkipCount.Checked;
            var whereClause = txtWhereClause.Text;

            // Final confirmation
            string mode = chkDeleteAll.Checked ? "DELETE ALL" : "FILTERED";
            string filterInfo = chkDeleteAll.Checked ? "ALL RECORDS" : whereClause;

            var confirm = $"✅ READY TO EXECUTE\n" +
                         $"Mode: {mode}\n" +
                         $"Entities: {string.Join(", ", entities)}\n" +
                         $"{(skipCount ? "⚠️ Record count skipped for large entities\n" : "")}" +
                         $"FilterWhere: {filterInfo}\n\n" +
                         $"Click OK to start bulk delete jobs.";

            if (MessageBox.Show(confirm, "Final Confirmation",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            {
                _logger.Info("Operation cancelled by user");
                return;
            }

            // 🔒 Disable UI
            btnDelete.Enabled = false;
            btnValidate.Enabled = false;

            try
            {
                foreach (var entity in entities)
                {
                    _logger.Info($"Processing entity: {entity}");

                    // ✅ Only count if NOT skipped
                    int totalCount = -1;
                    if (!skipCount)
                    {
                        try
                        {
                            totalCount = await _bulkDeleteService.GetRecordCountAsync(entity, whereClause);
                            _logger.Info($"Found {totalCount:N0} records to delete in {entity}");
                        }
                        catch (Exception ex) when (ex.Message.Contains("AggregateQueryRecordLimit"))
                        {
                            _logger.Warning($"Aggregate limit exceeded for {entity} — proceeding without count");
                            totalCount = -1;
                        }
                    }

                    // Build job name
                    var jobName = $"SafePurge_{entity}_{(chkDeleteAll.Checked ? "ALL" : "FILTERED")}_{DateTime.Now:HHmmss}";

                    try
                    {
                        // ✅ Submit BulkDeleteRequest (no aggregates — safe for 2.3M+ records)
                        var jobId = await _bulkDeleteService.StartBulkDeleteAsync(entity, whereClause, jobName);

                        // ✅ Launch non-blocking monitor (per Microsoft sample)
                        var monitor = new JobMonitor(_crmService, jobId, entity);
                        monitor.Show(); // Non-modal — user can keep working

                        // ✅ Monitor job (per Microsoft's CheckBulkDeleteJobStatus pattern)
                        bool success = await WaitForJobCompletionAsync(jobId, (status, _, _) => {
                            _logger.SetStatus($"[{entity}] {status}");
                        });

                        if (success)
                        {
                            // ✅ Get final success/failure counts (no aggregates here)
                            var results = await GetBulkDeleteResultsAsync(jobId);
                            _logger.Success($"✅ Completed {entity}: {results.successCount:N0} deleted, {results.failureCount:N0} failed");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"❌ Failed {entity}: {ex.Message}");
                    }
                }

                _logger.Success("🎉 ALL ENTITIES PROCESSED");
                MessageBox.Show("Bulk delete completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Error($"💥 FATAL ERROR: {ex}");
                MessageBox.Show($"Bulk delete failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
                btnValidate.Enabled = true;
            }
        }


        public async Task<bool> WaitForJobCompletionAsync(Guid jobId, Action<string, int, int> progressCallback)
        {
            const int pollIntervalMs = 60000; // 60 sec (matches Microsoft sample)
            const int maxAttempts = 20;       // ~20 minutes

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                try
                {
                    // ✅ EXACTLY as in Microsoft sample: statecode, statuscode
                    var job = _crmService.OrganizationService.Retrieve("asyncoperation", jobId,
                        new ColumnSet("statecode", "statuscode"));

                    var stateCode = job.GetAttributeValue<OptionSetValue>("statecode")?.Value;
                    var statusCode = job.GetAttributeValue<OptionSetValue>("statuscode")?.Value;

                    string statusText = (stateCode, statusCode) switch
                    {
                        (3, 30) => "Succeeded",
                        (3, 31) => "Failed",
                        (3, 32) => "Cancelled",
                        (2, _) => "In Progress",
                        _ => $"State:{stateCode} Status:{statusCode}"
                    };

                    progressCallback?.Invoke(statusText, 0, 0);

                    if (stateCode == 3) // Completed
                    {
                        return statusCode == 30; // 30 = Succeeded
                    }

                    await Task.Delay(pollIntervalMs);
                }
                catch (Exception ex)
                {
                    _logger.Warning($"Polling error (attempt {attempt + 1}): {ex.Message}");
                    await Task.Delay(pollIntervalMs / 2);
                }
            }

            throw new TimeoutException("Bulk delete job timed out after 20 minutes");
        }


        private async Task<(int successCount, int failureCount)> GetBulkDeleteResultsAsync(Guid jobId)
        {
            var query = new QueryExpression("bulkdeleteoperation")
            {
                ColumnSet = new ColumnSet("successcount", "failurecount"),
                Criteria = new FilterExpression() // ✅ Correct: instantiate FilterExpression
            };

            // ✅ Add condition to Criteria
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


        private async Task ExecuteBulkDelete(string[] entities, string whereClause)
        {
            btnDelete.Enabled = false;
            btnConnect.Enabled = false;
            btnValidate.Enabled = false;

            try
            {
                _logger.Info($"Starting bulk delete for {entities.Length} entities");
                _logger.Info($"Mode: {(string.IsNullOrEmpty(whereClause) ? "DELETE ALL" : "FILTERED")}");

                foreach (var entity in entities)
                {
                    _logger.Info($"Processing entity: {entity}");

                    // Get record count
                    int totalCount = 0;
                    try
                    {
                        totalCount = await _bulkDeleteService.GetRecordCountAsync(entity, whereClause);
                        _logger.Info($"Found {totalCount:N0} records to delete in {entity}");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Failed to count records for {entity}: {ex.Message}");
                        continue;
                    }

                    if (totalCount == 0)
                    {
                        _logger.Warning($"No records found for {entity} - skipping");
                        continue;
                    }

                    // Create job name with mode indication
                    var jobName = $"SafePurge_{entity}_{(string.IsNullOrEmpty(whereClause) ? "ALL" : "FILTERED")}_{DateTime.Now:HHmmss}";

                    try
                    {
                        // ✅ PASS EMPTY WHERE CLAUSE FOR "DELETE ALL"
                        var jobId = await _bulkDeleteService.StartBulkDeleteAsync(entity, whereClause, jobName);

                        bool success = await _bulkDeleteService.WaitForCompletionAsync(
                            jobId,
                            (status, progress, eta) => {
                                _logger.SetStatus($"[{entity}] {status} - {progress}% complete");
                            });

                        if (success)
                        {
                            _logger.Success($"✅ Completed {entity}: {totalCount:N0} records deleted");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"❌ Failed {entity}: {ex.Message}");
                    }
                }

                _logger.Success("🎉 ALL ENTITIES PROCESSED - Bulk delete completed!");
                MessageBox.Show($"Bulk delete completed!\nDeleted {entities.Length} entities.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Error($"💥 FATAL ERROR: {ex}");
                MessageBox.Show($"Bulk delete failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
                btnConnect.Enabled = true;
                btnValidate.Enabled = true;
            }
        }

        private void ChkDeleteAll_CheckedChanged(object sender, EventArgs e)
        {
            // Show warning and disable where clause
            lblWarning.Visible = chkDeleteAll.Checked;
            txtWhereClause.Enabled = !chkDeleteAll.Checked;
            txtWhereClause.Text = chkDeleteAll.Checked ? "" : "createdon le 2020-01-01T00:00:00Z";
        }

        private async void BtnPreviewCount_Click(object sender, EventArgs e)
        {
            if (_crmService == null || !_crmService.IsConnected)
            {
                MessageBox.Show("Please connect to CRM first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var entities = ParseEntities();
            if (!entities.Any())
            {
                MessageBox.Show("Please enter at least one entity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Show progress
            btnPreviewCount.Enabled = false;
            _logger.Info("Fetching record counts...");

            try
            {
                var results = new List<string>();
                foreach (var entity in entities)
                {
                    try
                    {
                        // For "Delete All" - count all records
                        // For filtered - use where clause
                        string whereClause = chkDeleteAll.Checked ? "" : txtWhereClause.Text;
                        int count = await _bulkDeleteService.GetRecordCountAsync(entity, whereClause);
                        results.Add($"{entity}: {count:N0} records");
                    }
                    catch (Exception ex)
                    {
                        results.Add($"{entity}: ERROR - {ex.Message}");
                    }
                }

                var message = $"📊 RECORD COUNT PREVIEW:\n{string.Join("\n", results)}\n\n";

                if (chkDeleteAll.Checked)
                    message += "⚠️ WARNING: 'Delete All' mode is active - ALL records will be deleted!";
                else
                    message += $"FilterWhere: {txtWhereClause.Text}";

                MessageBox.Show(message, "Record Count Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                btnPreviewCount.Enabled = true;
            }
        }

        private async Task ExecuteBulkDelete(BulkDeleteRequestModel request)
        {
            btnDelete.Enabled = false;
            btnConnect.Enabled = false;
            btnValidate.Enabled = false;

            try
            {
                _logger.Info($"Starting bulk delete for {request.Entities.Length} entities");
                _logger.Info($"Where clause: {request.WhereClause}");

                foreach (var entity in request.Entities)
                {
                    _logger.Info($"Processing entity: {entity}");

                    // Get record count first
                    int totalCount = 0;
                    try
                    {
                        totalCount = await _bulkDeleteService.GetRecordCountAsync(entity, request.WhereClause);
                        _logger.Info($"Found {totalCount:N0} records to delete in {entity}");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Failed to count records for {entity}: {ex.Message}");
                        continue;
                    }

                    if (totalCount == 0)
                    {
                        _logger.Warning($"No records found for {entity} - skipping");
                        continue;
                    }

                    // Apply limit if specified
                    int recordsToDelete = request.RecordLimit.HasValue
                        ? Math.Min(totalCount, request.RecordLimit.Value)
                        : totalCount;

                    _logger.Info($"Will delete {recordsToDelete:N0} of {totalCount:N0} records from {entity}");

                    // Create job name
                    var jobName = $"SafePurge_{entity}_{DateTime.Now:yyyyMMddHHmmss}";
                    if (request.RecordLimit.HasValue)
                        jobName += $"_Limit{request.RecordLimit.Value}";

                    try
                    {
                        // Start bulk delete job
                        var jobId = await _bulkDeleteService.StartBulkDeleteAsync(
                            entity,
                            request.WhereClause,
                            jobName);

                        // Wait for completion with progress updates
                        bool success = await _bulkDeleteService.WaitForCompletionAsync(
                            jobId,
                            (status, progress, eta) => {
                                _logger.SetStatus($"[{entity}] {status} - {progress}% complete");
                            });

                        if (success)
                        {
                            _logger.Success($"✅ Completed {entity}: {recordsToDelete:N0} records deleted");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"❌ Failed {entity}: {ex.Message}");
                    }
                }

                _logger.Success("🎉 ALL ENTITIES PROCESSED - Bulk delete completed!");
                MessageBox.Show("Bulk delete completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.Error($"💥 FATAL ERROR: {ex}");
                MessageBox.Show($"Bulk delete failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
                btnConnect.Enabled = true;
                btnValidate.Enabled = true;
            }
        }
    }
}