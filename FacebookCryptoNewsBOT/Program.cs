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
using static Google.Apis.Requests.BatchRequest;
using Newtonsoft.Json;

namespace FacebookCryptoNewsBOT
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




        static async Task Main(string[] args)
        {
            Program p = new Program();
            List<string> GetFacebookinput = GetNewsTweetfromFirebaseAsync();
            string accessToken = "EAAIlafnsCZBIBO11yLIvmnpAR4K9Mrm9ScB3X2jVWZBgMAdsjvvZBvnRqvZAcuFu2u4s3bkHe1bYSfXS9wh5M8DpoBbMZC4OeBg4gu0FBZAMO1mqcBSfEBRsQXfHVttJWKtPPMq9hArOWx8HKlXuB32dHzZBfu3FxRlXNuGZC8tXia9EEQoZBrxSFR2mf95mYsM9mD2SbNkOZAKW6pbZCTESgZDZD";
            string pageId = "103937712237959";

            // Create a Facebook client with the page access token
            // var fbClient = new FacebookClient(pageAccessToken);
            //string getPostContent = string.Empty;

            #region old code

            //        using (var webClient = new WebClient())
            //        {
            //            byte[] imageBytes = webClient.DownloadData(GetFacebookinput[1].ToString());

            //            // create a new FacebookClient instance and set the access token
            //            var client = new FacebookClient("EAApRlKOolRwBAI65P0ICB00eWBKbZCVd3P4gy2hez3GpVFWZA1Qos7KoId2LDOZCYUAalGZC36XHlZCEXBt10Y1xAlHZC6QsuJNeofjm2uEjrJK1SLm6ZA729fD3ZBewiNT47Yybj1Ss9ZA1jdskRe0mIHtbiHqZAroXUx3ZAvgD7C9fR55fXWjrUReSBKvLMc9otKGXSO7YZCCCJjx92M3JFCtF");

            //            // create a new FacebookMediaObject instance
            //            var mediaObject = new FacebookMediaObject
            //            {
            //                ContentType = "image/jpeg",
            //                FileName = "image.jpg"
            //            };

            //            // set the byte array of the image
            //            mediaObject.SetValue(imageBytes);

            //            // create a dictionary of parameters for the Facebook Graph API request
            //            var parameters = new Dictionary<string, object>
            //{
            //    { "message", GetFacebookinput[0].ToString() },
            //    { "source", mediaObject }
            //};

            //            // make the Facebook Graph API request to post the image to Facebook
            //            client.Post("/me/photos", parameters);
            //        }



            //            var arg = new Dictionary<string, object>
            //{
            //    { "message",  GetFacebookinput[0].ToString()},
            //    { "source",  GetFacebookinput[1].ToString() }
            //};


            //            if (GetFacebookinput[0].ToString() != string.Empty)
            //            {
            //                getPostContent = GetFacebookinput[0].ToString();
            //            }
            //            else
            //            {
            //                getPostContent = GetFacebookinput[2].ToString();
            //            }


            //            // Create a message to post to the page
            //            var postMessage = new
            //            {
            //                message = getPostContent
            //            };



            // Post the message to the page
            //        try
            //        {


            //            using (var webClient = new WebClient())
            //            {
            //                byte[] imageBytes = webClient.DownloadData(GetFacebookinput[1].ToString());

            //                // create a new FacebookClient instance and set the access token
            //                var client = new FacebookClient("EAAIlafnsCZBIBO1wJCap7lLzbYZBzgqlAMHEXnUjgen63hSNT0fPoGHl54rlmDMkIZBLket8JVFWZB56IzhLJyNb1xEFhm6ZCdEcoTMUQrkWZB2r8nGiNnknc9jjA86BUwEmdjQuShfiWrqasjWGdVWf4E8vRwSodfPfuvLy9yZCV7ZABZAIF2svrEwJJcSn67kyQaicIqHNAvtCiZCw94pgZDZD");

            //                // create a new FacebookMediaObject instance
            //                var mediaObject = new FacebookMediaObject
            //                {
            //                    ContentType = "image/jpeg",
            //                    FileName = "image.jpg"
            //                };

            //                // set the byte array of the image
            //                mediaObject.SetValue(imageBytes);

            //                // create a dictionary of parameters for the Facebook Graph API request
            //                var parameters = new Dictionary<string, object>
            //{
            //    { "message", GetFacebookinput[0].ToString() },
            //    { "source", mediaObject }
            //};

            //                // make the Facebook Graph API request to post the image to Facebook
            //                client.Post("/me/photos", parameters);
            //            }
            //            // dynamic result = await fbClient.PostTaskAsync($"/{pageId}/feed", arg);
            //            // var postId = result.id;
            //            //var result = fbClient.Post($"/{pageId}/feed", postMessage);
            //            Console.WriteLine("Message posted to Facebook.");

            //            // download the image and convert it to a byte array

            //        }
            //        catch (FacebookOAuthException ex)
            //        {
            //            Console.WriteLine("Error posting message to Facebook: " + ex.Message);
            //        }

            // Wait for the post to be published
            // Task.Delay(5000).Wait();
            // p.postcryptonews(GetFacebookinput[0], GetFacebookinput[1], GetFacebookinput[2]);


            #endregion

            //string accessToken = "YOUR_ACCESS_TOKEN";
            //string pageId = "PAGE_ID";

            string message = "Hello, Welcome to crypto talkies.";

            using (HttpClient client = new HttpClient())
            {
                string apiUrl = $"https://graph.facebook.com/v12.0/{pageId}/feed";

                var parameters = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("access_token", accessToken)
            });

                HttpResponseMessage response = await client.PostAsync(apiUrl, parameters);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Post was successful!");
                }
                else
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Post failed. Response: {responseBody}");
                }
            }

        }

    }
}
