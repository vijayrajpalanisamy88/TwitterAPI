using Newtonsoft.Json;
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
            string accessToken = "EAApRlKOolRwBAI65P0ICB00eWBKbZCVd3P4gy2hez3GpVFWZA1Qos7KoId2LDOZCYUAalGZC36XHlZCEXBt10Y1xAlHZC6QsuJNeofjm2uEjrJK1SLm6ZA729fD3ZBewiNT47Yybj1Ss9ZA1jdskRe0mIHtbiHqZAroXUx3ZAvgD7C9fR55fXWjrUReSBKvLMc9otKGXSO7YZCCCJjx92M3JFCtF";
            string message = "Hello, world!";

            var httpClient = new HttpClient();

            // Create the request content with the necessary parameters
            var requestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("access_token", accessToken)
            });

            // Send the POST request to the /me/feed endpoint
            var response = await httpClient.PostAsync("https://graph.facebook.com/me/feed", requestContent);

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
