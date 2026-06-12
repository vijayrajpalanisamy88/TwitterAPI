using System;
using System.Collections.Generic;
using System.Net;
using Newtonsoft.Json;

namespace CoinMarketCapAPI
{
    public class Program
    {
        private const string ApiKey = "4e1f6bce-4d03-48c9-96e6-d2a3cabd7845"; // Replace with your CoinMarketCap API key

        public static void Main()
        {
            string cryptoSymbol = "BTC"; // Specify the cryptocurrency symbol you want to analyze

            try
            {
                string apiUrl = "https://pro-api.coinmarketcap.com/v2/cryptocurrency/info";
                string response = SendRequest(apiUrl);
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

        private static string SendRequest(string url)
        {
            using (var client = new WebClient())
            {
                client.Headers.Add("X-CMC_PRO_API_KEY", ApiKey);
                return client.DownloadString(url);
            }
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
