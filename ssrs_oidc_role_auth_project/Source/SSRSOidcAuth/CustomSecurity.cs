using System;
using System.Security.Principal;
using Microsoft.ReportingServices.Interfaces;

namespace SSRSOidcAuth
{
    // IAuthenticationExtension2 implementation for SSRS
    public class CustomSecurity : IAuthenticationExtension2
    {
        public string LocalizedName => "OIDC Third-Party Auth";

        public void SetConfiguration(string configuration) { }

        // SSRS calls LogonUser for interactive logon; we accept external auth
        public bool LogonUser(string username, string password, out string authority)
        {
            authority = null;
            // Authentication handled by OIDC provider; LogonUser is not used in this flow.
            return true;
        }

        public void GetUserInfo(out IIdentity identity, out IntPtr userToken)
        {
            var user = AuthState.CurrentUser ?? String.Empty;
            identity = new GenericIdentity(user);
            userToken = IntPtr.Zero;
        }

        public bool IsValidPrincipalName(string principalName) => true;
    }

    // Simple in-memory auth state used by Demo; replace with distributed cache or DB in production.
    public static class AuthState
    {
        public static string CurrentUser = "";
        public static System.Collections.Generic.List<string> CurrentRoles = new System.Collections.Generic.List<string>();
    }
}
