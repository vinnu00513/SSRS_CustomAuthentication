using System;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.Script.Serialization;
using System.IdentityModel.Tokens.Jwt;

namespace CustomSSRSAuth.Pages
{
    public partial class Callback : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // This is a simplified example:
            // 1) Exchange authorization code for token
            // 2) Decode id_token (JWT) and extract username and roles/groups
            // NOTE: Replace token endpoint, client secret, and add HTTPS + proper validation in production.

            string code = Request.QueryString["code"];
            if (string.IsNullOrEmpty(code))
            {
                Response.Write("No code received.");
                return;
            }

            var tokenEndpoint = "https://login.microsoftonline.com/<TENANT_ID>/oauth2/v2.0/token";
            var clientId = "<CLIENT_ID>";
            var clientSecret = "<CLIENT_SECRET>";
            var redirectUri = "https://your-ssrs-host/ReportServer/Pages/Callback.aspx";

            using (var client = new WebClient())
            {
                var data = new System.Collections.Specialized.NameValueCollection();
                data["client_id"] = clientId;
                data["client_secret"] = clientSecret;
                data["grant_type"] = "authorization_code";
                data["code"] = code;
                data["redirect_uri"] = redirectUri;

                byte[] resp = client.UploadValues(tokenEndpoint, "POST", data);
                string json = System.Text.Encoding.UTF8.GetString(resp);
                var js = new JavaScriptSerializer();
                var obj = js.Deserialize<Dictionary<string, object>>(json);

                if (!obj.ContainsKey("id_token"))
                {
                    Response.Write("id_token not found in token response.");
                    return;
                }

                string idToken = obj["id_token"].ToString();

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(idToken);

                // Extract username (provider-specific claim)
                string username = jwt.Payload.ContainsKey("preferred_username") ? jwt.Payload["preferred_username"].ToString() :
                                  jwt.Payload.ContainsKey("email") ? jwt.Payload["email"].ToString() :
                                  jwt.Payload.ContainsKey("upn") ? jwt.Payload["upn"].ToString() : "unknown";

                // Extract roles/groups (provider dependent)
                var roles = new List<string>();
                if (jwt.Payload.ContainsKey("roles"))
                {
                    var arr = jwt.Payload["roles"] as Newtonsoft.Json.Linq.JArray;
                    if (arr != null) roles.AddRange(arr.Select(x => x.ToString()));
                }
                if (jwt.Payload.ContainsKey("groups"))
                {
                    var arr = jwt.Payload["groups"] as Newtonsoft.Json.Linq.JArray;
                    if (arr != null) roles.AddRange(arr.Select(x => x.ToString()));
                }
                // Keycloak uses realm_access.roles
                if (jwt.Payload.ContainsKey("realm_access"))
                {
                    try
                    {
                        var realm = jwt.Payload["realm_access"] as Newtonsoft.Json.Linq.JObject;
                        if (realm != null && realm["roles"] is Newtonsoft.Json.Linq.JArray ra)
                        {
                            roles.AddRange(ra.Select(x => x.ToString()));
                        }
                    }
                    catch { }
                }

                // Store into shared state for SSRS extension to read.
                CustomSSRSAuth.AuthState.CurrentUser = username;
                CustomSSRSAuth.AuthState.CurrentRoles = roles;

                // Redirect back to Reports portal
                Response.Redirect("/Reports");
            }
        }
    }
}
