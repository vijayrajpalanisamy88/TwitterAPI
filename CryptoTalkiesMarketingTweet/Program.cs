using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Tweetinvi;
using Tweetinvi.Parameters;

namespace CryptoTalkiesMarketingTweet
{
    class Program
    {
        private static string customer_key = "3KrYOh8RFxKHdfQGSKG8xQzlk";
        private static string customer_key_secret = "6biQYZe08inW8zhTZBNZv1xx1LYSAhX3bsHKqBbhMEfOByDsn3";
        private static string access_key = "1908835727980240896-wH7XEmAzDfJAOpaxcxDDgHC7jeJGkt";
        private static string access_key_secret = "3eqBMJ9zhgJV13ZMAzxzbXw8QTjGmhpr2PXzxOWw0EJHt";

        static async Task Main(string[] args)
        {
            var tweetTextList = GetNewsTweetfromFirebaseAsync();
            var tweetText = tweetTextList[0];
            var imagePath = "https://cryptotalkies.net/logo.png"; // Update this path to your image

            using (var client = new HttpClient())
            {
                // Step 1: Upload the image
                var mediaId = await UploadMediaAsync(client, imagePath);
                Console.WriteLine($"Media uploaded successfully! Media ID: {mediaId}");

                // Step 2: Post the tweet with the media
                await PostTweetWithMediaAsync(client, tweetText, mediaId);
            }
        }

        private static async Task<string> UploadMediaAsync(HttpClient client, string imagePath)
        {
            var uploadUrl = "https://upload.twitter.com/1.1/media/upload.json";
            var mediaFile = new ByteArrayContent(File.ReadAllBytes(imagePath));
            mediaFile.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");

            using (var content = new MultipartFormDataContent())
            {
                content.Add(mediaFile, "media", Path.GetFileName(imagePath));
                var response = await client.PostAsync(uploadUrl, content);
                var responseString = await response.Content.ReadAsStringAsync();
                var jsonResponse = JObject.Parse(responseString);
                var mediaId = jsonResponse["media_id_string"].ToString();

                return mediaId;
            }
        }

        private static async Task PostTweetWithMediaAsync(HttpClient client, string tweetText, string mediaId)
        {
            var tweetUrl = "https://api.twitter.com/2/tweets";
            var tweetContent = new
            {
                text = tweetText,
                media = new
                {
                    media_ids = new[] { mediaId }
                }
            };
            var jsonContent = new StringContent(JObject.FromObject(tweetContent).ToString(), Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, tweetUrl)
            {
                Headers = { Authorization = new AuthenticationHeaderValue("Bearer", access_key) },
                Content = jsonContent
            };

            var response = await client.SendAsync(request);
            var responseString = await response.Content.ReadAsStringAsync();
            var jsonResponse = JObject.Parse(responseString);
            Console.WriteLine(jsonResponse);
        }

        private static List<string> GetNewsTweetfromFirebaseAsync()
        {
            // Assuming this method retrieves the tweet content from Firebase
            // Implement this according to your Firebase setup
            List<string> tweetContentList = new List<string>();

            // Sample content; replace with actual data retrieval
            tweetContentList.Add("Check out this image!");
            tweetContentList.Add("https://example.com/image.jpg");

            return tweetContentList;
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
    }
}
