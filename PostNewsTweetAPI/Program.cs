using System;
using System.Collections.Generic;
using FirebaseHelper;
using RestSharp;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Http;
using TweetSharp.Model;
using OAuth;
using System.Net;
using System.IO;
using Tweetinvi;
using Tweetinvi.Models;
using System.Text;
using System.Security.Policy;
using System.Security.Cryptography;
using System.Linq;
using HttpMethod = System.Net.Http.HttpMethod;
using Tweetinvi.Core.Models.TwitterEntities;
using Tweetinvi.Core.Models;
using Tweetinvi.Models.Entities;
using System.Net.Http.Headers;
using Hammock;
using RestClient = RestSharp.RestClient;
using RestRequest = RestSharp.RestRequest;

namespace PostNewsTweetAPI
{
    class Program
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
            List<string> TweetContentList = new List<string>();
            string TweetContent = "";

            int strlen = newcontent.Length;
            string tweetcont = string.Empty;
            if (newcontent.Length > 280)
            {
                tweetcont = newcontent;
            }
            else
            {
                tweetcont = newcontent;
            }
            //int str = "#BTC #Bitcoin #CryptoNews #cryptomarket #cryptocurrency ".Length;
            if (strlen < 155)
            {
                TweetContent = tweetcont + " #BTC #Bitcoin #CryptoNews #cryptomarket Sentiment Result : " + newsentiment + " @crypto_talkies";
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 155 && strlen < 225)
            {
                TweetContent = tweetcont + " #Bitcoin #CryptoNews  Sentiment Result : " + newsentiment;
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 225 && strlen < 280)
            {
                TweetContent = tweetcont + " #" + newsentiment + "Sentiment";
                TweetContentList.Add(TweetContent);
            }

            else
            {

                TweetContentList.Add(tweetcont);
            }

            TweetContentList.Add(newurl);
            return TweetContentList;
        }

        static async Task Main(string[] args)
        {

            var consumerKey = "EqZf9rbTkBNTzkZk4lTuxL6wC";
            var consumerSecret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
            var token = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
            var tokenSecret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";
            string timestamp = GetTimestampInSeconds();
            string nonce = GenerateNonce();
            List<string> tweetText = GetNewsTweetfromFirebaseAsync();
            string imageUrl = tweetText[1]; // Replace with the actual URL of the image
                                            // await postTweetAsync(tweetText[0], imageUrl);
            string baseString = $"oauth_consumer_key={Uri.EscapeDataString(consumerKey)}&" +
                                $"oauth_nonce={Uri.EscapeDataString(nonce)}&" +
                                $"oauth_signature_method=HMAC-SHA1&" +
                                $"oauth_timestamp={timestamp}&" +
                                $"oauth_token={Uri.EscapeDataString(token)}&" +
                                "oauth_version=1.0";

            // Generate the OAuth signature
            string signatureBaseString = $"POST&{Uri.EscapeDataString("https://api.twitter.com/1.1/statuses/update_with_media.json")}&{Uri.EscapeDataString(baseString)}";
            string signature = GenerateSignature(signatureBaseString, consumerSecret, tokenSecret);

            // Construct the Authorization header
            string authorizationHeader = $"OAuth oauth_consumer_key=\"{Uri.EscapeDataString(consumerKey)}\"," +
                                         $"oauth_token=\"{Uri.EscapeDataString(token)}\"," +
                                         "oauth_signature_method=\"HMAC-SHA1\"," +
                                         $"oauth_timestamp=\"{timestamp}\"," +
                                         $"oauth_nonce=\"{Uri.EscapeDataString(nonce)}\"," +
                                         "oauth_version=\"1.0\"," +
                                         $"oauth_signature=\"{Uri.EscapeDataString(signature)}\"";

            Console.WriteLine(authorizationHeader);

            // Create the HTTP client
            using (var httpClient = new HttpClient())
            {
                // Construct the tweet content and image
                MultipartFormDataContent content = new MultipartFormDataContent();
                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                ByteArrayContent imageContent = new ByteArrayContent(imageBytes);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                content.Add(imageContent, "media[]", "image.jpg");
                content.Add(new StringContent(tweetText[0]), "status");

                // Set the Authorization header
                httpClient.DefaultRequestHeaders.Add("Authorization", authorizationHeader);

                // Send the request
                HttpResponseMessage response = await httpClient.PostAsync("https://api.twitter.com/1.1/statuses/update_with_media.json", content);

                // Check response status and read response content
                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Tweet sent successfully: " + responseContent);
                }
                else
                {
                    Console.WriteLine("Failed to send tweet. Status code: " + response.StatusCode);
                }
            }

        }
        static async Task MainTAsync()
        {
           
            var consumerKey = "EqZf9rbTkBNTzkZk4lTuxL6wC";
            var consumerSecret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
            var token = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
            var tokenSecret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";

            string timestamp = GetTimestampInSeconds();
            string nonce = GenerateNonce();
            List<string> tweetText = GetNewsTweetfromFirebaseAsync();
            string imageUrl = tweetText[1]; // Replace with the actual URL of the image
           // await postTweetAsync(tweetText[0], imageUrl);
            string baseString = $"oauth_consumer_key={Uri.EscapeDataString(consumerKey)}&" +
                                $"oauth_nonce={Uri.EscapeDataString(nonce)}&" +
                                $"oauth_signature_method=HMAC-SHA1&" +
                                $"oauth_timestamp={timestamp}&" +
                                $"oauth_token={Uri.EscapeDataString(token)}&" +
                                "oauth_version=1.0";

            // Generate the OAuth signature
            string signatureBaseString = $"POST&{Uri.EscapeDataString("https://api.twitter.com/1.1/statuses/update_with_media.json")}&{Uri.EscapeDataString(baseString)}";
            string signature = GenerateSignature(signatureBaseString, consumerSecret, tokenSecret);

            // Construct the Authorization header
            string authorizationHeader = $"OAuth oauth_consumer_key=\"{Uri.EscapeDataString(consumerKey)}\"," +
                                         $"oauth_token=\"{Uri.EscapeDataString(token)}\"," +
                                         "oauth_signature_method=\"HMAC-SHA1\"," +
                                         $"oauth_timestamp=\"{timestamp}\"," +
                                         $"oauth_nonce=\"{Uri.EscapeDataString(nonce)}\"," +
                                         "oauth_version=\"1.0\"," +
                                         $"oauth_signature=\"{Uri.EscapeDataString(signature)}\"";

            Console.WriteLine(authorizationHeader);

           // Create the HTTP client
            using (var httpClient = new HttpClient())
            {
                // Construct the tweet content and image
                MultipartFormDataContent content = new MultipartFormDataContent();
                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                ByteArrayContent imageContent = new ByteArrayContent(imageBytes);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                content.Add(imageContent, "media[]", "image.jpg");
                content.Add(new StringContent(tweetText[0]), "status");

                // Set the Authorization header
                httpClient.DefaultRequestHeaders.Add("Authorization", authorizationHeader);

                // Send the request
                HttpResponseMessage response = await httpClient.PostAsync("https://api.twitter.com/1.1/statuses/update_with_media.json", content);

                // Check response status and read response content
                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Tweet sent successfully: " + responseContent);
                }
                else
                {
                    Console.WriteLine("Failed to send tweet. Status code: " + response.StatusCode);
                }
            }
        }

        static string GenerateSignature(string baseString, string consumerSecret, string tokenSecret)
        {
            var key = Uri.EscapeDataString(consumerSecret) + "&" + Uri.EscapeDataString(tokenSecret);
            using (var hmacsha1 = new HMACSHA1(Encoding.ASCII.GetBytes(key)))
            {
                var hashBytes = hmacsha1.ComputeHash(Encoding.ASCII.GetBytes(baseString));
                return Convert.ToBase64String(hashBytes);
            }
        }
        static string GenerateNonce()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var random = new Random();
            var nonce = new string(Enumerable.Repeat(chars, 11)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            return nonce;
        }

        static string GetTimestampInSeconds()                   
        {
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            return timestamp.ToString();
        }

        static async Task postTweetAsync(string text,string img)
        {
            // No more boilerplate needed with top level statements (https://docs.microsoft.com/en-us/dotnet/core/tutorials/top-level-templates)
            //var client = new HttpClient();
            //var request = new HttpRequestMessage(HttpMethod.Post, "https://api.twitter.com/2/tweets");
            //request.Headers.Add("Authorization", "OAuth oauth_consumer_key=\"EqZf9rbTkBNTzkZk4lTuxL6wC\",oauth_token=\"1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu\",oauth_signature_method=\"HMAC-SHA1\",oauth_timestamp=\"1692564136\",oauth_nonce=\"39aMJg5KteD\",oauth_version=\"1.0\",oauth_signature=\"4Y5%2BUSYwk1yFxOF0uTZsjPCrS8A%3D\"");
            //request.Headers.Add("Cookie", "guest_id=v1%3A168780301040205911");

            //var content = new StringContent("{\n    \"text\": \"" + text + "\"\n}", null, "application/json");
            //request.Content = content;
            //var response = await client.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            //Console.WriteLine(await response.Content.ReadAsStringAsync());

            using (var httpClient = new HttpClient())
            {
                var req = new HttpRequestMessage(HttpMethod.Post, "https://api.twitter.com/1.1/statuses/update_with_media.json");
                req.Headers.Add("Authorization", "OAuth oauth_consumer_key=\"EqZf9rbTkBNTzkZk4lTuxL6wC\",oauth_token=\"1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu\",oauth_signature_method=\"HMAC-SHA1\",oauth_timestamp=\"1692564136\",oauth_nonce=\"39aMJg5KteD\",oauth_version=\"1.0\",oauth_signature=\"4Y5%2BUSYwk1yFxOF0uTZsjPCrS8A%3D\"");
                req.Headers.Add("Cookie", "guest_id=v1%3A168780301040205911");

                var cont = new MultipartFormDataContent();
                cont.Add(new StringContent(text), "text");

                //var imageUrl = img; // Replace with the actual URL of the image
                //var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                //var imageContent = new ByteArrayContent(imageBytes);
                //imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                //cont.Add(imageContent, "media[]", "image.jpg");

                req.Content = cont;

                var resp = await httpClient.SendAsync(req);

                if (resp.IsSuccessStatusCode)
                {
                    string respContent = await resp.Content.ReadAsStringAsync();
                    Console.WriteLine("Tweet sent successfully: " + respContent);
                }
                else
                {
                    Console.WriteLine("Failed to send tweet. Status code: " + resp.StatusCode);
                }
            }

        }
    }

}
