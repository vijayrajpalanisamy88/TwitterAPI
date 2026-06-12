using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Facebook;
using FirebaseHelper;
using Newtonsoft.Json.Linq;
//using static Google.Apis.Requests.BatchRequest;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using static System.Windows.Forms.LinkLabel;

namespace FacebookPostBOT
{
    internal class Program
    {

        private static List<string> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<Article>)fh.GetAllNews().Result;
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
        //    string appSecret = "32d570b855bdc5f1e9f96958dd929f90";
        //    string refreshToken = "EAAIlafnsCZBIBO11yLIvmnpAR4K9Mrm9ScB3X2jVWZBgMAdsjvvZBvnRqvZAcuFu2u4s3bkHe1bYSfXS9wh5M8DpoBbMZC4OeBg4gu0FBZAMO1mqcBSfEBRsQXfHVttJWKtPPMq9hArOWx8HKlXuB32dHzZBfu3FxRlXNuGZC8tXia9EEQoZBrxSFR2mf95mYsM9mD2SbNkOZAKW6pbZCTESgZDZD";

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
        //    //string appSecret = "32d570b855bdc5f1e9f96958dd929f90";
        //    //string pageId = "103937712237959";
        //    //string userAccessToken = "EAAIlafnsCZBIBALTxsOzBZAWYm0HcL142OeaFsedHzFlZCyjWNUbDQA8t9qn8LFJAecK9nQl9NeciSw3yYjs05X73ZB05H5DpoUpZC1eLp9vzoCoH4J465Rwv4lQw0WBYDb6Ev1vNXyiX97dqwGNljhEqgM3X6EjWhRGT6l1ZABUGp1dLq7G1av02DdaveodxySZBaAAnrzqWYeFZAZBO714E60Bdj50AmAqgp7r7gQAbcAZDZD";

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
            string pageAccessToken = "EAAEDtsQ2sPsBOZBNpZAdNbKKEEXL9ShNiy25EZALiQJnl5beZC5KW1KW6k5hH4AcnSqq9PIWEEwGc20wh2JlDMorxFHchNR46sdgSO8eudFFUbtq4Nddi1grEHbNG5y2xQ2rTZC4qnxGrFluiv6E0ntnOMzP2Wpsm3VTuxkiHRgFHqrMAFcy5HlogKuGO7S5VxiTFHDuipbWFo3R2";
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
                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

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
        //    string accessToken = "EAACCrhOgZBMoBALXg1s0SQa22EKZBfbpm8hHc1ZB0SZC0oMRbReMddf26bRujlZBfu4ZBJwL8IMtKFZAXumkjjChdRXZBXB0gn8R4zIO3GYeVxkH9owl1RDN1YUS40iECpAH1Mb7VO6UZAEq6lrBPXeao7uZCE7irDBKr9pt5rJHuXdDqDZABpEedq72825UEudYacKnnzfbZC3Dmg0YCy1VO6qDApU5QSsf3Pg4XPu2hdf4MZBmcEri7f8IetA6wSZBtoLK8ZD";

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
