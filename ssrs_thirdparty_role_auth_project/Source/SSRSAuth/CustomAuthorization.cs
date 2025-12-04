using System;
using System.Collections.Generic;
using Microsoft.ReportingServices.Interfaces;

namespace CustomSSRSAuth
{
    public class CustomAuthorization : IAuthorizationExtension
    {
        private FolderAccessRules rules = new FolderAccessRules();

        // Called for item/folder access checks
        public bool CheckAccess(string userName, IntPtr userToken, string itemType, string itemName, string itemPath, string requiredPermission)
        {
            return rules.HasFolderAccess(userName, AuthState.CurrentRoles, itemPath, requiredPermission);
        }

        // Called for site-level checks (e.g., viewing /Reports home)
        public bool CheckAccess(string userName, IntPtr userToken, string requiredPermission)
        {
            // Allow all authenticated users to view portal; modify as needed.
            return !string.IsNullOrEmpty(AuthState.CurrentUser);
        }
    }
}
