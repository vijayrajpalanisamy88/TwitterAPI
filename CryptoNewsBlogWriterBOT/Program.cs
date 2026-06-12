using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using FirebaseHelper;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Blogger.v3;
using Google.Apis.Services;
using Newtonsoft.Json;
using LiteDB;
using System.Net.Http;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using JsonSerializer = System.Text.Json.JsonSerializer;
using System.Text.Json;
using System.Collections;
using System.Linq;

namespace CryptoNewsBlogWriterBOT
{
    class Program
    {

        public class Datum
        {
            public int id { get; set; }
            public string headline { get; set; }
            public string text { get; set; }
            public string date { get; set; }
        }

        public class Root
        {
            public List<Datum> data { get; set; }
            public int total_pages { get; set; }
        }


        static async Task Main(string[] args)
        {

            List<string> getCryptoNews = GetNewsTweetfromFirebaseAsync();

            // Replace these values with your actual credentials
            string clientId = "280293091039-opcuarjj52k9r41469bi7mcrhbtfv63f.apps.googleusercontent.com";
            string clientSecret = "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";
            //string blogId = "7333101496954814462"; // This is the ID of the blog you want to post to
            string blogId = "1620309740430055228"; // Cryptonewstalkies.com new blog.

            // Authenticate with the Blogger API
            UserCredential credential = GetCredential(clientId, clientSecret);
            BloggerService service = new BloggerService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "CryptoTalkies"
            });

             await ScanAndFixSoft404Posts(service, blogId);

            string getBlogContent = await EnhanceTweetContent(getCryptoNews[1]);

            List<string> getBlogContentReform = await EnhanceContent(getCryptoNews[1]);

            List<string> top = new List<string>
        {
            "Cryptocurrency News",
            "Blockchain Technology",
            "Bitcoin Updates",
            "Ethereum News",
            "Cryptocurrency Exchanges",
            "Technical Analysis",
            "Market Analysis and Predictions"

        };

            if (getBlogContentReform[0] == "")
            {
                getBlogContentReform = top;
            }

            //string imguRl = await EnhanceMediumContentImage(getCryptoNews[1]);

            #region Old Method of Post
            // Create the new post content
            //Post post = new Post
            //{
            //    Title = getCryptoNews[0],
            //    Content = $"<p>{getBlogContent}</p></br>   <p> Sentiment Result : {getCryptoNews[5]}</p><img src=\"{getCryptoNews[4]}\" alt=\"Image\" />",


            //    Labels = getBlogContentReform,
            //    //Labels = new[] { "Cryptocurrency News", "Blockchain Technology", "Bitcoin Updates", "Ethereum News",
            //    //    "Cryptocurrency Exchanges","Technical Analysis", 
            //    //    "Market Analysis and Predictions", "Crypto Events and Conferences", "Cryptocurrency Adoption",
            //    //    "Beginner's Guide to Cryptocurrency", "Cryptocurrency Interviews", "Crypto Industry Updates",
            //    //    "Cryptocurrency Guides and Tutorials", "Crypto Laws and Regulations", "Cryptocurrency Taxation",
            //    //    "Crypto Scams and Frauds", "Cryptocurrency Glossary", "Crypto Education and Learning", 
            //    //    "Latest Crypto Innovations" } // Optional: Add labels to the post
            //};
            #endregion


            //Post post = new Post
            //{
            //    Title = getCryptoNews[0],
            //    Content = $@"
            //    <script type=""application/ld+json"">
            //    {{
            //        ""@context"": ""https://schema.org"",
            //        ""@type"": ""NewsArticle"",
            //        ""headline"": ""{getCryptoNews[0]}"",
            //        ""description"": ""{getCryptoNews[1]}"",
            //        ""author"": {{
            //            ""@type"": ""Person"",
            //            ""name"": ""Crypto Talkies Author""
            //        }},
            //        ""datePublished"": ""{getCryptoNews[3]}"",
            //        ""mainEntityOfPage"": {{
            //            ""@type"": ""WebPage"",
            //            ""@id"": ""{getBlogContent}""
            //        }},
            //        ""publisher"": {{
            //            ""@type"": ""Organization"",
            //            ""name"": ""Crypto Talkies"",
            //            ""logo"": {{
            //                ""@type"": ""ImageObject"",
            //                ""url"": ""https://cryptotalkies.net/logo.png""
            //            }}
            //        }},
            //        ""image"": {{
            //            ""@type"": ""ImageObject"",
            //            ""url"": ""{getCryptoNews[4]}"",
            //            ""width"": 800,
            //            ""height"": 600
            //        }}
            //    }}
            //    </script>
            //    <p>{getBlogContent}</p><br>
            //    <p> Sentiment Result: {getCryptoNews[5]}</p>
            //    <img src=""{getCryptoNews[4]}"" alt=""Crypto News""  width=""600"" height=""400"" />",
            //    Labels = getBlogContentReform
            //};
            Post post = new Post
            {
                Title = getCryptoNews[0],
                Content = $@"
                <script type=""application/ld+json"">
                {{
                    ""@context"": ""https://schema.org"",
                    ""@type"": ""NewsArticle"",
                    ""headline"": ""{getCryptoNews[0]}"",
                    ""description"": ""{getCryptoNews[1]}"",
                    ""author"": {{
                        ""@type"": ""Person"",
                        ""name"": ""Crypto Talkies Author""
                    }},
                    ""datePublished"": ""{getCryptoNews[3]}"",
                    ""image"":  ""{getCryptoNews[4]}""
                       
                }}
                </script>
                <p>{getBlogContent}</p><br>
                <p> Sentiment Result: {getCryptoNews[5]}</p>
                <img src=""{getCryptoNews[4]}"" alt=""Crypto News""  width=""600"" height=""400"" />",
                Labels = getBlogContentReform
            };



            try
            {
                // Insert the post into the specified blog
                Post insertedPost = service.Posts.Insert(post, blogId).Execute();
                Console.WriteLine("Post created successfully. Post URL: " + insertedPost.Url);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }


        }

        static UserCredential GetCredential(string clientId, string clientSecret)
        {
            return GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                new[] { BloggerService.Scope.Blogger },
                "user",
                System.Threading.CancellationToken.None,
                new Google.Apis.Util.Store.FileDataStore("Blogger.PostExample.Auth.Store")
            ).Result;
        }

        private static List<string> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<Article>)fh.GetAllNewsSliderAsync().Result;
            string publishedAt = ar[0].PublishedAt;

            string newcontent = ar[0].Content;

            string newurl = ar[0].UrlToImage;

            string newsentiment = ar[0].Sentiment;

            string publisher = ar[0].Author;

            string description = ar[0].Description;

            string title = ar[0].Title;

            List<string> TweetContentList = new List<string>();
            string TweetContent = "";

            int strlen = newcontent.Length;
            string tweetcont = string.Empty;


            TweetContent = tweetcont + "\n #Bitcoin #CryptoNews  ";
            TweetContentList.Add(title);
            TweetContentList.Add(description);
            TweetContentList.Add(publisher);
            TweetContentList.Add(publishedAt);
            TweetContentList.Add(newurl);
            TweetContentList.Add(newsentiment);
            return TweetContentList;
        }

        static async Task<string> EnhanceTweetContent(string tweetContent)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    var apiUrl = "https://api.openai.com/v1/completions";

                    var requestData = new
                    {
                        prompt = "Generate sub paragraph content with sub headings with bold text and break lines for blog page with <br> break tags  and  add html break tags <br> between each sub paragraphs mention crypto tickers and trending hashtags add \n to for every sub paragraphs \n  " + tweetContent,
                        temperature = 0.7,
                        max_tokens = 700,
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();
                    //  generatedText = generatedText.Replace("\"", "");
                    //generatedText = generatedText.Replace("\n", "");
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

        static async Task<List<string>> EnhanceContent(string tweetContent)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    var apiUrl = "https://api.openai.com/v1/completions";

                    var requestData = new
                    {
                        prompt = "Generate exactly 8 trending labels (comma-separated, without numbers or extra text) for SEO optimization, Google ranking, and indexing. The labels should be based on worldwide crypto news trends, avoiding duplicates. Ensure the total length does not exceed 190 characters. Only return the labels in a comma-separated format:\n\n" + tweetContent,
                        temperature = 0.7,
                        max_tokens = 400, // Adjust based on response length
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;
                    // Retrieve the JSON property "choices" as an array
                    JsonElement choicesArray = root.GetProperty("choices");

                    // Initialize a list of strings to store the text values
                    List<string> textList = new List<string>();

                    if (choicesArray.GetArrayLength() > 0)
                    {
                        // Retrieve the text property of the first element in the "choices" array
                        JsonElement textElement = choicesArray[0].GetProperty("text");

                        // Check if the text property exists and is a string
                        if (textElement.ValueKind == JsonValueKind.String)
                        {
                            // Add the text value to the list
                            textList.Add(textElement.GetString());
                        }
                    }


                    // List<string> generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();
                    //generatedText = generatedText.Replace("\"", "");
                    //generatedText = generatedText.Replace("\n", "");
                    // Extract and return the generated text from the response
                    return textList;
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

        static async Task ScanAndFixSoft404Posts(BloggerService service, string blogId)
        {
            try
            {
                Console.WriteLine("Fetching posts...");

                var request = service.Posts.List(blogId);
                request.MaxResults = 500; // Adjust as needed
                var posts = await request.ExecuteAsync();

                if (posts.Items == null || posts.Items.Count == 0)
                {
                    Console.WriteLine("No posts found in the blog.");
                    return;
                }

                Console.WriteLine($"Total Posts Found: {posts.Items.Count}");

                foreach (var post in posts.Items)
                {
                    Console.WriteLine($"Checking post: {post.Url} - Content length: {post.Content?.Length ?? 0}");

                    if (string.IsNullOrWhiteSpace(post.Content) ||
                        post.Content.Length < 50 ||
                        post.Content.IndexOf("Page Not Found", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        post.Content.IndexOf("No posts found", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        post.Content.IndexOf("This page doesn't exist", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        Console.WriteLine($"Soft 404 detected: {post.Url} - Deleting...");


                        try
                        {
                            await service.Posts.Delete(blogId, post.Id).ExecuteAsync();
                            Console.WriteLine($"Deleted soft 404 post: {post.Url}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error deleting post {post.Url}: {ex.Message}");
                        }
                    }
                }

                Console.WriteLine("Soft 404 scan and fixes completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scanning soft 404 posts: {ex.Message}");
            }
        }

        //static async Task<string> EnhanceMediumContentImage(string ImageGen)
        //{
        //    string imageURL = string.Empty;
        //    using (var httpClient = new HttpClient())
        //    {
        //        try
        //        {
        //            var apiKey = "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";
        //            // OpenAI API endpoint
        //            string apiUrl = "https://api.openai.com/v1/images/generations";

        //            // Request payload
        //            string requestBody = @"{
        //    ""model"": ""dall-e-3"",
        //    ""quality"":""standard"",
        //    ""prompt"": "" Generate image without any text or words inside the image about this content" + ImageGen + @""",
        //    ""n"": 1,
        //    ""size"": ""1024x1024""
        //}";

        //            using (HttpClient httpClien = new HttpClient())
        //            {
        //                // Set OpenAI API Key in request headers
        //                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        //                // Create StringContent for the request body
        //                StringContent content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");

        //                // Send POST request to OpenAI API
        //                HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

        //                // Handle response
        //                if (response.IsSuccessStatusCode)
        //                {
        //                    // Read response content as string
        //                    string responseBody = await response.Content.ReadAsStringAsync();
        //                    // Parse the JSON response to get the generated image URL

        //                    // Parse the JSON string into a JsonDocument

        //                    using (JsonDocument jsonDoc = JsonDocument.Parse(responseBody))
        //                    {
        //                        // Get the root element of the JSON
        //                        JsonElement root = jsonDoc.RootElement;

        //                        // Navigate to the "data" array
        //                        if (root.TryGetProperty("data", out JsonElement dataElement) && dataElement.ValueKind == JsonValueKind.Array)
        //                        {
        //                            // Assuming there's only one object in the array
        //                            JsonElement firstObject = dataElement[0];

        //                            // Get the "url" property
        //                            if (firstObject.TryGetProperty("url", out JsonElement urlElement) && urlElement.ValueKind == JsonValueKind.String)
        //                            {
        //                                string url = urlElement.GetString();
        //                                imageURL = url;
        //                                Console.WriteLine("URL: " + url);
        //                            }
        //                            else
        //                            {
        //                                Console.WriteLine("URL property not found or not a string.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            Console.WriteLine("Data array not found or is not an array.");
        //                        }
        //                    }


        //                    //var json = JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody);
        //                    //if (json.ContainsKey("image_url"))
        //                    //{
        //                    //    imageURL = json["image_url"];
        //                    //}
        //                    //else
        //                    //{
        //                    //    Console.WriteLine("Failed to retrieve image URL from response.");
        //                    //}

        //                    //Console.WriteLine(responseBody); // You can parse this JSON response as needed
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
        //                }
        //            }


        //            // Extract and return the generated text from the response
        //            return imageURL;
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            Console.WriteLine($"HTTP Request Exception: {ex.Message}");
        //            throw;
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Error: {ex.Message}");
        //            throw;
        //        }
        //    }
        //}

    }
}
