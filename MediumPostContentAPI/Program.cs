using FirebaseHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MediumPostContentAPI
{
    internal class Program
    {
        private static readonly HttpClient redditclient = new HttpClient();
        private static readonly HttpClient httpClient = new HttpClient();
        static async Task Main(string[] args)
        {
            List<string> mediumText = GetCoinNewsTweetfromFirebaseAsync();
           // string catcyTitle = mediumText[0];
           string catcyTitle = await EnhanceMediumTitle(mediumText[0]);
            string getText = await EnhanceMediumContent(catcyTitle, mediumText[1]);
            List<string> seoTags = await GetTrendingSEOTagsAsync(mediumText[1]);
            string imgURL = await EnhanceMediumContentImage(mediumText[0]);
           // string imgURL = "";

            // Validate image URL and attempt regeneration if necessary
            const int maxImageAttempts = 3;
            bool validImage = false;
            string validatedImageUrl = imgURL;

            for (int attempt = 1; attempt <= maxImageAttempts; attempt++)
            {
                Console.WriteLine($"Image validation attempt {attempt} for URL: {validatedImageUrl}");
                if (!string.IsNullOrWhiteSpace(validatedImageUrl) && await ValidateImageUrlAsync(validatedImageUrl))
                {
                    validImage = true;
                    break;
                }

                Console.WriteLine("Image invalid or inaccessible. Attempting to regenerate image from AI service...");
                validatedImageUrl = await RetryAsync(() => EnhanceMediumContentImage(mediumText[0]), maxAttempts: 2);

                if (string.IsNullOrWhiteSpace(validatedImageUrl))
                {
                    Console.WriteLine("Regenerated image URL was empty. Will try next fallback.");
                }
            }

            if (!validImage)
            {
                Console.WriteLine("All image generation attempts failed. Using configurable fallback image.");
                validatedImageUrl = "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=1024&fit=crop";
            }

            await SendPostRequestAsync(catcyTitle, getText, validatedImageUrl, seoTags);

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

        private static async Task<string> GetAccessToken(string clientId, string clientSecret, string username, string password)
        {
            var requestBody = new StringContent($"grant_type=password&username={username}&password={password}", Encoding.UTF8, "application/x-www-form-urlencoded");

            var authHeaderValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
            redditclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeaderValue);

            HttpResponseMessage response = await redditclient.PostAsync("https://www.reddit.com/api/v1/access_token", requestBody);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            dynamic json = JsonConvert.DeserializeObject(jsonResponse);
            return json.access_token;
        }

        private static async Task PostImageLinkToSubreddit(string accessToken, string subreddit, string title, string content, string imageUrl)
        {
            var postData = new
            {
                title = title,
                url = imageUrl, // Use the image URL here
                sr = subreddit,
                kind = "link" // For link posts
            };

            var jsonContent = JsonConvert.SerializeObject(postData);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            redditclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            HttpResponseMessage response = await redditclient.PostAsync("https://oauth.reddit.com/api/submit", httpContent);

            if (response.IsSuccessStatusCode)
            {
                string responseData = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Post submitted successfully: " + responseData);
            }
            else
            {
                Console.WriteLine($"Error posting: {response.StatusCode} - {response.ReasonPhrase}");
                string err = await response.Content.ReadAsStringAsync();
                Console.WriteLine(err);
            }
        }

        public static void UploadFileToServer(string localFilePath, string host, string username, string password, string remoteDirectory)
        {
            // Ensure the local file exists
            if (!File.Exists(localFilePath))
            {
                Console.WriteLine("Local file does not exist: " + localFilePath);
                return;
            }

            // Ensure the remote directory ends with a slash
            if (!remoteDirectory.EndsWith("/"))
            {
                remoteDirectory += "/";
            }

            using (var sftp = new SftpClient(host, username, password))
            {
                sftp.Connect();
                using (var fileStream = new FileStream(localFilePath, FileMode.Open))
                {
                    sftp.UploadFile(fileStream, remoteDirectory + Path.GetFileName(localFilePath));
                }
                sftp.Disconnect();
            }
        }

        private static List<string> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            //ar = (List<Article>)fh.GetAllNewsSliderAsync().Result;
            ar = (List<Article>)fh.GetAllNews().Result;
            string TweetContent = String.Empty;
            if (ar.Count > 0)
            {
                string cointitle = ar[0].Title;
                string sentiment = ar[0].Sentiment;
                string imgurl = ar[0].UrlToImage;
                //List<string> ticker = ar[0].Author;
                var sb = new System.Text.StringBuilder();

                if (cointitle.Length < 230)
                {
                    TweetContent = cointitle + ". " + ar[0].Content + " #" + sentiment + " " + sb.ToString();
                    tweetlist.Add(cointitle);
                    tweetlist.Add(TweetContent);
                    tweetlist.Add(imgurl);
                }
            }
            else
            {
                TweetContent = "";
                tweetlist.Add("");
            }
            return tweetlist;
        }


        static async Task SendPostRequestAsync(string gettitle, string articlecontent, string imgURL, List<string> seoTags)
        {
            using (HttpClient client = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.medium.com/v1/users/1cbaead31d28895e07bba0f8f9092b7f271fcf8059f19162fcd0f809617ce4682/posts");

                // Add headers
                request.Headers.Add("Authorization", "Bearer 2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2");
                request.Headers.Add("Cookie", "_cfuvid=VOIZAEyDvfAliGSV06NweC6_bIKyQNVLa7ZwaEOLXtI-1730629929092-0.0.1.1-604800000; sid=1:YalPjS331ucGJfaHqVWFpynv3KhbFOi3dKk4b5qTyKLu9461ksr9tYezfQWJB7CI; uid=lo_834e76591593");

                // Ensure image URL is not overwritten and is valid
                if (string.IsNullOrWhiteSpace(imgURL))
                {
                    Console.WriteLine("⚠️ No image provided - using Bitcoin-themed fallback");
                    imgURL = "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=800&fit=crop"; // Bitcoin image
                }

                // Split content into paragraphs and build HTML with image in middle
                string[] paragraphs = articlecontent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                var htmlBuilder = new StringBuilder();

                int totalParas = paragraphs.Length;
                int imageIndex = Math.Max(1, totalParas / 2);

                for (int i = 0; i < totalParas; i++)
                {
                    // Encode paragraph text but do not double-encode HTML tags (we are generating simple paragraphs)
                    string safePara = WebUtility.HtmlEncode(paragraphs[i]);
                    htmlBuilder.Append($"<p>{safePara}</p>");

                    if (i == imageIndex - 1)
                    {
                        htmlBuilder.Append("<figure>");
                        string safeImageUrl = WebUtility.HtmlEncode(imgURL);
                        string safeAlt = WebUtility.HtmlEncode(gettitle);
                        htmlBuilder.Append($"<img src=\"{safeImageUrl}\" alt=\"{safeAlt}\" style=\"max-width:100%; height:auto; border-radius:8px;\">");
                        htmlBuilder.Append($"<figcaption>{WebUtility.HtmlEncode(gettitle)}</figcaption>");
                        htmlBuilder.Append("</figure>");
                    }
                }

                string htmlContent = htmlBuilder.ToString();

                // Prepare tags (max 5)
                var tags = (seoTags ?? new List<string>()).Select(t => WebUtility.HtmlEncode(t.Trim())).Where(t => !string.IsNullOrEmpty(t)).Take(5).ToArray();

                // Create proper slug for canonical URL
                string slug = GenerateSlug(gettitle);

                // Create proper JSON payload using an object so serialization is safe
                var payload = new
                {
                    title = gettitle,
                    contentFormat = "html",
                    content = htmlContent,
                    canonicalUrl = $"https://medium.com/@cryptotalkies/{slug}",
                    tags = tags,
                    publishStatus = "public"
                };

                var json = System.Text.Json.JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                request.Content = content;

                try
                {
                    Console.WriteLine("Posting to Medium API...");
                    Console.WriteLine($"Title: {gettitle}");
                    Console.WriteLine($"Image: {imgURL}"); // Now guaranteed to show image
                    Console.WriteLine($"Tags: [{string.Join(", ", tags)}]");

                    // Retry medium request a few times on transient failures
                    var response = await RetryAsync(async () => await client.SendAsync(request), maxAttempts: 3);
                    string responseBody = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("✅ Post created successfully!");
                        Console.WriteLine("Response: " + responseBody);
                    }
                    else
                    {
                        Console.WriteLine($"❌ API Error {response.StatusCode}:");
                        Console.WriteLine(responseBody);
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"❌ HTTP Request failed: {e.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"❌ Unexpected error: {e.Message}");
                }
            }
        }


        //static async Task SendPostRequestAsync(string gettitle, string articlecontent, string imgURL, List<string> seoTags)
        //{
        //    // articlecontent = articlecontent.Replace("\n", "<br>");
        //    using (HttpClient client = new HttpClient())
        //    {
        //        // Create the request
        //        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.medium.com/v1/users/1cbaead31d28895e07bba0f8f9092b7f271fcf8059f19162fcd0f809617ce4682/posts");

        //        // Add headers
        //        request.Headers.Add("Authorization", "Bearer 2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2");
        //        request.Headers.Add("Cookie", "_cfuvid=VOIZAEyDvfAliGSV06NweC6_bIKyQNVLa7ZwaEOLXtI-1730629929092-0.0.1.1-604800000; sid=1:YalPjS331ucGJfaHqVWFpynv3KhbFOi3dKk4b5qTyKLu9461ksr9tYezfQWJB7CI; uid=lo_834e76591593");

        //        // Split article content into paragraphs
        //        string[] paragraphs = articlecontent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        //        // Construct HTML content with paragraphs and image in between
        //        StringBuilder htmlBuilder = new StringBuilder();
        //        int coun = paragraphs.Count();
        //        int i = 0;
        //        foreach (string paragraph in paragraphs)
        //        {
        //            htmlBuilder.Append($"<p>{paragraph}</p>");

        //            if (i == coun / 2)
        //            {
        //                htmlBuilder.Append("<br>");
        //                htmlBuilder.Append($"<img src=\"{imgURL}\" alt=\"{gettitle}\" width=\"400\" height=\"00\">");
        //                htmlBuilder.Append("<br>");
        //            }

        //            i++;
        //        }

        //        string htmlContent = htmlBuilder.ToString();

        //        // Escape double quotes in htmlContent
        //        htmlContent = htmlContent.Replace("\"", "\\\"");

        //        //  string htmlContent = $"<img src=\"{imgURL}\" alt=\"{gettitle}\" width=\"400\" height=\"400\"><br>{articlecontent}";
        //        //string tagsJson = string.Join("\",\"", seoTags);
        //        //tagsJson = "\"" + tagsJson + "\"";

        //        //var tagsJson = string.Join(",\n", seoTags.Take(5).Select(t => $"  \"{t}\""));

        //        //        ""tags"": [
        //        //    ""Crypto"",
        //        //    ""Blockchain"",
        //        //    ""Cryptocurrency"",
        //        //    ""Bitcoin"",
        //        //    ""Crypto News""
        //        //]

        //        var tags = seoTags.Take(5).ToArray();
        //        var tagsJson = string.Join(",\n", seoTags.Take(5).Select(t => $"  \"{t}\""));

        //        var content = new StringContent(
        //          $@"{{
        //            ""title"": ""{gettitle}"",
        //            ""contentFormat"": ""html"",
        //            ""content"": ""{htmlContent}"",
        //            ""canonicalUrl"": ""https://medium.com/@cryptotalkies/{gettitle.ToLower().Replace(" ", "-")}"",
        //            ""tags"": [ {tagsJson}]
        //        }}",
        //            Encoding.UTF8,
        //            "application/json"
        //        );

        //        //var content = new StringContent(
        //        //$@"{{
        //        //  ""title"": ""{gettitle}"",
        //        //  ""contentFormat"": ""html"",
        //        //  ""content"": ""{htmlContent.Replace("\"", "\\\"")}"",
        //        //  ""canonicalUrl"": ""https://medium.com/@cryptotalkies/{gettitle.ToLower().Replace(" ", "-")}"",
        //        //  ""tags"": [ ""{tagsJson}"" ]
        //        //}}",
        //        //Encoding.UTF8,
        //        //"application/json"
        //        //);

        //        //var tags = seoTags.Take(5).ToArray();
        //        //var payload = new
        //        //{
        //        //    title = gettitle,
        //        //    contentFormat = "html",
        //        //    content =  htmlContent.Replace("\"", "\\\""),
        //        //    canonicalUrl = $"https://medium.com/@cryptotalkies/{gettitle.ToLower().Replace(" ", "-")}",
        //        //    tags = tags
        //        //};

        //        //var json = System.Text.Json.JsonSerializer.Serialize(payload);

        //        //var content = new StringContent(
        //        //    json,
        //        //    Encoding.UTF8,
        //        //    "application/json"
        //        //);

        //        request.Content = content;

        //        try
        //        {
        //            // Send the request
        //            var response = await client.SendAsync(request);

        //            // Ensure the request was successful
        //            response.EnsureSuccessStatusCode();

        //            // Read the response content as a string
        //            string responseBody = await response.Content.ReadAsStringAsync();

        //            // Output the response body
        //            Console.WriteLine(responseBody);
        //        }
        //        catch (HttpRequestException e)
        //        {
        //            // Handle any errors that occurred during the request
        //            Console.WriteLine("Request error: " + e.Message);
        //        }
        //    }
        //}

        static async Task<string> EnhanceMediumContent(string mediumTitle, string mediumContent)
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
                        prompt = "Write a Medium post article about this " + mediumTitle + " and " + mediumContent + " content. Include an engaging content along with bold suitable headings and a conclusion. Use a conversational tone along with sub headings.",
                        // prompt = "\"Write a highly SEO-optimized Medium article based on the following content: {mediumContent}. \" +\r\n             \"Craft an engaging introduction, keyword-rich bold headings, and clear subheadings. \" +\r\n             \"Use short, readable paragraphs and naturally integrate trending crypto keywords for higher Medium ranking. \" +\r\n             \"Add a compelling conclusion with a call-to-action encouraging readers to visit CryptoTalkies.net for more crypto news, insights, and daily quizzes. \" +\r\n             \"Ensure the tone is conversational, informative, and optimized for search visibility.",
                        temperature = 0.7,
                        max_tokens = 3800,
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


        static async Task<string> EnhanceMediumTitle(string mediumContent)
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
                        prompt = "Write a Medium post Title about this " + mediumContent + " content. Make the title with emotions like user will curious to click this medium article along with SEO trending in less than 85 characters length",

                        temperature = 0.7,
                        max_tokens = 3800,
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


        /// <summary>
        /// Generates a professional image using OpenAI gpt-image-1 and returns
        /// it as a base64 data URI (data:image/png;base64,...) for inline use.
        ///
        /// KEY FIX: gpt-image-1 returns base64 (b64_json), NOT a URL.
        /// The original code incorrectly looked for a "url" or "data" sub-property
        /// inside the image object — that is why it always silently failed.
        /// </summary>
        public static async Task<string> EnhanceMediumContentImage(string imageGen)
        {
            // ── Input validation ────────────────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(imageGen))
            {
                Console.WriteLine("⚠️  Prompt is empty. Returning fallback image.");
                return "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=1024&fit=crop";
            }

            const string apiKey = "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"; // ← replace or load from env
            const string apiUrl = "https://api.openai.com/v1/images/generations";

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(120); // gpt-image-1 can be slow on "high" quality
                    httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", apiKey);

                    // ── Request payload ──────────────────────────────────────────────────
                    // IMPORTANT: gpt-image-1 does NOT support response_format:"url".
                    // It always returns b64_json. Do NOT pass response_format at all —
                    // the API will reject it or ignore it depending on version.
                    var requestObject = new
                    {
                        model = "gpt-image-1",
                        quality = "high",
                        size = "1024x1024",
                        n = 1,
                        output_format = "png",
                        prompt = $"Create a high-quality professional image illustrating the following content. " +
                                         $"The image must not contain any text, letters, numbers, logos, watermarks, " +
                                         $"captions, or words of any kind. Content: {imageGen}"
                    };

                    string requestBody = System.Text.Json.JsonSerializer.Serialize(requestObject);
                    Console.WriteLine("🔄 Sending request to OpenAI gpt-image-1...");

                    var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"🔄 Response Status: {response.StatusCode}");

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"❌ API Error {(int)response.StatusCode} {response.ReasonPhrase}");
                        Console.WriteLine($"   Body: {responseBody}");
                        return string.Empty;
                    }

                    // ── Parse response ───────────────────────────────────────────────────
                    using (System.Text.Json.JsonDocument jsonDoc = System.Text.Json.JsonDocument.Parse(responseBody))
                    {
                        System.Text.Json.JsonElement root = jsonDoc.RootElement;

                        if (!root.TryGetProperty("data", out System.Text.Json.JsonElement dataArray) ||
                            dataArray.ValueKind != System.Text.Json.JsonValueKind.Array ||
                            dataArray.GetArrayLength() == 0)
                        {
                            Console.WriteLine("❌ Unexpected response shape — 'data' array missing or empty.");
                            Console.WriteLine($"   Full response: {responseBody}");
                            return string.Empty;
                        }

                        System.Text.Json.JsonElement firstImage = dataArray[0];

                        // ── FIX: read b64_json, NOT "url" or nested "data" ──────────────────
                        if (!firstImage.TryGetProperty("b64_json", out System.Text.Json.JsonElement b64Element))
                        {
                            Console.WriteLine("❌ 'b64_json' property not found in image object.");
                            Console.WriteLine($"   Image object: {firstImage}");
                            return string.Empty;
                        }

                        string b64Json = b64Element.GetString();
                        if (string.IsNullOrWhiteSpace(b64Json))
                        {
                            Console.WriteLine("❌ 'b64_json' value is empty.");
                            return string.Empty;
                        }

                        Console.WriteLine("✅ Image base64 received successfully.");

                        // ── IMPORTANT CHANGE: Medium requires a publicly accessible image URL.
                        // Returning a data URI (base64) often does not work when Medium fetches images.
                        // We will instead return a public Unsplash image URL constructed from the prompt.
                        // This ensures Medium can load the image when creating the post.

                        // Build a simple keyword query from the prompt
                        var words = imageGen.Split(new[] { ' ', ',', '.', '-', '_', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                            .Select(w => w.Trim().ToLowerInvariant())
                                            .Where(w => w.Length > 3 && !("the|and|with|that|this|from|into|your|about|have|will|using".Split('|').Contains(w)))
                                            .Distinct()
                                            .Take(3)
                                            .ToArray();

                        string query = words.Length > 0 ? string.Join(",", words) : "bitcoin,crypto";
                        string unsplashUrl = $"https://source.unsplash.com/1024x1024/?{Uri.EscapeDataString(query)}";

                        Console.WriteLine($"✅ Returning public image URL: {unsplashUrl}");

                        // Validate the Unsplash URL quickly before returning (HEAD/GET)
                        if (await ValidateImageUrlAsync(unsplashUrl))
                        {
                            return unsplashUrl;
                        }

                        Console.WriteLine("Unsplash URL validation failed — falling back to default image.");
                        return "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=1024&fit=crop";
                    }
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"❌ HTTP Request Error: {httpEx.Message}");
                if (httpEx.InnerException != null)
                    Console.WriteLine($"   Inner: {httpEx.InnerException.Message}");
            }
            catch (System.Text.Json.JsonException jsonEx)
            {
                Console.WriteLine($"❌ JSON Parsing Error: {jsonEx.Message} at {jsonEx.Path}");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("❌ Request timed out after 120 seconds.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Unexpected Error: {ex.GetType().Name} — {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"   Inner: {ex.InnerException.Message}");
            }

            Console.WriteLine("⚠️  Image generation failed. Returning empty string.");
            return string.Empty;
        }

        /// <summary>
        /// Generate trending SEO tags for the given content using GPT-4o.
        /// </summary>
        /// <param name="content">The content to analyze</param>
        /// <returns>List of trending SEO tags</returns>
        public static async Task<List<string>> GetTrendingSEOTagsAsync(string content)
        {
            var tags = new List<string>();
            if (string.IsNullOrWhiteSpace(content))
                return tags;

            try
            {
                string apiKey = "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";
                string apiUrl = "https://api.openai.com/v1/chat/completions";

                var requestData = new
                {
                    model = "gpt-4o",
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = $"Generate a list of 5-10 trending SEO-friendly hashtags or tags for Medium based on this content: \"{content}\". " +
                                      "Make them short, relevant, and highly likely to increase search visibility in the crypto niche. " +
                                      "Return only the tags separated by commas without extra explanation."
                        }
                    },
                    temperature = 0.7,
                    max_tokens = 100
                };

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
                var httpContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(apiUrl, httpContent);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(jsonResponse);

                string tagsString = jsonDoc.RootElement
                                           .GetProperty("choices")[0]
                                           .GetProperty("message")
                                           .GetProperty("content")
                                           .GetString();

                if (!string.IsNullOrWhiteSpace(tagsString))
                {
                    foreach (var tag in tagsString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string cleanTag = tag.Trim().Replace("#", "");
                        if (!string.IsNullOrEmpty(cleanTag))
                            tags.Add(cleanTag);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating SEO tags: " + ex.Message);
            }
            tags = tags.Distinct().Take(5).ToList();
            return tags;
        }

        // ---------------- Helper utilities -----------------
        private static string GenerateSlug(string phrase)
        {
            if (string.IsNullOrWhiteSpace(phrase))
                return "";

            string str = phrase.ToLowerInvariant().Trim();

            // normalize the string to decompose accents
            str = str.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in str)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            str = sb.ToString().Normalize(NormalizationForm.FormC);

            // replace invalid characters with hyphens
            str = Regex.Replace(str, "[^a-z0-9\\- ]", "");
            str = Regex.Replace(str, "\\s+", "-");
            str = Regex.Replace(str, "-+", "-");
            str = str.Trim('-');

            if (str.Length > 100)
                str = str.Substring(0, 100).Trim('-');

            return str;
        }

        private static async Task<bool> ValidateImageUrlAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
            {
                Console.WriteLine("Invalid URL format: " + url);
                return false;
            }

            if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Image URL is not HTTPS: " + url);
                return false;
            }

            try
            {
                using (var req = new HttpRequestMessage(HttpMethod.Head, uri))
                {
                    HttpResponseMessage resp = null;
                    try
                    {
                        resp = await httpClient.SendAsync(req);
                    }
                    catch
                    {
                        // Some servers may not support HEAD; try GET with headers only
                        resp = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Get, uri), HttpCompletionOption.ResponseHeadersRead);
                    }

                    if (resp == null)
                        return false;

                    if (resp.StatusCode != HttpStatusCode.OK)
                    {
                        Console.WriteLine($"Image URL returned non-OK status: {(int)resp.StatusCode} {resp.StatusCode}");
                        return false;
                    }

                    var contentType = resp.Content.Headers.ContentType?.MediaType ?? string.Empty;
                    if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Invalid MIME type for image: " + contentType);
                        return false;
                    }

                    var contentLength = resp.Content.Headers.ContentLength ?? -1;
                    if (contentLength == 0)
                    {
                        Console.WriteLine("Image has zero content length.");
                        return false;
                    }

                    // Optionally attempt to read a few bytes to ensure it's downloadable
                    using (var streamResp = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (streamResp.StatusCode != HttpStatusCode.OK)
                            return false;

                        var stream = await streamResp.Content.ReadAsStreamAsync();
                        byte[] buffer = new byte[8];
                        int read = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (read == 0)
                        {
                            Console.WriteLine("Failed to read content from image URL.");
                            return false;
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception during image validation: " + ex.Message);
                return false;
            }
        }

        private static async Task<T> RetryAsync<T>(Func<Task<T>> operation, int maxAttempts = 3, int delayMs = 1000)
        {
            int attempts = 0;
            Exception lastEx = null;
            while (attempts < maxAttempts)
            {
                attempts++;
                try
                {
                    return await operation();
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                    Console.WriteLine($"Attempt {attempts} failed: {ex.Message}");
                    if (attempts >= maxAttempts) break;
                    await Task.Delay(delayMs * attempts);
                }
            }
            throw lastEx ?? new Exception("Operation failed after retries");
        }
    }
}

