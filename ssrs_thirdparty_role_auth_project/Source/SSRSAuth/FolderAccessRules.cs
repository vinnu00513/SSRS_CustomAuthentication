using System;
using System.Collections.Generic;
using System.Linq;

namespace CustomSSRSAuth
{
    public class FolderAccessRules
    {
        // Map SSRS folder -> allowed roles
        private Dictionary<string, List<string>> RoleMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "/Sales",   new List<string> { "Sales.Read", "Sales.Admin", "sales_team" } },
            { "/Finance", new List<string> { "Finance.Read", "Finance.Admin", "finance_team" } },
            { "/HR",      new List<string> { "HR.Read", "hr_team" } },
            { "/Admin",   new List<string> { "Admin", "SuperAdmin" } }
        };

        public bool HasFolderAccess(string user, List<string> roles, string folderPath, string requiredPermission)
        {
            if (string.IsNullOrEmpty(folderPath)) return false;

            foreach (var entry in RoleMap)
            {
                if (folderPath.StartsWith(entry.Key, StringComparison.OrdinalIgnoreCase))
                {
                    if (roles == null) return false;
                    // If any role matches allowed roles -> grant
                    if (roles.Any(r => entry.Value.Contains(r, StringComparer.OrdinalIgnoreCase)))
                        return true;
                }
            }

            return false;
        }
    }
}
