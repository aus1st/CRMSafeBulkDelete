using System;
using System.Threading.Tasks;
using CRMSafeBulkDelete.Models;

namespace CRMSafeBulkDelete.Services
{
    public interface IBulkDeleteService
    {
        Task<Guid> StartBulkDeleteAsync(string entityName, string whereClause, string jobName);
        Task<bool> WaitForCompletionAsync(Guid jobId, Action<string, int, int> progressCallback);
        Task<int> GetRecordCountAsync(string entityName, string whereClause);
    }
}