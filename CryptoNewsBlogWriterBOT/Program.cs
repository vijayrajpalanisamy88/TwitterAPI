using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FirebaseHelper;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Services;
using LiteDB;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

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

            string imgUrl = await GenerateAndUploadBloggerImageAsync(getCryptoNews[0], credential, getCryptoNews[4]);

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
                    ""image"":  ""{imgUrl}""

                }}
                </script>
                <p>{getBlogContent}</p><br>
                <p> Sentiment Result: {getCryptoNews[5]}</p>
                <img src=""{imgUrl}"" alt=""Crypto News""  width=""600"" height=""400"" />",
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

        /// <summary>
        /// Generates a professional image using OpenAI gpt-image-1, saves it locally as a temp file,
        /// then uploads it to Medium's image CDN to obtain a permanent publicly accessible URL.
        /// Falls back to the provided fallbackUrl if any step fails.
        /// </summary>
        static async Task<string> GenerateAndUploadBloggerImageAsync(string prompt, UserCredential credential, string fallbackUrl)
        {
            const string openAiKey = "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";
            const string mediumToken = "2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2";
            const string imageGenUrl = "https://api.openai.com/v1/images/generations";
            const string mediumImageUrl = "https://api.medium.com/v1/images";

            string tempFile = null;
            try
            {
                // Step 1: Generate image with gpt-image-1 (returns base64)
                byte[] imageBytes;
                using (var genClient = new HttpClient())
                {
                    genClient.Timeout = TimeSpan.FromSeconds(120);
                    genClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", openAiKey);

                    var requestObject = new
                    {
                        model = "gpt-image-1",
                        size = "1024x1024",
                        quality = "medium",
                        n = 1,
                        prompt = $"Create a high-quality professional image related to cryptocurrency and finance. " +
                                 $"Clean, modern, suitable for a blog article. No text or watermarks. Topic: {prompt}"
                    };

                    Console.WriteLine("🔄 Generating AI image with gpt-image-1...");
                    var genContent = new StringContent(JsonSerializer.Serialize(requestObject), Encoding.UTF8, "application/json");
                    HttpResponseMessage genResponse = await genClient.PostAsync(imageGenUrl, genContent);
                    string genBody = await genResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"🔄 OpenAI Response: {genResponse.StatusCode}");

                    if (!genResponse.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"❌ OpenAI Error: {genBody}");
                        return fallbackUrl;
                    }

                    using (var jsonDoc = JsonDocument.Parse(genBody))
                    {
                        var root = jsonDoc.RootElement;
                        if (!root.TryGetProperty("data", out var dataArray) ||
                            dataArray.ValueKind != JsonValueKind.Array ||
                            dataArray.GetArrayLength() == 0 ||
                            !dataArray[0].TryGetProperty("b64_json", out var b64El))
                        {
                            Console.WriteLine("❌ Unexpected OpenAI response format");
                            return fallbackUrl;
                        }

                        string b64 = b64El.GetString();
                        if (string.IsNullOrWhiteSpace(b64))
                            return fallbackUrl;

                        imageBytes = Convert.FromBase64String(b64);
                    }
                }

                Console.WriteLine($"✅ Image generated ({imageBytes.Length / 1024} KB). Saving locally...");

                // Step 2: Save to local temp file
                tempFile = Path.Combine(Path.GetTempPath(), $"blogger_img_{Guid.NewGuid():N}.png");
                File.WriteAllBytes(tempFile, imageBytes);

                // Step 3: Upload to Medium image CDN — permanent publicly accessible URL,
                // no additional API setup required beyond the existing Medium token.
                Console.WriteLine("🔄 Uploading to Medium image CDN...");

                using (var uploadClient = new HttpClient())
                {
                    uploadClient.Timeout = TimeSpan.FromSeconds(60);

                    // Medium's parser requires an unquoted boundary — build the multipart body manually
                    string boundary = $"FormBoundary{Guid.NewGuid():N}";
                    byte[] header = Encoding.UTF8.GetBytes(
                        $"--{boundary}\r\n" +
                        "Content-Disposition: form-data; name=\"image\"; filename=\"article_image.png\"\r\n" +
                        "Content-Type: image/png\r\n\r\n");
                    byte[] footer = Encoding.ASCII.GetBytes($"\r\n--{boundary}--\r\n");

                    byte[] uploadBody;
                    using (var ms = new MemoryStream(header.Length + imageBytes.Length + footer.Length))
                    {
                        ms.Write(header, 0, header.Length);
                        ms.Write(imageBytes, 0, imageBytes.Length);
                        ms.Write(footer, 0, footer.Length);
                        uploadBody = ms.ToArray();
                    }

                    var uploadReq = new HttpRequestMessage(HttpMethod.Post, mediumImageUrl);
                    uploadReq.Headers.Add("Authorization", $"Bearer {mediumToken}");
                    uploadReq.Headers.Add("Accept", "application/json");
                    uploadReq.Content = new ByteArrayContent(uploadBody);
                    uploadReq.Content.Headers.TryAddWithoutValidation("Content-Type",
                        $"multipart/form-data; boundary={boundary}");

                    HttpResponseMessage uploadResponse = await uploadClient.SendAsync(uploadReq);
                    string uploadJson = await uploadResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"🔄 Medium CDN Upload: {uploadResponse.StatusCode}");

                    if (uploadResponse.IsSuccessStatusCode)
                    {
                        using (var upDoc = JsonDocument.Parse(uploadJson))
                        {
                            if (upDoc.RootElement.TryGetProperty("data", out var data) &&
                                data.TryGetProperty("url", out var urlEl))
                            {
                                string cdnUrl = urlEl.GetString();
                                if (!string.IsNullOrWhiteSpace(cdnUrl))
                                {
                                    Console.WriteLine($"✅ Image CDN URL: {cdnUrl}");
                                    return cdnUrl;
                                }
                            }
                        }
                    }

                    Console.WriteLine($"❌ Medium CDN upload failed: {uploadJson}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Image generation/upload error: {ex.GetType().Name} — {ex.Message}");
            }
            finally
            {
                if (tempFile != null && File.Exists(tempFile))
                    try { File.Delete(tempFile); } catch { }
            }

            Console.WriteLine($"⚠️ Using fallback image: {fallbackUrl}");
            return fallbackUrl;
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
                    var apiUrl = "https://api.openai.com/v1/chat/completions";

                    var requestData = new
                    {
                        model = "gpt-4o-mini",
                        messages = new[]
                        {
                            new
                            {
                                role = "user",
                                content = "Generate sub paragraph content with sub headings with bold text and break lines for blog page with <br> break tags  and  add html break tags <br> between each sub paragraphs mention crypto tickers and trending hashtags add \n to for every sub paragraphs \n  " + tweetContent
                            }
                        },
                        temperature = 0.7,
                        max_tokens = 700
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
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
                    var apiUrl = "https://api.openai.com/v1/chat/completions";

                    var requestData = new
                    {
                        model = "gpt-4o-mini",
                        messages = new[]
                        {
                            new
                            {
                                role = "user",
                                content = "Generate exactly 8 trending labels (comma-separated, without numbers or extra text) for SEO optimization, Google ranking, and indexing. The labels should be based on worldwide crypto news trends, avoiding duplicates. Ensure the total length does not exceed 190 characters. Only return the labels in a comma-separated format:\n\n" + tweetContent
                            }
                        },
                        temperature = 0.7,
                        max_tokens = 400
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;
                    JsonElement choicesArray = root.GetProperty("choices");

                    List<string> textList = new List<string>();

                    if (choicesArray.GetArrayLength() > 0)
                    {
                        JsonElement textElement = choicesArray[0].GetProperty("message").GetProperty("content");

                        if (textElement.ValueKind == JsonValueKind.String)
                        {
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


    }
}
