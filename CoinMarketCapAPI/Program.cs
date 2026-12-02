using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CoinMarketCapAPI
{
    public class Program
    {
        private static readonly string ApiKey = AppSecrets.Get("COINMARKETCAP_API_KEY"); // Replace with your CoinMarketCap API key

        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task Main()
        {
            string cryptoSymbol = "BTC"; // Specify the cryptocurrency symbol you want to analyze

            try
            {
                string apiUrl = "https://pro-api.coinmarketcap.com/v2/cryptocurrency/info";
                string response = await SendRequest(apiUrl);
                CoinInfoResult result = JsonConvert.DeserializeObject<CoinInfoResult>(response);

                if (result.Status.ErrorCode == 0)
                {
                    CoinData coinData = result.Data[cryptoSymbol];

                    Console.WriteLine($"Cryptocurrency: {coinData.Name} ({coinData.Symbol})");
                    Console.WriteLine($"Website: {coinData.Urls.Website[0]}");
                    Console.WriteLine($"Description: {coinData.Description}");
                    Console.WriteLine($"Market Cap Rank: {coinData.CmcRank}");
                    Console.WriteLine($"Team Members:");

                    foreach (var teamMember in coinData.Team)
                    {
                        Console.WriteLine($"- {teamMember.Name} ({teamMember.Position})");
                    }

                    // Add more properties and analysis based on your requirements

                }
                else
                {
                    Console.WriteLine($"Error: {result.Status.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        private static async Task<string> SendRequest(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-CMC_PRO_API_KEY", ApiKey);
            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }

    public class CoinInfoResult
    {
        public CoinInfoStatus Status { get; set; }
        public Dictionary<string, CoinData> Data { get; set; }
    }

    public class CoinInfoStatus
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class CoinData
    {
        public string Name { get; set; }
        public string Symbol { get; set; }
        public List<TeamMember> Team { get; set; }
        public CoinUrls Urls { get; set; }
        public string Description { get; set; }
        public int CmcRank { get; set; }
        // Add more properties based on the data you want to analyze
    }

    public class CoinUrls
    {
        public List<string> Website { get; set; } // Website property instead of Urls
                                                  // Add more properties based on the available URLs
    }

    public class TeamMember
    {
        public string Name { get; set; }
        public string Position { get; set; }
    }
}
