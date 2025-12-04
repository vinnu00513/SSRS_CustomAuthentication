using System;
using System.Collections.Generic;
using Microsoft.ReportingServices.Interfaces;

namespace SSRSOidcAuth
{
    public class CustomAuthorization : IAuthorizationExtension
    {
        private FolderAccessRules rules = new FolderAccessRules();

        // Item/folder access check
        public bool CheckAccess(string userName, IntPtr userToken, string itemType, string itemName, string itemPath, string requiredPermission)
        {
            return rules.HasFolderAccess(userName, AuthState.CurrentRoles, itemPath, requiredPermission);
        }

        // Site level checks (e.g., homepage)
        public bool CheckAccess(string userName, IntPtr userToken, string requiredPermission)
        {
            return !string.IsNullOrEmpty(AuthState.CurrentUser);
        }
    }
}
