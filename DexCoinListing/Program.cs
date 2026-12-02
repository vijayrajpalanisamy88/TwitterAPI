using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DexCoinListing
{
    public class TwitAuthenticateResponse
    {
        public string token_type { get; set; }
        public string access_token { get; set; }
    }
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string GetDexCoin = await GetDexCoinListing();

        }

        private static async Task<string> GetDexCoinListing()
        {

            // You need to set your own keys and screen name
            var oAuthConsumerKey = AppSecrets.Get("TWITTER_CONSUMER_KEY_3");
            var oAuthConsumerSecret = AppSecrets.Get("TWITTER_CONSUMER_SECRET_3");
            var oAuthUrl = "https://api.twitter.com/oauth2/token";
            var screenname = "aScreenName";

            // Do the Authenticate
            var authHeaderFormat = "Basic {0}";

            var authHeader = string.Format(authHeaderFormat,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(Uri.EscapeDataString(oAuthConsumerKey) + ":" +
                Uri.EscapeDataString((oAuthConsumerSecret)))
            ));

            var postBody = "grant_type=client_credentials";

            using var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
            using var client = new HttpClient(handler);

            TwitAuthenticateResponse twitAuthResponse;
            using (var authRequest = new HttpRequestMessage(HttpMethod.Post, oAuthUrl))
            {
                authRequest.Headers.TryAddWithoutValidation("Authorization", authHeader);
                byte[] content = ASCIIEncoding.ASCII.GetBytes(postBody);
                authRequest.Content = new ByteArrayContent(content);
                authRequest.Content.Headers.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded;charset=UTF-8");

                using (var authResponse = await client.SendAsync(authRequest))
                {
                    authResponse.EnsureSuccessStatusCode();
                    // deserialize into an object
                    var objectText = await authResponse.Content.ReadAsStringAsync();
                    twitAuthResponse = JsonConvert.DeserializeObject<TwitAuthenticateResponse>(objectText);
                }
            }



            // Do the timeline
            var timelineFormat = "https://api.twitter.com/1.1/statuses/user_timeline.json?screen_name=coinlistings&include_rts=1&exclude_replies=1&count=1";
            var timelineUrl = string.Format(timelineFormat, screenname);
            var timelineHeaderFormat = "{0} {1}";
            var timeLineJson = string.Empty;
            using (var timeLineRequest = new HttpRequestMessage(HttpMethod.Get, timelineUrl))
            {
                timeLineRequest.Headers.TryAddWithoutValidation("Authorization", string.Format(timelineHeaderFormat, twitAuthResponse.token_type, twitAuthResponse.access_token));
                using (var timeLineResponse = await client.SendAsync(timeLineRequest))
                {
                    timeLineResponse.EnsureSuccessStatusCode();
                    timeLineJson = await timeLineResponse.Content.ReadAsStringAsync();
                }
            }
            return timeLineJson.ToString();
        }

    }
}
