using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TweetSharp;
using System.Net.Http;
using System.Net.Http.Headers;
using HttpMethod = System.Net.Http.HttpMethod;
using System.Globalization;
using Firebase.Database;
using FirebaseHelper;
using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using RestSharp;
using System.Collections;
using Newtonsoft.Json.Linq;
using Tweetinvi.Exceptions;
using Tweetinvi.Core.Models;
using Tweetinvi;
using Tweetinvi.Models;
using Tweetinvi.Client;
using System.Security.RightsManagement;
using Tweetinvi.Parameters;
using System.Security.Cryptography;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using System.Text.RegularExpressions;

namespace GlobalMarketNewsPostTweet
{
    public class TwitAuthenticateResponse
    {
        public string token_type { get; set; }
        public string access_token { get; set; }
    }


    class Program
    {
        private static string customer_key = "EqZf9rbTkBNTzkZk4lTuxL6wC";
        private static string customer_key_secret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
        private static string access_key = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
        private static string access_key_secret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";

        private static TwitterService service = new TwitterService(customer_key, customer_key_secret, access_key, access_key_secret);


        private static async Task Main(string[] args)
        {
            // Configure the Twitter API credentials
            //Auth.SetUserCredentials(customer_key, customer_key_secret, access_key, access_key_secret);
            var credentials = new TwitterCredentials(customer_key, customer_key_secret, access_key, access_key_secret);

            var client = new TwitterClient(credentials);

            Program p = new Program();
            try
            {

                List<string> GetNewsTweet = GetNewsTweetfromFirebaseAsync();


                var consumerKey = "EqZf9rbTkBNTzkZk4lTuxL6wC";
                var consumerSecret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
                var token = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
                var tokenSecret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";
                var timestamp = GetTimestampInSeconds();
                var nonce = GenerateNonce();
                List<string> tweetText = GetNewsTweetfromFirebaseAsync();

                var baseString = $"oauth_consumer_key={Uri.EscapeDataString(consumerKey)}&" +
                                 $"oauth_nonce={Uri.EscapeDataString(nonce)}&" +
                                 $"oauth_signature_method=HMAC-SHA1&" +
                                 $"oauth_timestamp={timestamp}&" +
                                 $"oauth_token={Uri.EscapeDataString(token)}&" +
                                 "oauth_version=1.0";

                // Generate the OAuth signature
                var signatureBaseString = "POST&" + Uri.EscapeDataString("https://api.twitter.com/2/tweets") + "&" +
                                          Uri.EscapeDataString(baseString);
                var signature = GenerateSignature(signatureBaseString, consumerSecret, tokenSecret);

                // Construct the Authorization header
                var authorizationHeader = $"OAuth oauth_consumer_key=\"{consumerKey}\"," +
                                          $"oauth_token=\"{token}\"," +
                                          "oauth_signature_method=\"HMAC-SHA1\"," +
                                          $"oauth_timestamp=\"{timestamp}\"," +
                                          $"oauth_nonce=\"{nonce}\"," +
                                          "oauth_version=\"1.0\"," +
                                          $"oauth_signature=\"{Uri.EscapeDataString(signature)}\"";

                Console.WriteLine(authorizationHeader);
                string d = await EnhanceTweetContent(tweetText[0].ToString());
                // Create the HTTP client and request

                string myTweet = FormatTweetContent(d);
                
                string jsonTweet = JsonConvert.ToString(myTweet).Trim('"');

                using (var client1 = new HttpClient())
                {
                    var request = new HttpRequestMessage(System.Net.Http.HttpMethod.Post, "https://api.twitter.com/2/tweets");
                    request.Headers.Add("Authorization", authorizationHeader);
                    var content = new StringContent($"{{\"text\": \"{jsonTweet}\"}}", Encoding.UTF8, "application/json");
                    request.Content = content;

                    // Send the request and handle the response
                    var response = client1.SendAsync(request).Result;
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var errorObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    Console.WriteLine(errorObject);

                    response.EnsureSuccessStatusCode();
                    Console.WriteLine(response.Content.ReadAsStringAsync().Result);
                }
                //  await PostNewTweet(GetNewsTweet[0]);
                await Task.Delay(5000);
                Console.WriteLine(GetNewsTweet);
            }
            catch (TwitterException te)
            {


            }

        }
        public string requestData(string url)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();

            StreamReader sr = new StreamReader(resp.GetResponseStream());
            string results = sr.ReadToEnd();
            sr.Close();

            return results;
        }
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
            string TweetContent = newcontent;

            int strlen = newcontent.Length;
            string tweetcont = string.Empty;
            if (newcontent.Length > 250)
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
            else if (strlen < 50)
            {
                TweetContent = "";
                TweetContentList.Add(TweetContent);
            }
            else
            {

                TweetContentList.Add(TweetContent);
            }

            TweetContentList.Add(newurl);
            return TweetContentList;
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

        static async Task<string> EnhanceTweetContent(string tweetContent)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    var apiUrl = "https://api.openai.com/v1/completions";

                    var requestData = new
                    {
                        prompt = ("Create a compelling Twitter post that effectively captures attention. Structure the content as follows:\n" +
    "1. **Strong Hook**: Begin with an engaging statement that draws readers in. 🔹\n\n" +
    "2. **Value Proposition**: Clearly explain the benefits of the tweet for the reader.\n\n" +
    "3. **Actionable Advice**: Present key points in bullet form for easy readability:\n\n" +
    "4. **Call to Action**: Encourage users to engage by replying, retweeting, or sharing their thoughts.\n\n" +
    "5. **Visual Appeal**: Incorporate relevant emojis to enhance the post's aesthetic without overcrowding the text.\n\n" +
    "6. **Hashtags**: Suggest trending hashtags to help the tweet reach a wider audience and tag the official pages or crypto influencer.\n\n" +
    "Don't create content like paragraph format; please create nice bullet points and use an easy readable format with more spaces and next lines for easy topics. \n\n" +
    tweetContent + "\n\n" +
    "Don't forget to tag @Crypto_talkies in the tweet!"),
                        temperature = 0.9,
                        max_tokens = 2500,
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();
                    generatedText = generatedText.Replace("\"", "");
                    generatedText = generatedText.Replace("\n", "");
                    // Extract and return the generated text from the response
                    return generatedText;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"HTTP Request Exception: {ex.Message}");
                    throw;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    throw;
                }
            }
        }

        static string FormatTweetContent(string content)
        {
            // Define a list of markers for where to add new lines
            List<string> markers = new List<string>
        {
            "🔹", "📍", "🔥", "💪🏼", "🚀", "🤝", "🗣️", "🔗", "💬", "🔒", "💱", "💰", "📺", "💎", "💸",
            // New emojis from your additional content
            //"🔥", "🐶", "⛓️", "🐄", "🐐", "💰", "🌍", "🌱", "💸", "⚽", "🌐", "🐾","💭","📰","🤔","📉",
           // "•", "•", "•", // Common bullet point symbols
            "." // Sentence end markers
        };

            // Add new lines before each marker
            foreach (var marker in markers)
            {
                if (marker.Contains("."))
                {
                    content = content.Replace(marker, $"{marker}\n");
                }
                else
                {
                    // Ensure to add newline before each marker unless it already has one
                    content = content.Replace(marker, $"\n{marker}");
                }
            }

            // Remove lines that contain only one symbol (emoji or bullet)
            content = Regex.Replace(content, @"^\s*[\p{So}]\s*$", "", RegexOptions.Multiline); // Removes lines with only one symbol (emoji)

            // Remove any leading or multiple new lines
            content = Regex.Replace(content, @"^\n+", ""); // Remove leading new lines
            content = Regex.Replace(content, @"\n{2,}", "\n"); // Replace multiple new lines with a single new line

            // Additional formatting for readability
            content = content.Replace("Here's what you need to know:", "\nHere's what you need to know:\n");
            content = content.Replace("Engage with us", "\nEngage with us");

            // Remove any leading new lines if present
            content = content.TrimStart('\n');

            return content;
        }
    }
}

