using FirebaseHelper;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reactive.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Tweetinvi.Models;
using Tweetinvi;
using TweetSharp;
using static System.Net.Mime.MediaTypeNames;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Tweetinvi.Core.Models.Properties;
using LiteDB;
using Newtonsoft.Json;

namespace DailySentimentCoinsTweet
{
    public static class Program
    {
        private static string customer_key = "EqZf9rbTkBNTzkZk4lTuxL6wC";
        private static string customer_key_secret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
        private static string access_key = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
        private static string access_key_secret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";


        public static bool ValidateJson(string jsonString)
        {
            try
            {
                JsonDocument.Parse(jsonString);
                return true;
            }
            catch (Newtonsoft.Json.JsonException)
            {
                return false;
            }
        }
        static async Task Main(string[] args)
        {
            var consumerKey = "EqZf9rbTkBNTzkZk4lTuxL6wC";
            var consumerSecret = "31ZyfJidofvYx6It5uTiB6yVmI4el0HOfNQPyCd6KwMTT7ksGv";
            var token = "1492936001127215104-tbyKJdlz9RWJajwW6g6R1Eo5IW8Pwu";
            var tokenSecret = "nexmqSd03PW6I8qDzdSXEloUhJFJK4Zc241HOmGn1fi5N";

            // Configure the Twitter API credentials
            //Auth.SetUserCredentials(customer_key, customer_key_secret, access_key, access_key_secret);
            var credentials = new TwitterCredentials(customer_key, customer_key_secret, access_key, access_key_secret);

            var client = new TwitterClient(credentials);

            string timestamp = GetTimestampInSeconds();
            string nonce = GenerateNonce();
            List<string> tweetText = GetNewsTweetfromFirebaseAsync();
            //  string imageUrl = tweetText[1]; // Replace with the actual URL of the image
            string getContent = string.Empty;
            for (int j = 0; j < tweetText.Count;            
                j++)
            {
                getContent += tweetText[j];
               
            }
            string d = await EnhanceTweetContent(getContent);
            string gptText = FormatTweetContent(d);

            string jsonTweet = JsonConvert.ToString(gptText).Trim('"');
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

        }

        private static List<string> GetNewsTweetfromFirebaseAsync()
        {

            List<AllArticle> ar = new List<AllArticle>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<AllArticle>)fh.GetAllCoinNews().Result;
            List<string> TweetContent = new List<string>();

            var sb = new System.Text.StringBuilder();
            string splittweet = string.Empty;
            if (ar.Count > 0)
            {
                for (int j = 0; j < ar.Count; j++)
                {

                    if (ar[j].sentimentscore > 0)
                    {
                        string newCoinName = ar[j].coinname;
                        string exchangeName = ar[j].tick;
                        sb.Append(newCoinName + "(#" + exchangeName + ") ");

                    }
                }

                IEnumerable<string> getval = SplitByLength(sb.ToString(), 240);
                List<string> list = new List<string>(getval);
                for (int k = 0; k < list.Count; k++)
                {
                    string lastFragment = list[k].Split(')').Last();
                    string firstFragment = list[k].Split(' ').First().TrimStart();
                    string x = string.Empty;
                    if (k > 1 & lastFragment.Length > 0)
                    {
                        x = lastFragment + list[k].Substring(0, list[k].LastIndexOf(") ") + 1);
                        if (firstFragment.Length > 0)
                        {
                            string newString = x.Replace(firstFragment, " ");
                            TweetContent.Add(newString);
                        }

                    }
                    else
                    {
                        x = list[k].Substring(0, list[k].LastIndexOf(") ") + 1);
                        if (firstFragment.Length > 0)
                        {
                            string newString = x.Replace(firstFragment, " ");
                            TweetContent.Add(newString);
                        }
                    }

                }


                //int co = " #web3 #NFT #Metaverse #Crypto #CryptoSentiment \n Follow us @crypto_talkies".Length;
                //int cou = " #Crypto \n Follow us @crypto_talkies".Length;
                //int fol = "Follow us @crypto_talkies".Length;
                //if (sb.Length < 170)
                //    TweetContent = sb.ToString() + " #web3 #NFT #Metaverse #Crypto #CryptoSentiment \n Follow us @crypto_talkies";
                //else if (sb.Length < 244 && sb.Length > 170)
                //    TweetContent = sb.ToString() + " #Crypto \n Follow us @crypto_talkies";
                //else if (sb.Length < 255 && sb.Length > 244)
                //    TweetContent = sb.ToString() + " Follow us @crypto_talkies";
                //else

                //  TweetContent = "Top Sentiment Coins Today : \n " + sb.ToString() + " #web3 #NFT #Metaverse #Crypto #CryptoSentiment \n Follow us @crypto_talkies";

            }
            else
            {
                TweetContent.Add("");
            }


            return TweetContent;
        }
        public static IEnumerable<string> SplitByLength(this string s, int length)
        {
            for (int i = 0; i < s.Length; i += length)
            {
                if (i + length <= s.Length)
                {
                    yield return s.Substring(i, length);
                }
                else
                {
                    yield return s.Substring(i);
                }
            }
        }

        public static IEnumerable<string> Chunkify(this string input, int size)
        {
            if (size < 1)
                throw new ArgumentException("size must be greater than 0");

            return input.ToCharArray()
                .ToObservable()
                .Buffer(size)
                .Select(x => new string(x.ToArray()))
                .ToEnumerable();
        }
        public static string requestData(string url)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();

            StreamReader sr = new StreamReader(resp.GetResponseStream());
            string results = sr.ReadToEnd();
            sr.Close();

            return results;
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
                        prompt = ("Generate concise, engaging descriptions for trending cryptocurrencies, structured as follows:\n" +
    "1. **Coin Overview**: Provide a brief introduction to the coin, highlighting its purpose and unique selling points.\n\n" +
    "2. **Recent Developments**: Mention any significant updates or events that have influenced its performance in the market.\n\n" +
    "3. **Market Sentiment**: Include a summary of how investors and the community view the coin's potential.\n\n" +
    "Ensure each description is 1-2 lines long, using relevant emojis to enhance the appeal.Suggest trending hashtags to help the tweet reach a wider audience and tag the official pages or crypto influencer, Present key points in bullet form for easy readability for each coins in next line space add next line in the string itself , add only 10 to 12 top trending hashtags please remove other tags in the conent and Present the content in a clear and organized format:\n\n" +
    "- **Coin A**: A brief overview of what it does and its significance. 🚀\n" +
    "- **Coin B**: Highlight its recent performance or developments. 📈\n" +
    "- **Coin C**: Summary of market sentiment and community interest. 💬\n" +
    "...continue for additional coins as necessary and remove all the hash tags for this content" + tweetContent + " @Crypto_talkies"),
                        temperature = 0.98,
                        max_tokens = 3000,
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
            "🔹", "📍", "🔥", "💪🏼", "🚀", "🤝", "🗣️",  "🚀", "💪", "📈", "🔗", "💬", "🐕", "🔒", "💱", "💰", "📺", "💎", "💸",
            // New emojis from your additional content
            "🔥", "🐶", "⛓️", "🐄", "🐐", "💰", "🌍", "🌱", "💸", "⚽", "🌐", "🐾",
           // "•", "•", "•", // Common bullet point symbols
            ".", "!" // Sentence end markers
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

            // Additional formatting for readability
            content = content.Replace("Here's what you need to know:", "\nHere's what you need to know:\n");
            content = content.Replace("Engage with us", "\nEngage with us");

            // Remove any leading new lines if present
            content = content.TrimStart('\n');

            return content;
        }
    }
}
