using System;
using System.Security.Principal;
using System.Collections.Generic;
using Microsoft.ReportingServices.Interfaces;

namespace CustomSSRSAuth
{
    // Authentication extension used by SSRS
    public class CustomSecurity : IAuthenticationExtension2
    {
        public string LocalizedName => "ThirdPartyAuth";

        public void SetConfiguration(string configuration) { }

        // SSRS calls LogonUser but for third-party auth we allow callback to set identity
        public bool LogonUser(string username, string password, out string authority)
        {
            authority = null;
            // External provider authenticates the user. SSRS will accept identity set via GetUserInfo.
            return true;
        }

        public void GetUserInfo(out IIdentity identity, out IntPtr userToken)
        {
            var user = AuthState.CurrentUser ?? string.Empty;
            identity = new GenericIdentity(user);
            userToken = IntPtr.Zero;
        }

        public bool IsValidPrincipalName(string principalName) => true;
    }

    // Simple static state to hold the current authenticated user and roles.
    // NOTE: This is a simplistic approach for demo. In production use a secure store (cache, DB, encrypted cookie).
    public static class AuthState
    {
        public static string CurrentUser = "";
        public static List<string> CurrentRoles = new List<string>();
    }
}
