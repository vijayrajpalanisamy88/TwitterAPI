using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Threading.Tasks;
using FirebaseHelper;
//using static Google.Apis.Requests.BatchRequest;

namespace FacebookPostBOT
{
    internal class Program
    {

        private static async Task<List<string>> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = await fh.GetAllNews();
            string newTitle = ar[0].Title;

            string newcontent = ar[0].Content;

            string newurl = ar[0].UrlToImage;

            string newsentiment = ar[0].Sentiment;

            string getDescription = ar[0].Description;
            List<string> TweetContentList = new List<string>();
            string TweetContent = "";

            int strlen = newcontent.Length;
            string tweetcont = string.Empty;
            if (newcontent.Length > 280)
            {
                tweetcont = newTitle;
            }
            else
            {
                tweetcont = newcontent;
            }
            //int str = "#BTC #Bitcoin #CryptoNews #cryptomarket #cryptocurrency ".Length;
            if (strlen < 155)
            {
                TweetContent = tweetcont + " #BTC #Bitcoin #CryptoNews #cryptomarket #" + newsentiment + "Sentiment ";
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 155 && strlen < 225)
            {
                TweetContent = tweetcont + " #Bitcoin #CryptoNews #cryptomarket  ";
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 225 && strlen < 280)
            {
                TweetContent = tweetcont;
                TweetContentList.Add(TweetContent);
            }
            else if (strlen < 50)
            {
                TweetContent = "";
                TweetContentList.Add(TweetContent);
            }
            else
            {
                TweetContent = "";
                TweetContentList.Add(TweetContent);
            }

            TweetContentList.Add(newurl);
            TweetContentList.Add(getDescription);
            return TweetContentList;
        }

        //static void Main(string[] args)
        //{
        //    List<string> GetFacebookinput = GetNewsTweetfromFirebaseAsync();

        //    string appId = "604087048211426";
        //    string appSecret = "REDACTED";
        //    string refreshToken = "REDACTED";

        //    var fbClient = new FacebookClient();

        //    // Set the App ID and App Secret
        //    fbClient.AppId = appId;
        //    fbClient.AppSecret = appSecret;

        //    // Exchange the refresh token for a new access token
        //    dynamic result = fbClient.Get("oauth/access_token", new
        //    {
        //        grant_type = "fb_exchange_token",
        //        client_id = appId,
        //        client_secret = appSecret,
        //        fb_exchange_token = refreshToken
        //    });

        //    // Retrieve the new access token
        //    string newAccessToken = result.access_token;

        //    // Use the new access token for API requests
        //    fbClient.AccessToken = newAccessToken;

        //    // Make your API requests using the new access token

        //    // Example: Post to a Facebook page
        //    string pageId = "103937712237959";
        //    string message = "Hello, world!";

        //    var parameters = new
        //    {
        //        message = message
        //    };

        //    dynamic postResult = fbClient.Post($"/me/feed", parameters);

        //    Console.WriteLine("Post ID: " + postResult.id);
        //    Console.WriteLine("Post created time: " + postResult.created_time);
        //    Console.WriteLine("Message posted to Facebook page.");

        //    Console.ReadLine();

        //    //string appId = "604087048211426";  2904448609850652 
        //    //string appSecret = "REDACTED";
        //    //string pageId = "103937712237959";
        //    //string userAccessToken = "REDACTED";

        //    //bool getVal = IsTokenExpired(userAccessToken);
        //    //string message = GetFacebookinput[0];

        //    //var fbClient = new FacebookClient();
        //    //fbClient.AppId = appId;
        //    //fbClient.AppSecret = appSecret;
        //    //fbClient.AccessToken = userAccessToken;

        //    //try
        //    //{
        //    //    var parameters = new
        //    //    {
        //    //        message = message
        //    //    };

        //    //    dynamic result = fbClient.Post($"/{pageId}/feed", parameters);

        //    //    Console.WriteLine("Post ID: " + result.id);
        //    //    Console.WriteLine("Post created time: " + result.created_time);
        //    //    Console.WriteLine("Message posted to Facebook page.");
        //    //}
        //    //catch (FacebookOAuthException ex)
        //    //{
        //    //    Console.WriteLine("Error posting message to Facebook: " + ex.Message);
        //    //}

        //    //Console.ReadLine();
        //}

        static async Task Main(string[] args)
        {
            string pageId = "103937712237959";
            string pageAccessToken = AppSecrets.Get("FACEBOOK_ACCESS_TOKEN_5");
            string postMessage = "Smart video calling to fit every family";
            string url = "https://cryptotalkies.net/assets/logo.png";

            using (HttpClient client = new HttpClient())
            {
                // Construct the API endpoint URL
                string apiUrl = $"https://graph.facebook.com/{pageId}/feed";

                // Create the URL-encoded content
                var content = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("message", postMessage),
                new KeyValuePair<string, string>("url", url),
                new KeyValuePair<string, string>("access_token", pageAccessToken)
            });

                // Send the POST request
                using HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                // Handle the response
                string responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseContent);
            }

        }
        public static bool IsTokenExpired(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // Remove "Bearer " prefix if present
            if (accessToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                accessToken = accessToken.Substring("Bearer ".Length);
            }

            try
            {
                var jwtToken = tokenHandler.ReadToken(accessToken) as JwtSecurityToken;

                if (jwtToken == null)
                {
                    // Invalid token format
                    return true;
                }

                var expirationTime = jwtToken.ValidTo;
                var currentTime = DateTime.UtcNow;

                return expirationTime <= currentTime;
            }
            catch (Exception)
            {
                // Failed to read the token
                return true;
            }
        }

        //static void Main(string[] args)
        //{
        //    List<string> GetFacebookinput = GetNewsTweetfromFirebaseAsync();
        //    string accessToken = "REDACTED";

        //    var facebookClient = new FacebookClient(accessToken);

        //    string getPostContent = string.Empty;

        //    try
        //    {
        //        using (var webClient = new WebClient())
        //        {
        //            byte[] imageBytes = webClient.DownloadData(GetFacebookinput[1].ToString());

        //            var client = new FacebookClient(accessToken);

        //            var mediaObject = new FacebookMediaObject
        //            {
        //                ContentType = "image/jpeg",
        //                FileName = "image.jpg"
        //            };

        //            mediaObject.SetValue(imageBytes);

        //            var parameters = new Dictionary<string, object>
        //        {
        //            { "message", GetFacebookinput[0].ToString() },
        //            { "source", mediaObject }
        //        };

        //            client.Post("/me/photos", parameters);
        //        }

        //        Console.WriteLine("Message posted to Facebook.");
        //    }
        //    catch (FacebookOAuthException ex)
        //    {
        //        Console.WriteLine("Error posting message to Facebook: " + ex.Message);
        //    }

        //    Console.ReadLine();
        //}
    }
}
