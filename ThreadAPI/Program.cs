using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Pinterest
{

    public class Pinterest
    {
        static async Task Main(string[] args)
        {
            // Your Pinterest API access token
            string accessToken = "YOUR_ACCESS_TOKEN";

            // Create a pin data
            string pinData = "{\"board\":\"YOUR_BOARD_ID\",\"note\":\"Test pin\",\"image_url\":\"https://example.com/image.jpg\",\"link\":\"https://example.com\"}";

            // Pinterest API endpoint for creating a pin
            string apiUrl = "https://api.pinterest.com/v5/pins/?access_token=" + accessToken;

            // Create HttpClient instance
            using (HttpClient client = new HttpClient())
            {
                // Create a POST request
                var content = new StringContent(pinData, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(apiUrl, content);

                // Check if request was successful
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Pin created successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to create pin. Error: " + response.StatusCode);
                }
            }
        }

    }
}
