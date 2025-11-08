using System.Collections.Generic;

namespace CRMSafeBulkDelete.Validators
{
    public interface IEntityValidator
    {
        bool IsEntitySafe(string entityName);
        IEnumerable<string> GetDangerousEntities();
    }
}