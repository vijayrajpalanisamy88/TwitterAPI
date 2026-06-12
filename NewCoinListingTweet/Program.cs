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
using System.Collections;
using Hammock;
using RestSharp;
using System.Security.Cryptography;

namespace NewCoinListingTweet
{
    internal class Program
    {
        private static List<string> GetNewsTweetfromFirebaseAsync()
        {
            List<string> list = new List<string>();
            List<CoinListingClass> ar = new List<CoinListingClass>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinListingClass>)fh.NewCoinListing().Result;
            string TweetContent = "";
            var sb = new System.Text.StringBuilder();
            if (ar.Count > 0)
            {
                for (int j = 0; j < ar.Count; j++)
                {
                    string newCoinName = ar[j].ListingCoinName;
                    string exchangeName = ar[j].ListingExchangeName;
                    string content = ar[j].staticContent;
                    string tagexcname = exchangeName;
                    //string TweetContent = newCoinName + " 🪙  " + content + " " + exchangeName + " Exchange 🎉🎊. \n Get an instant listing notification in Crypto Talkies Mobile Application. Please visit profile for download link.".Replace("\n",Environment.NewLine);
                    TweetContent = "New Coin Listed : " + newCoinName.Replace("(", " ( #").Replace(")", " )") + " " + content + " " + exchangeName + "  #cryptocurrencies #" + tagexcname.ToString().Replace(" ", "") + " #NewCoinListed @crypto_talkies Get an instant listing Price notification from http://onelink.to/cryptotalkies ".Replace("\n", Environment.NewLine);
                    list.Add(TweetContent);

                }
            }
            else
            {
                list.Add("");
            }


            return list;
        }
        static async Task Main(string[] args)
        {
            var consumerKey = "rbqttQGbizMzxoCmTtLNydDCx";
            var consumerSecret = "aFLaySbuNrWmnWvLn9InICo67diYMI9qDE82ZOD8OqMWrvmmAA";
            var token = "1492936001127215104-GTgE5BUR6viGTXUunHNmLTYaumhIm8";
            var tokenSecret = "IYYqOCvGjtHBRhVi2KMcTNbIUf8TtAY4VZxfaeXPLln2J";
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

            // Create the HTTP client and request
            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage(System.Net.Http.HttpMethod.Post, "https://api.twitter.com/2/tweets");
                request.Headers.Add("Authorization", authorizationHeader);
                var content = new StringContent($"{{\"text\": \"{tweetText[0]}\"}}", Encoding.UTF8, "application/json");
                request.Content = content;

                // Send the request and handle the response
                var response = client.SendAsync(request).Result;
                var responseContent = await response.Content.ReadAsStringAsync();
                var errorObject = JsonConvert.DeserializeObject<dynamic>(responseContent);
                Console.WriteLine(errorObject);

                response.EnsureSuccessStatusCode();
                Console.WriteLine(response.Content.ReadAsStringAsync().Result);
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
            var random = new Random();
            var nonce = random.Next(100000000, 999999999).ToString();
            return nonce;
        }

        static string GetTimestampInSeconds()
        {
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            return timestamp.ToString();
        }

    }
}
