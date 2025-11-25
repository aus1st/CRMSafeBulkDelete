using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using System;
using System.Threading.Tasks;
using CRMSafeBulkDelete.Logging;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;

namespace CRMSafeBulkDelete.Services
{
    public class BulkDeleteService : IBulkDeleteService
    {
        private readonly ICrmService _crmService;
        private readonly ILogger _logger;

        public BulkDeleteService(ICrmService crmService, ILogger logger)
        {
            _crmService = crmService;
            _logger = logger;
        }

        //public async Task<int> GetRecordCountAsync(string entityName, string whereClause)
        //{
        //    try
        //    {
        //        // ✅ Build query — no ColumnSet needed
        //        var query = new QueryExpression(entityName)
        //        {
        //            // Only fetch IDs (minimal data)
        //            ColumnSet = new ColumnSet(), // "$"{entityName}id"" is safer than PK; any column works
        //            PageInfo = new PagingInfo
        //            {
        //                //Count = 5000,       // Batch size
        //                Count = 1,
        //                PageNumber = 1,
        //                ReturnTotalRecordCount = true // ✅ KEY: Get total count without fetching all
        //            }
        //        };

        //        if (!string.IsNullOrWhiteSpace(whereClause))
        //        {
        //            AddConditionToQuery(query.Criteria, whereClause);
        //        }

        //        // Execute — only first page, but returns total count
        //        var result = await Task.Run(()=> _crmService.OrganizationService.RetrieveMultiple(query));

        //        _logger.Info($"Fetched {result.Entities.Count} of {result.TotalRecordCount} records for {entityName}");
        //        return result.TotalRecordCount;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.Error($"Error counting records for {entityName}: {ex.Message}");
        //        throw;
        //    }
        //}

        private string GetPrimaryKeyAttribute(string entityLogicalName)
        {
            var request = new RetrieveEntityRequest
            {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Entity
            };

            var response = (RetrieveEntityResponse)_crmService.OrganizationService.Execute(request);
            return response.EntityMetadata.PrimaryIdAttribute; // ✅ e.g., "emailid" → "activityid", "accountid" → "accountid"
        }

        public async Task<int> GetRecordCountAsync(string entityName, string whereClause)
        {
            try
            {
                var pk = GetPrimaryKeyAttribute(entityName);

                var fetchXml = $@"
                                    <fetch aggregate='true'>
                                     <entity name='{entityName}'>
                                     <attribute name='{pk}' alias='total' aggregate='count' />
                                     {BuildFetchXmlFilter(whereClause)}
                                      </entity>
                                        </fetch>";

                var result = await Task.Run(() => _crmService
                            .OrganizationService.RetrieveMultiple(new FetchExpression(fetchXml)));
                int count = 0;
                if (result.Entities !=null && result.Entities.Count > 0)
                {
                    var aliased = result.Entities[0].GetAttributeValue<AliasedValue>("total");
                    count = (int?)(aliased?.Value) ?? 0;
                }

                _logger.Info($"Fetched {result.Entities.Count} of {result.TotalRecordCount} records for {entityName}");
                //return result.TotalRecordCount;
                return count;

                // ✅ Build query — no ColumnSet needed
                //var query = new QueryExpression(entityName)
                //{
                //    // Only fetch IDs (minimal data)
                //    ColumnSet = new ColumnSet(), // "$"{entityName}id"" is safer than PK; any column works
                //    PageInfo = new PagingInfo
                //    {
                //        //Count = 5000,       // Batch size
                //        Count = 1,
                //        PageNumber = 1,
                //        ReturnTotalRecordCount = true // ✅ KEY: Get total count without fetching all
                //    }
                //};

                //if (!string.IsNullOrWhiteSpace(whereClause))
                //{
                //    AddConditionToQuery(query.Criteria, whereClause);
                //}

                //// Execute — only first page, but returns total count
                //var result = await Task.Run(() => _crmService.OrganizationService.RetrieveMultiple(query));

                //_logger.Info($"Fetched {result.Entities.Count} of {result.TotalRecordCount} records for {entityName}");
                //return result.TotalRecordCount;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error counting records for {entityName}: {ex.Message}");
                throw;
            }
        }



        // In StartBulkDeleteAsync method:
        public async Task<Guid> StartBulkDeleteAsync(string entityName, string whereClause, string jobName)
        {
            try
            {
                // ✅ Build query - empty whereClause = delete all
                var query = new QueryExpression(entityName);

                // Only add conditions if whereClause is provided
                if (!string.IsNullOrWhiteSpace(whereClause))
                {
                    AddConditionToQuery(query.Criteria, whereClause);
                }


                //{
                //    ColumnSet = new ColumnSet("id")
                //};


                // If whereClause is empty/blank → query has no conditions = delete all

                var request = new BulkDeleteRequest
                {
                    QuerySet = new[] { query },                 
                    StartDateTime = DateTime.Now,                
                    RecurrencePattern = string.Empty,            
                    SendEmailNotification = false,               
                    JobName = jobName,                          
                    ToRecipients = new Guid[0],                 
                    CCRecipients = new Guid[0]                  
                };

                var response = await Task.Run(() => (BulkDeleteResponse)_crmService.OrganizationService.Execute(request));
                _logger.Success($"Bulk delete job created: {response.JobId}");
                return response.JobId;
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to start bulk delete for {entityName}: {ex.Message}");
                //_logger.Error($"Bulk delete failed: {ex.Message}");
                throw;
            }
        }

        private Guid GetUserIdByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Guid.Empty;

            var query = new QueryExpression("systemuser")
            {
                ColumnSet = new ColumnSet("systemuserid"),
                Criteria = new FilterExpression
                {
                    Conditions =
            {
                new ConditionExpression("internalemailaddress", ConditionOperator.Equal, email)
            }
                },
                TopCount = 1
            };

            var users = _crmService.OrganizationService.RetrieveMultiple(query);
            return users.Entities.Count > 0
                ? users.Entities[0].Id
                : throw new ArgumentException($"User with email {email} not found");
        }
        private void AddConditionToQuery(FilterExpression filter, string odataClause)
        {
            var parts = odataClause.Split(new[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
                throw new ArgumentException("Invalid where clause format");

            var field = parts[0];
            var op = parts[1].ToLower();
            var value = parts[2];

            ConditionOperator crmOp;
            object crmValue;

            switch (op)
            {
                case "eq": crmOp = ConditionOperator.Equal; crmValue = value; break;
                case "ne": crmOp = ConditionOperator.NotEqual; crmValue = value; break;
                case "le":
                    crmOp = ConditionOperator.LessThan;
                    crmValue = DateTime.Parse(value); break;
                case "ge":
                    crmOp = ConditionOperator.GreaterThan;
                    crmValue = DateTime.Parse(value); break;
                case "lt":
                    crmOp = ConditionOperator.LessThan;
                    crmValue = DateTime.Parse(value); break;
                case "gt":
                    crmOp = ConditionOperator.GreaterThan;
                    crmValue = DateTime.Parse(value); break;
                default: throw new ArgumentException($"Unsupported operator: {op}");
            }

            filter.AddCondition(field, crmOp, crmValue);
        }

        public async Task<bool> WaitForCompletionAsync(Guid jobId, Action<string, int, int> progressCallback)
        {
            const int pollIntervalMs = 30000; // 30 seconds
            var maxWaitTime = await Task.Run(() => TimeSpan.FromHours(4));
            var startTime = await Task.Run(() => DateTime.Now);

            while (DateTime.Now - startTime < maxWaitTime)
            {
                try
                {
                    // ✅ Only retrieve STANDARD attributes (no 'progress')
                    var job = _crmService.OrganizationService.Retrieve("asyncoperation", jobId,
                        new ColumnSet("statuscode", "completedon", "friendlymessage"));

                    var status = job.GetAttributeValue<OptionSetValue>("statuscode")?.Value;

                    string statusText = GetStatusText(status);

                    // ✅ No progress % — just status
                    progressCallback?.Invoke(statusText, 0, 0); // 0 = unknown progress

                    if (status == 10) // Succeeded
                    {
                        _logger.Success($"Job {jobId} completed successfully");
                        return true;
                    }
                    if (status == 31) // Failed
                    {
                        var errorMessage = job.GetAttributeValue<string>("friendlymessage")
                                           ?? "Unknown error";
                        _logger.Error($"Job {jobId} failed: {errorMessage}");
                        throw new Exception($"Bulk delete failed: {errorMessage}");
                    }

                    await Task.Delay(pollIntervalMs);
                }
                catch (Exception ex)
                {
                    _logger.Warning($"Error polling job status: {ex.Message}");
                    await Task.Delay(pollIntervalMs / 2);
                }
            }

            throw new TimeoutException($"Bulk delete job {jobId} timed out after 4 hours");
        }

        private string BuildFetchXmlFilter(string whereClause)
        {
            if (string.IsNullOrWhiteSpace(whereClause))
                return string.Empty;

            try
            {
                var parts = whereClause.Split(new[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3)
                    return string.Empty;

                var field = parts[0].ToLower();
                var op = parts[1].ToLower();
                var value = parts[2];

                string crmOp, crmValue;

                if (DateTime.TryParse(value, out DateTime dateValue))
                {
                    switch (op)
                    {
                        case "le":
                            crmOp = "on-or-before";
                            crmValue = $"{dateValue:yyyy-MM-ddTHH:mm:ssZ}"; break;
                        case "ge":
                            crmOp = "on-or-after";
                            crmValue = $"{dateValue:yyyy-MM-ddTHH:mm:ssZ}"; break;
                        case "eq":
                            crmOp = "on";
                            crmValue = $"{dateValue:yyyy-MM-dd}"; break;
                        default: return string.Empty;
                    }
                }
                else
                {
                    switch (op)
                    {
                        case "eq": crmOp = "eq"; break;
                        case "ne": crmOp = "ne"; break;
                        default: return string.Empty;
                    }
                    crmValue = value; // Don't quote numbers
                }

                return $"<filter><condition attribute='{field}' operator='{crmOp}' value='{crmValue}' /></filter>";
            }
            catch (Exception ex)
            {
                _logger.Warning($"Error parsing where clause '{whereClause}': {ex.Message}");
                return string.Empty;
            }
        }

        private string GetStatusText(int? status)
        {
            return status switch
            {
                0 => "Waiting for Resources",
                10 => "Succeeded",
                20 => "Waiting",
                30 => "In Progress",
                31 => "Failed",
                32 => "Pausing",
                33 => "Canceling",
                34 => "Canceled",
                null => "Unknown",
                _ => $"Status {status}"
            };
        }
    }
}