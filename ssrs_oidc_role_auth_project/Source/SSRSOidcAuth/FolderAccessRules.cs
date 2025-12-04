using System;
using System.Collections.Generic;
using System.Linq;

namespace SSRSOidcAuth
{
    public class FolderAccessRules
    {
        // Map SSRS folder -> allowed roles (case-insensitive)
        private Dictionary<string, List<string>> RoleMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "/Sales",   new List<string> { "sales.read", "sales.admin", "sales_team" } },
            { "/Finance", new List<string> { "finance.read", "finance.admin", "finance_team" } },
            { "/HR",      new List<string> { "hr.read", "hr_team" } },
            { "/Admin",   new List<string> { "admin", "superadmin" } }
        };

        public bool HasFolderAccess(string user, List<string> roles, string folderPath, string requiredPermission)
        {
            if (string.IsNullOrEmpty(folderPath)) return false;
            if (roles == null || roles.Count == 0) return false;

            foreach (var entry in RoleMap)
            {
                if (folderPath.StartsWith(entry.Key, StringComparison.OrdinalIgnoreCase))
                {
                    if (roles.Any(r => entry.Value.Contains(r, StringComparer.OrdinalIgnoreCase)))
                        return true;
                }
            }
            return false;
        }
    }
}
