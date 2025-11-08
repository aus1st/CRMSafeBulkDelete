using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;

namespace CRMSafeBulkDelete.Validators
{
    public class EntityValidator : IEntityValidator
    {
        // 🛡️ DANGEROUS SYSTEM ENTITIES - NEVER ALLOW DELETION
        private static readonly HashSet<string> DangerousEntities = new(StringComparer.OrdinalIgnoreCase)
        {
            // Core system tables
            "organization",
            "systemuser",
            "role",
            "team",
            "businessunit",
            "fieldpermission",
            "privilege",
            "sdkmessage",
            "sdkmessageprocessingstep",

            // Configuration tables
            "entitymap",
            "attributemap",
            "organizationstatistic",
            "subscription",
            "replicationbacklog",
            "internalcatalog",
            "solution",
            "solutioncomponent",
            "publisher",

            // Security & integration
            "teamtemplate",
            "rolemapping",
            "hierarchyrules",
            "integrationstatus",
            "expirationdate",
            "featurecontrol",

            // Async & infrastructure
            "asyncoperation",
            "workflow",
            "workflowlog",
            "processsession",
            "processstage",
            "processtrigger",

            // Base tables that should never be deleted directly
            "organizationbase",
            "systemuserbase",
            "rolebase",
            "teambase",
            "businessunitbase",
            "fieldpermissionbase",
            "privilegebase"
        };

        public bool IsEntitySafe(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
                return false;

            var cleanName = entityName.Trim().ToLowerInvariant();

            // Remove "base" suffix if present (common in SQL scripts)
            if (cleanName.EndsWith("base"))
                cleanName = cleanName.Substring(0, cleanName.Length - 4);

            return !DangerousEntities.Contains(cleanName);
        }

        public IEnumerable<string> GetDangerousEntities()
        {
            return DangerousEntities.OrderBy(x => x);
        }
    }
}