using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace FacebookMainPageCryptoNewsPost
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string accessToken = AppSecrets.Get("FACEBOOK_ACCESS_TOKEN_2");
            string message = "Hello, world!";

            using var httpClient = new HttpClient();

            // Create the request content with the necessary parameters
            var requestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("access_token", accessToken)
            });

            // Send the POST request to the /me/feed endpoint
            using var response = await httpClient.PostAsync("https://graph.facebook.com/me/feed", requestContent);

            // Read the response content
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Post created successfully.");
            }
            else
            {
                Console.WriteLine("Error creating post: " + responseContent);
            }
        }
    }
}
