using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.Script.Serialization;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace SSRSOidcAuth.Pages
{
    public class Callback : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string code = Request.QueryString["code"];
            if (string.IsNullOrEmpty(code))
            {
                Response.Write("No authorization code received.");
                return;
            }

            // Replace with your OIDC provider's token endpoint and client credentials
            var tokenEndpoint = "https://<OIDC_PROVIDER>/token";
            var clientId = "<CLIENT_ID>";
            var clientSecret = "<CLIENT_SECRET>";
            var redirectUri = "https://your-ssrs-host/ReportServer/Pages/Callback.aspx";

            using (var client = new WebClient())
            {
                var data = new System.Collections.Specialized.NameValueCollection();
                data["grant_type"] = "authorization_code";
                data["code"] = code;
                data["redirect_uri"] = redirectUri;
                data["client_id"] = clientId;
                data["client_secret"] = clientSecret;

                byte[] resp = client.UploadValues(tokenEndpoint, "POST", data);
                string json = Encoding.UTF8.GetString(resp);

                var js = new JavaScriptSerializer();
                var obj = js.Deserialize<Dictionary<string, object>>(json);

                if (!obj.ContainsKey("id_token"))
                {
                    Response.Write("id_token not present in token response.");
                    return;
                }

                string idToken = obj["id_token"].ToString();

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(idToken);

                // Extract username - provider-specific claim names handled generically
                string username = "unknown";
                if (jwt.Payload.ContainsKey("preferred_username")) username = jwt.Payload["preferred_username"].ToString();
                else if (jwt.Payload.ContainsKey("email")) username = jwt.Payload["email"].ToString();
                else if (jwt.Payload.ContainsKey("upn")) username = jwt.Payload["upn"].ToString();

                // Extract roles/groups from common claim names
                var roles = new List<string>();

                if (jwt.Payload.ContainsKey("roles"))
                {
                    try
                    {
                        var arr = jwt.Payload["roles"] as System.Collections.IEnumerable;
                        foreach (var v in arr) roles.Add(v.ToString());
                    }
                    catch { }
                }
                if (jwt.Payload.ContainsKey("groups"))
                {
                    try
                    {
                        var arr = jwt.Payload["groups"] as System.Collections.IEnumerable;
                        foreach (var v in arr) roles.Add(v.ToString());
                    }
                    catch { }
                }
                // Keycloak style: realm_access.roles
                if (jwt.Payload.ContainsKey("realm_access"))
                {
                    try
                    {
                        var realm = jwt.Payload["realm_access"] as System.Collections.Generic.Dictionary<string, object>;
                        if (realm != null && realm.ContainsKey("roles"))
                        {
                            var arr = realm["roles"] as System.Collections.IEnumerable;
                            foreach (var v in arr) roles.Add(v.ToString());
                        }
                    }
                    catch { }
                }

                // Normalize roles to lowercase for matching
                var normalized = roles.Select(r => r.ToString().Trim().ToLowerInvariant()).Distinct().ToList();

                // Store in auth state
                SSRSOidcAuth.AuthState.CurrentUser = username;
                SSRSOidcAuth.AuthState.CurrentRoles = normalized;

                // Redirect back to Reports portal
                Response.Redirect("/Reports");
            }
        }
    }
}
