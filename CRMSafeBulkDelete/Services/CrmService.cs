using System;
using System.Configuration;
using System.ServiceModel.Description;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Client;
using CRMSafeBulkDelete.Logging;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;

namespace CRMSafeBulkDelete.Services
{
    public class CrmService : ICrmService
    {
        private OrganizationServiceProxy _proxy;
        private readonly ILogger _logger;

        public CrmService(ILogger logger)
        {
            _logger = logger;
        }

        public bool IsConnected => _proxy != null;

        // ✅ FIXED: Safe org name retrieval for on-prem SDK
        public string OrganizationName
        {
            get
            {
                if (_proxy == null) return "Not Connected";
                try
                {
                    // Use WhoAmI + organization query (safe for all SDK versions)
                    var whoAmI = (WhoAmIResponse)_proxy.Execute(new WhoAmIRequest());
                    var org = _proxy.Retrieve("organization", whoAmI.OrganizationId, new ColumnSet("name"));
                    return org.GetAttributeValue<string>("name") ?? "CRM Organization";
                }
                catch
                {
                    return "Connected";
                }
            }
        }

        public IOrganizationService OrganizationService => _proxy;

        // ✅ Uses YOUR working connection method
        public bool Connect(string dummy = null)
        {
            try
            {
                _logger.Info("Connecting to On-Premises CRM...");

                var crmUrl = ConfigurationManager.AppSettings["CrmUrl"];
                var username = ConfigurationManager.AppSettings["CrmUsername"];
                var password = ConfigurationManager.AppSettings["CrmPassword"];
                var domain = ConfigurationManager.AppSettings["CrmDomain"];

                if (string.IsNullOrWhiteSpace(crmUrl))
                    throw new ConfigurationErrorsException("CrmUrl missing in App.config");

                var organizationUri = new Uri(crmUrl.TrimEnd('/') + "/XRMServices/2011/Organization.svc");
                _logger.Info($"Endpoint: {organizationUri}");

                var credentials = new ClientCredentials();
                //credentials.Windows.ClientCredential = new System.Net.NetworkCredential(username, password, domain);
                credentials.Windows.ClientCredential = new System.Net.NetworkCredential(username, password);

                _proxy = new OrganizationServiceProxy(organizationUri, null, credentials, null);
                _proxy.EnableProxyTypes(); // Required for early-bound, safe for late-bound

                // ✅ Validate connection
                _proxy.Execute(new WhoAmIRequest());
                _logger.Success($"✅ Connected to: {OrganizationName}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"❌ Connection failed: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _proxy?.Dispose();
        }
    }
}