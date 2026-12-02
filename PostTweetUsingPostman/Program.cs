using System;
using System.Threading.Tasks;
using RestSharp;


namespace PostTweetUsingPostman
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var baseUrl = "https://api.getpostman.com"; // Postman API base URL
            var apiKey = AppSecrets.Get("POSTMAN_API_KEY"); // Replace with your Postman API key

            // The Postman API authenticates with the "X-Api-Key" header.
            using var client = new RestClient(baseUrl);
            client.AddDefaultHeader("X-Api-Key", apiKey);
            var request = new RestRequest("/collections", Method.Get);

            var response = await client.ExecuteAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                // Handle the response data here
                Console.WriteLine(response.Content);
            }
            else
            {
                Console.WriteLine($"Error: {response.ErrorMessage}");
            }


        }
    }
}
