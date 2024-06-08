using System.Net.Http.Headers;
using System.Text.Json;

namespace PuestoDeVentas.BL
{
    public class GoogleAuthService
    {
        private static readonly string clientId = "TU_CLIENT_ID";
        private static readonly string clientSecret = "TU_CLIENT_SECRET";
        private static readonly string redirectUri = "http://localhost:5000/signin-google";

        public string GetGoogleLoginUrl()
        {
            var state = Guid.NewGuid().ToString("N");
            var url = "https://accounts.google.com/o/oauth2/v2/auth" +
                      "?response_type=code" +
                      "&scope=openid%20email%20profile" +
                      "&redirect_uri=" + Uri.EscapeDataString(redirectUri) +
                      "&client_id=" + clientId +
                      "&state=" + state;

            return url;
        }

        public async Task<string> GetGoogleAccessTokenAsync(string code)
        {
            using (var client = new HttpClient())
            {
                var values = new Dictionary<string, string>
                {
                    { "code", code },
                    { "client_id", clientId },
                    { "client_secret", clientSecret },
                    { "redirect_uri", redirectUri },
                    { "grant_type", "authorization_code" }
                };

                var content = new FormUrlEncodedContent(values);
                var response = await client.PostAsync("https://oauth2.googleapis.com/token", content);
                var responseString = await response.Content.ReadAsStringAsync();

                var responseJson = JsonDocument.Parse(responseString);
                var accessToken = responseJson.RootElement.GetProperty("access_token").GetString();

                return accessToken;
            }
        }

        public async Task<string> GetGoogleUserProfileAsync(string accessToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = await client.GetAsync("https://www.googleapis.com/oauth2/v2/userinfo");
                var responseString = await response.Content.ReadAsStringAsync();

                return responseString;
            }
        }
    }
}

