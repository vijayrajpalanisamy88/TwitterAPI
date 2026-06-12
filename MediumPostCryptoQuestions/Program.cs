using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Renci.SshNet;
using System.Net.Http.Headers;
using ClosedXML.Excel;

namespace MediumPostCryptoQuestions
{
    internal class Program
    {
        private static readonly HttpClient redditclient = new HttpClient();
        static async Task Main(string[] args)
        {
            string filePath = @"C:\Users\HIIII\source\repos\TwitterAPI\MediumPostCryptoQuestions\Medium_Questions_Content.xlsx"; // Path to your Excel file

            //string filePath = @"C:\Users\Administrator\Desktop\Crypto Talkies\Crypto Talkies Automated Jobs\MediumPostCryptoQuestions\Medium_Questions_Content.xlsx"; // Path to your Excel file
            List<string> questions = new List<string>();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1); // Assuming the data is on the first sheet

                //while (!worksheet.Row(1).IsEmpty())
                //{
                    var question = worksheet.Cell("A1").GetString(); // Get question from the first cell in the row
                    questions.Add(question); // Add question to the list
                    worksheet.Row(1).Delete(); // Delete the row after reading
                //}

                workbook.Save(); // Save changes to the file after deletions
            }
            if (questions != null)

            {
                string mediumText = questions[0];


               string getText = await EnhanceMediumContent(mediumText);
               string imgURL = await EnhanceMediumContentImage(mediumText);


                await SendPostRequestAsync(mediumText, getText, imgURL);
            }
            #region Basic Info
            // Your Medium Integration Token
            // string token = "203e0119e46fee3749c1eba935c048e8c43a8f0d78b9c156f0643854a79cf6b6b";

            // The content of the post
            //string title = "Your Post Title";
            //string contentFormat = "html"; // or "markdown"
            //string content = "<h1>Your Post Content</h1>";
            //string tags = "tag1,tag2"; // Optional tags
            //string publishStatus = "draft"; // or "public"

            //// Get user details to obtain the userId
            ////var user = await GetUserAsync(token);
            ////string userId = user["data"]["id"].ToString();
            //string userId = "17a65792adc27901d8f731350ddfa233591b07e9c5f579eefc87f3992debfb488";
            //_ = MediumPostContent();

            #endregion
        }

        static async Task SendPostRequestAsync(string gettitle, string articlecontent, string imgURL)
        {
            // articlecontent = articlecontent.Replace("\n", "<br>");
            using (HttpClient client = new HttpClient())
            {
                // Create the request
                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.medium.com/v1/users/1cbaead31d28895e07bba0f8f9092b7f271fcf8059f19162fcd0f809617ce4682/posts");

                // Add headers
                request.Headers.Add("Authorization", "Bearer 2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2");
                request.Headers.Add("Cookie", "_cfuvid=VOIZAEyDvfAliGSV06NweC6_bIKyQNVLa7ZwaEOLXtI-1730629929092-0.0.1.1-604800000; sid=1:YalPjS331ucGJfaHqVWFpynv3KhbFOi3dKk4b5qTyKLu9461ksr9tYezfQWJB7CI; uid=lo_834e76591593");

                // Split article content into paragraphs
                string[] paragraphs = articlecontent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                // Construct HTML content with paragraphs and image in between
                StringBuilder htmlBuilder = new StringBuilder();
                int coun = paragraphs.Count();
                int i = 0;
                foreach (string paragraph in paragraphs)
                {
                    htmlBuilder.Append($"<p>{paragraph}</p>");

                    if (i == coun / 2)
                    {
                        htmlBuilder.Append("<br>");
                        htmlBuilder.Append($"<img src=\"{imgURL}\" alt=\"{gettitle}\" width=\"400\" height=\"00\">");
                        htmlBuilder.Append("<br>");
                    }

                    i++;
                }

                string htmlContent = htmlBuilder.ToString();

                // Escape double quotes in htmlContent
                htmlContent = htmlContent.Replace("\"", "\\\"");

                //  string htmlContent = $"<img src=\"{imgURL}\" alt=\"{gettitle}\" width=\"400\" height=\"400\"><br>{articlecontent}";

                var content = new StringContent(
                    $@"{{
        ""title"": ""{gettitle}"",
        ""contentFormat"": ""html"",
        ""content"": ""{htmlContent}"",
        ""canonicalUrl"": ""https://medium.com/@cryptotalkies/{gettitle.ToLower().Replace(" ", "-")}"",
        ""tags"": [
            ""Crypto"", 
            ""Blockchain"", 
            ""Cryptocurrency"",
            ""Bitcoin"",
            ""Crypto News""
        ]
    }}",
                    Encoding.UTF8,
                    "application/json"
                );

                request.Content = content;

                try
                {
                    // Send the request
                    var response = await client.SendAsync(request);

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the response content as a string
                    string responseBody = await response.Content.ReadAsStringAsync();

                    // Output the response body
                    Console.WriteLine(responseBody);
                }
                catch (HttpRequestException e)
                {
                    // Handle any errors that occurred during the request
                    Console.WriteLine("Request error: " + e.Message);
                }
            }
        }

        static async Task<string> EnhanceMediumContent(string mediumContent)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    var apiUrl = "https://api.openai.com/v1/completions";

                    var requestData = new
                    {
                        //prompt = " Generate this content for medium post to reach more people with crypto trending hash tags \n  " + mediumContent ,
                        prompt = "Write a Medium post article about this " + mediumContent + " content. Include an engaging content along with bold suitable headings and a conclusion. Use a conversational tone along with sub headings.",
                        temperature = 0.7,
                        max_tokens = 4000,
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();

                    // Extract and return the generated text from the response
                    return generatedText;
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
        }

        static async Task<string> EnhanceMediumContentImage(string ImageGen)
        {
            string imageURL = string.Empty;
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    // OpenAI API endpoint
                    string apiUrl = "https://api.openai.com/v1/images/generations";

                    // Request payload
                    string requestBody = @"{
            ""model"": ""dall-e-3"",
            ""quality"":""standard"",
            ""prompt"": "" Generate image without any text or words inside the image about this content" + ImageGen + @""",
            ""n"": 1,
            ""size"": ""1024x1024""
        }";

                    using (HttpClient httpClien = new HttpClient())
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
                            // Parse the JSON response to get the generated image URL

                            // Parse the JSON string into a JsonDocument

                            using (JsonDocument jsonDoc = JsonDocument.Parse(responseBody))
                            {
                                // Get the root element of the JSON
                                JsonElement root = jsonDoc.RootElement;

                                // Navigate to the "data" array
                                if (root.TryGetProperty("data", out JsonElement dataElement) && dataElement.ValueKind == JsonValueKind.Array)
                                {
                                    // Assuming there's only one object in the array
                                    JsonElement firstObject = dataElement[0];

                                    // Get the "url" property
                                    if (firstObject.TryGetProperty("url", out JsonElement urlElement) && urlElement.ValueKind == JsonValueKind.String)
                                    {
                                        string url = urlElement.GetString();
                                        imageURL = url;
                                        Console.WriteLine("URL: " + url);
                                    }
                                    else
                                    {
                                        Console.WriteLine("URL property not found or not a string.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Data array not found or is not an array.");
                                }
                            }


                            //var json = JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody);
                            //if (json.ContainsKey("image_url"))
                            //{
                            //    imageURL = json["image_url"];
                            //}
                            //else
                            //{
                            //    Console.WriteLine("Failed to retrieve image URL from response.");
                            //}

                            //Console.WriteLine(responseBody); // You can parse this JSON response as needed
                        }
                        else
                        {
                            Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                        }
                    }


                    // Extract and return the generated text from the response
                    return imageURL;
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
        }


    }
}
