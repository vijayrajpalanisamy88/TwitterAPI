using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Authenticators;


namespace PostTweetUsingPostman
{
    internal class Program
    {
        [Obsolete]
        static void Main(string[] args)
        {
            var baseUrl = "https://api.getpostman.com"; // Postman API base URL
            var apiKey = "PMAK-64f467398adbe5002a8d5a4d-9ce1079e1765fb4ad1fbb6ad6ab0aa9929"; // Replace with your Postman API key

            var client = new RestClient(baseUrl);
            client.Authenticator = new ApiKeyAuthenticator(apiKey, "");
            var request = new RestRequest("/collections", Method.GET);

            var response = client.Execute(request);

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
