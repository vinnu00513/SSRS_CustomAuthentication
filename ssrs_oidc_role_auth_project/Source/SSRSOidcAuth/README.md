# SSRS OIDC Authentication + Role-based Authorization (Generic OIDC)

This project is a ready-to-build Visual Studio Class Library targeting .NET Framework 4.8.
It implements:
- IAuthenticationExtension2 (CustomSecurity)
- IAuthorizationExtension (CustomAuthorization)
- Logon.aspx (redirects users to the OIDC provider)
- Callback.aspx (exchanges code for tokens, extracts roles from id_token)
- FolderAccessRules (map roles -> SSRS folders)
- AuthState (in-memory demo state; replace with distributed store in prod)

**Placeholders to replace before building/deploying**
- <OIDC_PROVIDER> : your provider's base URL for authorize/token endpoints
- <CLIENT_ID>, <CLIENT_SECRET>
- https://your-ssrs-host/ReportServer/Pages/Callback.aspx redirect URI
- Update RoleMap in FolderAccessRules.cs to match your folder/role policy

**Important Production Notes**
- Validate id_token signature, issuer, audience using Microsoft.IdentityModel packages.
- Protect client secrets and consider using confidential client with certificate.
- Use a distributed cache (Redis, Memcached) or encrypted cookie to persist auth state across multiple SSRS nodes.
- Update RSSrvPolicy.config to grant FullTrust to the assembly.
- Ensure ASPX pages are copied to ReportServer\Pages and DLL to ReportServer\bin.
- Test thoroughly in a non-production environment first.
