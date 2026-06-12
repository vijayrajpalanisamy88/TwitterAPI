using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Firebase.Database;
using FirebaseNetAPICSharp;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Web;
using Mono.Web;

namespace GetNewCoinListingDetails
{
    internal class Program
    {
        private static string API_KEY = "de1bc0fd-d650-4bd7-8d47-01e5842b6141";
        static async Task Main(string[] args)
        {
           

            string geticonURL = await GetCoinIcon(API_KEY, "WIBE");
            geticonURL = geticonURL.Replace("64x64", "32x32");
            string exchangeiconURL = await GetExchangeIcon(API_KEY, "binance");
            exchangeiconURL = exchangeiconURL.Replace("64x64", "32x32");

        }


        static async Task<string> GetCoinIcon(string apiKey, string coinSlug)
        {
            string coinIconUrl = string.Empty;
            string url = "https://pro-api.coinmarketcap.com/v1/cryptocurrency/info?symbol=" + coinSlug;

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("X-CMC_PRO_API_KEY", apiKey);

                try
                {
                    var response = await httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse the JSON response
                    var json = JObject.Parse(jsonResponse);

                    // Extract the logo URL from the JSON response
                    if (json["data"][coinSlug] != null)
                    {
                        coinIconUrl = json["data"][coinSlug]["logo"].ToString();
                    }
                    else
                    {
                        Console.WriteLine($"Coin {coinSlug} not found in the response.");
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }

            return coinIconUrl;
        }

        static async Task<string> GetExchangeIcon(string apiKey, string exchangeSlug)
        {
            string url = "https://pro-api.coinmarketcap.com/v1/exchange/info?slug="+ exchangeSlug;
            string exchangeIconUrl = string.Empty;
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Add("X-CMC_PRO_API_KEY", apiKey);

                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var jsonResponse = await response.Content.ReadAsStringAsync();

                // Parse the JSON response
                var json = JObject.Parse(jsonResponse);
                // Ensure that "data" and the specific exchange exist in the response
                if (json["data"] != null && json["data"][exchangeSlug] != null)
                {
                    exchangeIconUrl = json["data"][exchangeSlug]["logo"].ToString();
                }
                else
                {
                    Console.WriteLine($"Exchange {exchangeSlug} not found in the response.");
                }
                Console.WriteLine($"Exchange {exchangeSlug} not found.");
            }
            return exchangeIconUrl;
        }
    }
}
