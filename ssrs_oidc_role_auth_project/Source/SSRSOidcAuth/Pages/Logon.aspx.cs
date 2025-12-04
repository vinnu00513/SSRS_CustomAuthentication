using System;
using System.Web;
using System.Web.UI;

namespace SSRSOidcAuth.Pages
{
    public class Logon : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Replace these placeholders with your OIDC provider's values
            var authorizeEndpoint = "https://<OIDC_PROVIDER>/authorize";
            var clientId = "<CLIENT_ID>";
            var redirectUri = HttpUtility.UrlEncode("https://your-ssrs-host/ReportServer/Pages/Callback.aspx");
            var scope = HttpUtility.UrlEncode("openid profile email roles groups");

            // Use response_type=code for Authorization Code flow
            var authUrl = $"{authorizeEndpoint}?client_id={clientId}&response_type=code&redirect_uri={redirectUri}&scope={scope}";

            Response.Redirect(authUrl);
        }
    }
}
