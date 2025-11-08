using Microsoft.Xrm.Sdk;
using System;

namespace CRMSafeBulkDelete.Services
{
    public interface ICrmService : IDisposable
    {
        bool IsConnected { get; }
        string OrganizationName { get; }
        IOrganizationService OrganizationService { get; }
        bool Connect(string crmUrl);
    }
}