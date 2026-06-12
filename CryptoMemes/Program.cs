using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Text.RegularExpressions;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace CryptoMemes
{

    class GoogleSearchResult
    {
        [JsonProperty("items")]
        public List<GoogleSearchResultItem> Items { get; set; }
    }

    class GoogleSearchResultItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("snippet")]
        public string Snippet { get; set; }
    }

    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Create an HttpClient instance to make the API request
            //var client = new HttpClient();

            //// Make the API request to retrieve a random crypto meme
            //var response = client.GetAsync("https://cryptomemeapi.com/api/getRandomMeme").Result;

            //// Parse the JSON response to extract the meme image URL
            //var responseJson = JObject.Parse(response.Content.ReadAsStringAsync().Result);
            //var memeUrl = responseJson["url"].ToString();

            //// Download the meme image and save it to your local machine
            //var imageBytes = client.GetByteArrayAsync(memeUrl).Result;
            //System.IO.File.WriteAllBytes(@"C:\temp\crypto-meme.jpg", imageBytes);


            // Your OpenAI API key
            string apiKey = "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";


            // OpenAI API endpoint
            string apiUrl = "https://api.openai.com/v1/images/generations";

            // Request payload
            string requestBody = @"{
            ""model"": ""dall-e-3"",
            ""quality"":""standard"",
            ""prompt"": ""🚀 Crypto is on fire! 🔥 Don't miss out on the top 10 coins to watch: #SOL #UNI #TON #BNB #LINK #WIF #BYTE #ALGO #AGIX #USDT 🚀 Which one will make it to the moon? 🌕 #HOPPY #GORILLA #AAVE #WOW #BEFE #XMR #ZRO #MGC #PEPE #DADDY"",
            ""n"": 1,
            ""size"": ""1024x1024""
        }";

            // Create HttpClient
            using (HttpClient httpClient = new HttpClient())
            {
                // Set OpenAI API Key in request headers
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                // Create StringContent for the request body
                StringContent content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");

                // Send POST request to OpenAI API
                HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                // Handle response
                if (response.IsSuccessStatusCode)
                {
                    // Read response content as string
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(responseBody); // You can parse this JSON response as needed
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                }
            }

            string url = "https://cryptocurrencyalerting.com/assets/img/exchanges"; // Replace with the actual URL of the folder

            List<string> pngUrls = await GetPngUrls(url);

            foreach (string pngUrl in pngUrls)
            {
                await DownloadFile(pngUrl);
            }

            Console.WriteLine("Download completed.");


        }

        static async Task<List<string>> GetPngUrls(string url)
        {
            List<string> pngUrls = new List<string>();

            using (HttpClient client = new HttpClient())
            {
                string htmlContent = await client.GetStringAsync(url);

                // Simple regex to find PNG file URLs in the HTML content
                Regex regex = new Regex(@"<a\s+[^>]*href=(['""])(?:(?=(\\?))\2.)*?\1", RegexOptions.IgnoreCase);
                MatchCollection matches = regex.Matches(htmlContent);

                foreach (Match match in matches)
                {
                    string hrefValue = match.Groups[0].Value;

                    // Check if the URL ends with .png
                    if (hrefValue.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        // Construct the full URL by combining the base URL and the relative URL
                        string fullUrl = new Uri(new Uri(url), hrefValue.Trim('\'', '\"')).AbsoluteUri;
                        pngUrls.Add(fullUrl);
                    }
                }
            }

            return pngUrls;
        }


        static async Task DownloadFile(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                byte[] fileBytes = await client.GetByteArrayAsync(url);

                // Extract the file name from the URL
                string fileName = Path.GetFileName(new Uri(url).LocalPath);

                // Save the file to the current directory
                File.WriteAllBytes(fileName, fileBytes);

                Console.WriteLine($"File {fileName} downloaded.");
            }
        }

     
    }
}
