using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FirebaseNetAPICSharp;
using Firebase.Database;
using Firebase.Database.Query;
using System.Text.Json;

namespace CryptoCoinDetails
{
    public class AllCoins
    {

        public string symbol { get; set; }
        public string imageURL { get; set; }
        public string text { get; set; }
    }
    internal class Program
    {

        //private static readonly HttpClient client = new HttpClient();

        //static async Task Main(string[] args)
        //{
        //    string apiKey = "coinranking1a5f0bedeb7f4383b3af6aa763f264d616316009f817072b"; // Replace with your CoinRanking API key
        //    string url = "https://api.coinranking.com/v2/coins"; // API endpoint

        //    // Add headers
        //    client.DefaultRequestHeaders.Add("x-access-token", apiKey);

        //    try
        //    {
        //        var response = await client.GetStringAsync(url);
        //        ParseResponse(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error fetching data: {ex.Message}");
        //    }
        //}


        private static readonly HttpClient client = new HttpClient();
        private static string baseUrl = "https://api.coincap.io/v2/assets";
        private static int limit = 100; // Limit of assets per request
        private static int requestsPerMinute = 180; // Rate limit of 180 requests per minute
        private static int delayBetweenRequests = (int)(60 * 1000) / requestsPerMinute; // Delay in milliseconds

        static async Task Main(string[] args)
        {
            List<JToken> allAssets = new List<JToken>();
            int offset = 0;
            bool keepFetching = true;

            FirebaseClient firebaseCoinDetails = new FirebaseClient("https://cryptocoindetail-default-rtdb.asia-southeast1.firebasedatabase.app/");


            while (keepFetching)
            {
                string url = $"{baseUrl}?limit={limit}&offset={offset}";

                try
                {
                    var response = await client.GetStringAsync(url);
                    JObject json = JObject.Parse(response);
                    JArray assets = (JArray)json["data"];

                    if (assets.Count > 0)
                    {
                        allAssets.AddRange(assets); // Add fetched assets to the list
                        offset += limit; // Move to the next page
                    }
                    else
                    {
                        keepFetching = false; // Stop if no more assets
                    }

                    // Delay between requests to respect rate limit
                    await Task.Delay(delayBetweenRequests);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching data: {ex.Message}");
                    keepFetching = false;
                }
            }

            // Output the number of assets fetched
            Console.WriteLine($"Total assets fetched: {allAssets.Count}");

            // Process and display the assets with Symbol and Icon URL
            foreach (var asset in allAssets)
            {
                string symbol = asset["symbol"].ToString();
                string imageUrl = $"https://assets.coincap.io/assets/icons/{symbol.ToLower()}@2x.png"; // Format the icon URL

                string text = string.Empty;

                text = await EnhanceContent(symbol);

                await firebaseCoinDetails
   .Child("AllCoins")
   .PostAsync(new AllCoins() { symbol = symbol, imageURL = imageUrl, text = text });

                Console.WriteLine($"Symbol: {symbol}, Icon URL: {imageUrl}");
            }
        }

        private static void ParseResponse(string jsonResponse)
        {
            // Parse the JSON response
            var json = JObject.Parse(jsonResponse);
            var coins = json["data"]["coins"];

            foreach (var coin in coins)
            {
                string symbol = coin["symbol"].ToString();
                string iconUrl = coin["iconUrl"].ToString();
                Console.WriteLine($"Symbol: {symbol}, Icon URL: {iconUrl}");
            }
        }

        //static async Task<string> EnhanceContent(string coinName)
        //{
        //    using (var httpClient = new HttpClient())
        //    {
        //        try
        //        {
        //            var apiKey = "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";
        //            var apiUrl = "https://api.openai.com/v1/completions";

        //            var requestData = new
        //            {
        //                prompt = "write about "+ coinName + " crypto coin for blog article which more SEO content refer coinmarketcap or coingeeko for about "+  coinName + " crypto coin, i want 4000 token size  " ,
        //                temperature = 0.9,
        //                max_tokens = 4000,
        //                model = "gpt-3.5-turbo-instruct"
        //            };

        //            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
        //            var jsonRequest = JsonSerializer.Serialize(requestData);
        //            var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

        //            var response = await httpClient.PostAsync(apiUrl, httpContent);
        //            response.EnsureSuccessStatusCode();

        //            var jsonResponse = await response.Content.ReadAsStringAsync();
        //           // dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

        //            JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
        //            JsonElement root = jsonDocument.RootElement;
        //            // Retrieve the JSON property "choices" as an array
        //            JsonElement choicesArray = root.GetProperty("choices");

        //            // Initialize a list of strings to store the text values
        //            string textList = string.Empty;

        //            if (choicesArray.GetArrayLength() > 0)
        //            {
        //                // Retrieve the text property of the first element in the "choices" array
        //                JsonElement textElement = choicesArray[0].GetProperty("text");

        //                // Check if the text property exists and is a string
        //                if (textElement.ValueKind == JsonValueKind.String)
        //                {
        //                    // Add the text value to the list
        //                    //textList.Add(textElement.GetString());
        //                }
        //            }

        //            return textList;
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            Console.WriteLine($"HTTP Request Exception: {ex.Message}");
        //            throw;
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Error: {ex.Message}");
        //            throw;
        //        }
        //    }
        //}
        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task<string> EnhanceContent(string coinName)
        {
            var apiKey = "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";
            var apiUrl = "https://api.openai.com/v1/completions";

            var requestData = new
            {
                prompt = $"write about {coinName} crypto coin for a blog article with proper headings in bold letter with more SEO content, referring to CoinMarketCap or CoinGecko for information about {coinName} crypto coin. I want a content around 4000 token size i want proper HTML content to place it in my web application, content should use tags for heading , paragraphs or line break ",
                temperature = 0.9,
                max_tokens = 4000,
                model = "gpt-3.5-turbo-instruct"
            };

            try
            {
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
                var jsonRequest = JsonSerializer.Serialize(requestData);
                var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(apiUrl, httpContent);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                return ExtractResponseText(jsonResponse);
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

        private static string ExtractResponseText(string jsonResponse)
        {
            using (JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse))
            {
                // Access the root element of the JSON document
                JsonElement root = jsonDocument.RootElement;

                // Check if the "choices" property exists and retrieve it
                if (root.TryGetProperty("choices", out JsonElement choicesArray) && choicesArray.GetArrayLength() > 0)
                {
                    // Access the first choice's "text" property
                    JsonElement textElement = choicesArray[0].GetProperty("text");

                    // Check if the text element is a string and return its value
                    if (textElement.ValueKind == JsonValueKind.String)
                    {
                        return textElement.GetString();
                    }
                }
            }

            // Return an empty string if no valid text is found
            return string.Empty;
        }
    }
}
