# SSRS Third-Party Authentication + Role-based Authorization (Sample)

This sample provides a ready-to-build Visual Studio project (Class Library targeting .NET Framework 4.8)
that implements:

- Custom authentication extension (IAuthenticationExtension2)
- Custom authorization extension (IAuthorizationExtension)
- Logon.aspx -> redirects to third-party OIDC provider
- Callback.aspx -> exchanges code for tokens and extracts roles from id_token (JWT)
- Folder-level access mapping based on roles present in the token

**Important (Production notes)**
- This project is a simplified demo. For production:
  - Validate JWT signatures and issuer using proper libraries (e.g., Microsoft.IdentityModel)
  - Use secure, shared storage for auth state (avoid static variables in multi-instance scenarios)
  - Protect secrets (client_secret) and use certificate-based auth where possible
  - Harden error handling and logging
  - Ensure HTTPS for all endpoints and configure redirect URIs correctly
  - Add appropriate permissions in RSSrvPolicy.config for the assembly

**How to use**
1. Open `Source/SSRSAuth/SSRSAuth.csproj` in Visual Studio (make sure .NET Framework 4.8 is installed).
2. Set correct values in Pages/Logon.aspx.cs and Pages/Callback.aspx.cs (tenant, client id/secret, endpoints).
3. Build the project and copy the produced DLL to your SSRS ReportServer `bin` folder and the ASPX pages into `ReportServer\Pages`.
4. Update `RSReportServer.config` to register CustomSecurity and CustomAuthorization and set LogonPage to `Logon.aspx`.
5. Restart SSRS service.

