using System;

namespace CRMSafeBulkDelete.Models
{
    public class BulkDeleteRequestModel
    {
        public string[] Entities { get; set; } = Array.Empty<string>();
        public string WhereClause { get; set; } = string.Empty;
        public int? RecordLimit { get; set; }
        public string NotificationEmail { get; set; } = string.Empty;
    }
}