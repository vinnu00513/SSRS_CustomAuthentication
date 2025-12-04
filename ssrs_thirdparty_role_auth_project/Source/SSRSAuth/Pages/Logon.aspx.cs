using System;
using System.Web;
using System.Web.UI;

namespace CustomSSRSAuth.Pages
{
    public partial class Logon : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Replace placeholders with your provider's authorize URL and client values.
            // Example for Azure AD OIDC authorization endpoint:
            var authorizeUrl = "https://login.microsoftonline.com/<TENANT_ID>/oauth2/v2.0/authorize";
            var clientId = "<CLIENT_ID>";
            var redirectUri = HttpUtility.UrlEncode("https://your-ssrs-host/ReportServer/Pages/Callback.aspx");
            var scope = HttpUtility.UrlEncode("openid profile email");

            var authUrl = $"{authorizeUrl}?client_id={clientId}&response_type=code&redirect_uri={redirectUri}&scope={scope}";

            Response.Redirect(authUrl);
        }
    }
}
