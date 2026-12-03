using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FirebaseHelper;
using Newtonsoft.Json;
using Renci.SshNet;

namespace MediumPostContentAPI
{
    internal class Program
    {
        private static readonly HttpClient redditclient = new HttpClient();
        private static readonly HttpClient httpClient = new HttpClient();
        static async Task Main(string[] args)
        {
            List<string> mediumText = await GetCoinNewsTweetfromFirebaseAsync();
            // string catcyTitle = mediumText[0];
            string catcyTitle = CleanTitle(await EnhanceMediumTitle(mediumText[0]));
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

            // ------------------ Save to Firestore (cryptotalkies.net/blog) -----------------
            string firestoreHtml = ConvertMarkdownToHtml(getText, validatedImageUrl);
            await WriteToFirestoreAsync(catcyTitle, firestoreHtml, validatedImageUrl, seoTags);

            #region Basic Info
            // Your Medium Integration Token
            // string token = "REDACTED";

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

        private static async Task<List<string>> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            //ar = (List<Article>)fh.GetAllNewsSliderAsync().Result;
            ar = await fh.GetAllNews();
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
                // Ensure image URL is not overwritten and is valid
                if (string.IsNullOrWhiteSpace(imgURL))
                {
                    Console.WriteLine("⚠️ No image provided - using Bitcoin-themed fallback");
                    imgURL = "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=800&fit=crop"; // Bitcoin image
                }

                // Convert the AI's Markdown into clean Medium HTML (no raw #, ** etc.), image in the middle
                string htmlContent = BuildMediumHtml(articlecontent, imgURL, gettitle);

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

                try
                {
                    Console.WriteLine("Posting to Medium API...");
                    Console.WriteLine($"Title: {gettitle}");
                    Console.WriteLine($"Image: {imgURL}"); // Now guaranteed to show image
                    Console.WriteLine($"Tags: [{string.Join(", ", tags)}]");

                    // Retry medium request a few times on transient failures
                    // Create a function that returns a new request each time
                    var response = await RetryAsync(async () =>
               {
                   // Create a new request for each attempt
                   var request = new HttpRequestMessage(HttpMethod.Post, "https://api.medium.com/v1/users/1cbaead31d28895e07bba0f8f9092b7f271fcf8059f19162fcd0f809617ce4682/posts");

                   // Add headers
                   request.Headers.Add("Authorization", "Bearer 2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2");
                   request.Headers.Add("Cookie", "_cfuvid=VOIZAEyDvfAliGSV06NweC6_bIKyQNVLa7ZwaEOLXtI-1730629929092-0.0.1.1-604800000; sid=1:YalPjS331ucGJfaHqVWFpynv3KhbFOi3dKk4b5qTyKLu9461ksr9tYezfQWJB7CI; uid=lo_834e76591593");

                   var payloadContent = new StringContent(json, Encoding.UTF8, "application/json");
                   request.Content = payloadContent;

                   return await client.SendAsync(request);
               }, maxAttempts: 3);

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


        static async Task<string> EnhanceMediumContent(string mediumTitle, string mediumContent)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = AppSecrets.Get("OPENAI_API_KEY_3");
                    var apiUrl = "https://api.openai.com/v1/chat/completions";

                    var requestData = new
                    {
                        model = "gpt-4o-mini",
                        messages = new[]
                        {
                            new
                            {
                                role = "user",
                                content =
                                    "You are an experienced crypto writer with a loyal Medium following. Write a Medium article titled \"" + mediumTitle + "\" based on this news:\n\n" + mediumContent + "\n\n" +
                                    "Style:\n" +
                                    "- Sound like a real person talking to a friend: warm, curious, a little excited, honest about the risks. Show emotion (surprise, suspense, optimism, caution) where it fits.\n" +
                                    "- Open with a strong hook in the first two sentences: a question, a surprising fact, or a vivid moment. Never open with clichés like \"In the ever-evolving world of\".\n" +
                                    "- Mix short punchy sentences with longer ones. Use \"you\" and \"I\" naturally. Short paragraphs (2-4 sentences).\n" +
                                    "- Avoid robotic or generic phrases (\"delve\", \"it's worth noting\", \"in conclusion\", \"buckle up\", \"game-changer\", \"landscape\").\n" +
                                    "- Do not invent quotes, names or numbers that are not in the news.\n" +
                                    "- Around 700-900 words. End with a short, memorable takeaway and one question inviting readers to comment.\n\n" +
                                    "Format:\n" +
                                    "- Do NOT repeat the title at the top.\n" +
                                    "- Use 3-5 catchy section headings, each on its own line starting with \"## \".\n" +
                                    "- Do not use any other symbols: no ###, no horizontal rules, no emojis, no hashtags. You may use **bold** sparingly for a key phrase, and simple \"- \" bullet lists only when they truly help."
                            }
                        },
                        temperature = 0.85,
                        max_tokens = 3800
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    using JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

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
                    var apiKey = AppSecrets.Get("OPENAI_API_KEY_3");
                    var apiUrl = "https://api.openai.com/v1/chat/completions";

                    var requestData = new
                    {
                        model = "gpt-4o-mini",
                        messages = new[]
                        {
                            new
                            {
                                role = "user",
                                content = "Write a Medium post Title about this " + mediumContent + " content. Make the title with emotions like user will curious to click this medium article along with SEO trending in less than 85 characters length. Do not use any emojis, hashtags or quotation marks. Return only the title text."
                            }
                        },
                        temperature = 0.7,
                        max_tokens = 150
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    using JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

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
        /// Generates a professional image using OpenAI gpt-image-2, saves it locally as a temp file,
        /// then uploads it to Medium's own image API to obtain a permanent Medium CDN URL.
        /// </summary>
        public static async Task<string> EnhanceMediumContentImage(string imageGen)
        {
            if (string.IsNullOrWhiteSpace(imageGen))
            {
                Console.WriteLine("⚠️ Prompt is empty. Returning fallback image.");
                return GetFallbackImageUrl(imageGen);
            }

            string openAiKey = AppSecrets.Get("OPENAI_API_KEY_3");
            string mediumToken = AppSecrets.Get("MEDIUM_INTEGRATION_TOKEN");
            const string imageGenUrl = "https://api.openai.com/v1/images/generations";
            const string mediumImageUrl = "https://api.medium.com/v1/images";

            string tempFile = null;
            try
            {
                // Step 1: Generate image with gpt-image-2
                byte[] imageBytes;
                using (var genClient = new HttpClient())
                {
                    genClient.Timeout = TimeSpan.FromSeconds(120);
                    genClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", openAiKey);

                    var requestObject = new
                    {
                        model = "gpt-image-2",
                        size = "1024x1024",
                        quality = "medium",
                        n = 1,
                        prompt = $"Create a high-quality professional image related to cryptocurrency and finance for the following topic. " +
                                 $"The image should be clean, modern, and suitable for a Medium article. No text or watermarks. Topic: {imageGen}"
                    };

                    Console.WriteLine("🔄 Sending request to OpenAI gpt-image-2...");
                    var genContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(requestObject), Encoding.UTF8, "application/json");
                    HttpResponseMessage genResponse = await genClient.PostAsync(imageGenUrl, genContent);
                    string genBody = await genResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"🔄 OpenAI Response: {genResponse.StatusCode}");

                    if (!genResponse.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"❌ OpenAI Error: {genBody}");
                        return GetFallbackImageUrl(imageGen);
                    }

                    using (var jsonDoc = System.Text.Json.JsonDocument.Parse(genBody))
                    {
                        var root = jsonDoc.RootElement;
                        if (!root.TryGetProperty("data", out var dataArray) ||
                            dataArray.ValueKind != System.Text.Json.JsonValueKind.Array ||
                            dataArray.GetArrayLength() == 0 ||
                            !dataArray[0].TryGetProperty("b64_json", out var b64El))
                        {
                            Console.WriteLine("❌ Unexpected OpenAI response format");
                            return GetFallbackImageUrl(imageGen);
                        }

                        string b64 = b64El.GetString();
                        if (string.IsNullOrWhiteSpace(b64))
                        {
                            Console.WriteLine("❌ b64_json was empty");
                            return GetFallbackImageUrl(imageGen);
                        }

                        imageBytes = Convert.FromBase64String(b64);
                    }
                }

                Console.WriteLine($"✅ Image generated ({imageBytes.Length / 1024} KB). Saving locally...");

                // Step 2: Save to local temp file
                tempFile = Path.Combine(Path.GetTempPath(), $"medium_img_{Guid.NewGuid():N}.png");
                File.WriteAllBytes(tempFile, imageBytes);
                Console.WriteLine($"✅ Saved to: {tempFile}");

                // Step 3: Upload to Medium image API to get a permanent Medium CDN URL
                Console.WriteLine("🔄 Uploading to Medium image API...");
                using (var uploadClient = new HttpClient())
                {
                    uploadClient.Timeout = TimeSpan.FromSeconds(60);

                    // Manually build the exact multipart bytes to avoid .NET adding quoted boundary
                    // (Medium's parser does not handle quoted boundaries correctly)
                    string boundary = $"FormBoundary{Guid.NewGuid():N}";
                    byte[] CRLF = Encoding.ASCII.GetBytes("\r\n");
                    byte[] header = Encoding.UTF8.GetBytes(
                        $"--{boundary}\r\n" +
                        $"Content-Disposition: form-data; name=\"image\"; filename=\"article_image.png\"\r\n" +
                        $"Content-Type: image/png\r\n" +
                        $"\r\n");
                    byte[] footer = Encoding.ASCII.GetBytes($"\r\n--{boundary}--\r\n");

                    using (var ms = new MemoryStream(header.Length + imageBytes.Length + footer.Length))
                    {
                        ms.Write(header, 0, header.Length);
                        ms.Write(imageBytes, 0, imageBytes.Length);
                        ms.Write(footer, 0, footer.Length);
                        byte[] body = ms.ToArray();

                        var uploadRequest = new HttpRequestMessage(HttpMethod.Post, mediumImageUrl);
                        uploadRequest.Headers.Add("Authorization", $"Bearer {mediumToken}");
                        uploadRequest.Headers.Add("Accept", "application/json");
                        uploadRequest.Content = new ByteArrayContent(body);
                        uploadRequest.Content.Headers.TryAddWithoutValidation("Content-Type", $"multipart/form-data; boundary={boundary}");

                        HttpResponseMessage uploadResponse = await uploadClient.SendAsync(uploadRequest);
                        string uploadBody = await uploadResponse.Content.ReadAsStringAsync();
                        Console.WriteLine($"🔄 Medium Image Upload: {uploadResponse.StatusCode} -> {uploadBody}");

                        if (uploadResponse.IsSuccessStatusCode)
                        {
                            using (var upDoc = System.Text.Json.JsonDocument.Parse(uploadBody))
                            {
                                if (upDoc.RootElement.TryGetProperty("data", out var data) &&
                                    data.TryGetProperty("url", out var urlEl))
                                {
                                    string mediumCdnUrl = urlEl.GetString();
                                    if (!string.IsNullOrWhiteSpace(mediumCdnUrl))
                                    {
                                        Console.WriteLine($"✅ Medium CDN image URL: {mediumCdnUrl}");
                                        return mediumCdnUrl;
                                    }
                                }
                            }
                        }

                        Console.WriteLine("❌ Medium image upload failed. Using fallback.");
                    } // end using MemoryStream
                } // end using uploadClient
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("❌ Request timed out.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.GetType().Name} — {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"   Inner: {ex.InnerException.Message}");
            }
            finally
            {
                // Clean up temp file
                if (tempFile != null && File.Exists(tempFile))
                {
                    try { File.Delete(tempFile); } catch { }
                }
            }

            return GetFallbackImageUrl(imageGen);
        }

        /// <summary>
        /// Get a fallback image URL based on content keywords
        /// </summary>
        private static string GetFallbackImageUrl(string content)
        {
            // Extract meaningful keywords for better image selection
            var cryptoKeywords = new[] { "bitcoin", "crypto", "blockchain", "ethereum", "defi", "nft", "trading", "finance", "investment", "market" };

            var words = content.ToLowerInvariant().Split(new[] { ' ', ',', '.', '-', '_', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 3)
                     .Distinct()
             .ToArray();

            // Find crypto-related keywords first
            var relevantWords = words.Where(w => cryptoKeywords.Any(k => w.Contains(k))).Take(2).ToList();

            // If no crypto keywords, use general words
            if (!relevantWords.Any())
            {
                relevantWords = words.Where(w => !("the|and|with|that|this|from|into|your|about|have|will|using".Split('|').Contains(w)))
           .Take(2).ToList();
            }

            // Default to bitcoin if no relevant words found
            if (!relevantWords.Any())
            {
                relevantWords.Add("bitcoin");
            }

            string query = string.Join(",", relevantWords);

            // Use more reliable Unsplash image URLs
            var fallbackUrls = new[]
             {
                $"https://images.unsplash.com/photo-{GetImageIdForQuery(query)}?w=1024&h=1024&fit=crop&q=80",
       "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=1024&h=1024&fit=crop&q=80", // Bitcoin
           "https://images.unsplash.com/photo-1639762681485-074b7f938ba0?w=1024&h=1024&fit=crop&q=80", // Crypto chart
             "https://images.unsplash.com/photo-1620321023374-d1a68fbc720d?w=1024&h=1024&fit=crop&q=80"  // Finance
      };

            return fallbackUrls[0];
        }

        /// <summary>
        /// Get appropriate Unsplash image ID based on query
        /// </summary>
        private static string GetImageIdForQuery(string query)
        {
            // Map common crypto terms to specific high-quality image IDs
            var imageMap = new Dictionary<string, string>
   {
      { "bitcoin", "1611974789855-9c2a0a7236a3" },
 { "ethereum", "1640340434855-6084b1f4901c" },
    { "crypto", "1639762681485-074b7f938ba0" },
         { "blockchain", "1620321023374-d1a68fbc720d" },
  { "trading", "1642790106117-e0edadf5e8f3" },
        { "finance", "1579621970563-6a1a8dcc1b41" },
                { "investment", "1611974720444-7efb8b0c4d03" },
     { "market", "1590283603385-fbd79ecaaaa7" }
            };

            foreach (var term in imageMap.Keys)
            {
                if (query.Contains(term))
                {
                    return imageMap[term];
                }
            }

            return "1611974789855-9c2a0a7236a3"; // Default bitcoin image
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
                string apiKey = AppSecrets.Get("OPENAI_API_KEY_3");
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
                using var jsonDoc = JsonDocument.Parse(jsonResponse);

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

        // ---------------- Markdown → HTML converter for Firestore storage ----------------
        private static string ConvertMarkdownToHtml(string markdown, string imageUrl)
        {
            var html = new StringBuilder();

            // Hero image at the top
            html.Append($"<img src=\"{WebUtility.HtmlEncode(imageUrl)}\" style=\"width:100%;border-radius:12px;margin-bottom:24px;\" />");

            if (string.IsNullOrWhiteSpace(markdown))
                return html.ToString();

            var lines = markdown.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            bool inList = false;

            foreach (var line in lines)
            {
                string l = line.TrimEnd();

                // Close open list when non-list line encountered
                if (inList && !l.StartsWith("- ") && !l.StartsWith("* "))
                {
                    html.Append("</ul>");
                    inList = false;
                }

                if (string.IsNullOrWhiteSpace(l))
                    continue;

                if (l.StartsWith("### "))
                    html.Append($"<h3 style=\"font-size:18px;font-weight:600;margin-top:20px;margin-bottom:8px;\">{InlineMarkdown(l.Substring(4))}</h3>");
                else if (l.StartsWith("## "))
                    html.Append($"<h2 style=\"font-size:22px;font-weight:700;margin-top:28px;margin-bottom:10px;\">{InlineMarkdown(l.Substring(3))}</h2>");
                else if (l.StartsWith("# "))
                    html.Append($"<h2 style=\"font-size:22px;font-weight:700;margin-top:28px;margin-bottom:10px;\">{InlineMarkdown(l.Substring(2))}</h2>");
                else if (l.StartsWith("- ") || l.StartsWith("* "))
                {
                    if (!inList) { html.Append("<ul style=\"padding-left:24px;margin:12px 0;\">"); inList = true; }
                    html.Append($"<li style=\"margin-bottom:6px;\">{InlineMarkdown(l.Substring(2))}</li>");
                }
                else if (l.StartsWith("---") || l.StartsWith("==="))
                    html.Append("<hr style=\"margin:24px 0;border-color:#e5e7eb;\" />");
                else
                    html.Append($"<p style=\"font-size:17px;line-height:1.8;margin-bottom:12px;\">{InlineMarkdown(l)}</p>");
            }

            if (inList) html.Append("</ul>");

            return html.ToString();
        }

        // ---------------- Medium formatting helpers ----------------

        /// <summary>Removes quotes, markdown symbols and "Title:" prefixes the AI sometimes adds around the title.</summary>
        private static string CleanTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return title;
            string t = title.Trim();
            t = Regex.Replace(t, @"^(title\s*:\s*)", "", RegexOptions.IgnoreCase);
            t = t.Replace("**", "").Replace("#", "").Trim();
            // Remove emojis and pictographic symbols (surrogate pairs, symbol chars, variation selectors, joiners)
            t = Regex.Replace(t, "\\p{Cs}|\\p{So}|[\\uFE0E\\uFE0F\\u200D\\u20E3]", "");
            t = Regex.Replace(t, @"\s{2,}", " ").Trim();
            t = t.Trim('"', '\'', '“', '”', '‘', '’', '*', ' ');
            return t;
        }

        /// <summary>
        /// Converts the AI's Markdown article into clean HTML that Medium renders as real headings,
        /// bold text and lists, so no raw #, ** or similar symbols appear in the post.
        /// The image is inserted roughly in the middle, between sections.
        /// </summary>
        private static string BuildMediumHtml(string markdown, string imageUrl, string title)
        {
            var blocks = new List<string>();
            var lines = (markdown ?? "").Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            string normalizedTitle = Regex.Replace(CleanTitle(title ?? "").ToLowerInvariant(), @"[^a-z0-9]", "");
            string listType = null; // "ul" or "ol"
            var listItems = new List<string>();

            void FlushList()
            {
                if (listType == null) return;
                blocks.Add($"<{listType}>" + string.Concat(listItems.Select(i => $"<li>{i}</li>")) + $"</{listType}>");
                listItems.Clear();
                listType = null;
            }

            foreach (var raw in lines)
            {
                string l = raw.Trim();
                if (l.Length == 0) continue; // blank lines between list items keep the list together

                // Drop horizontal rules
                if (Regex.IsMatch(l, @"^([-*_=]\s*){3,}$")) { FlushList(); continue; }

                // Headings (#, ##, ### ...) or a line that is entirely bold -> heading
                var heading = Regex.Match(l, @"^(#{1,6})\s*(.+)$");
                var boldLine = Regex.Match(l, @"^\*\*(.+?)\*\*:?$");
                if (heading.Success || boldLine.Success)
                {
                    FlushList();
                    int level = heading.Success ? heading.Groups[1].Value.Length : 3;
                    string text = heading.Success ? heading.Groups[2].Value : boldLine.Groups[1].Value;
                    string cleanText = CleanTitle(text);

                    // Skip a heading that just repeats the post title (Medium already shows it)
                    if (Regex.Replace(cleanText.ToLowerInvariant(), @"[^a-z0-9]", "") == normalizedTitle)
                        continue;

                    string tag = level <= 2 ? "h3" : "h4";
                    blocks.Add($"<{tag}>{InlineToHtml(cleanText)}</{tag}>");
                    continue;
                }

                // Bullet list
                var bullet = Regex.Match(l, @"^[-*•]\s+(.+)$");
                if (bullet.Success)
                {
                    if (listType != "ul") { FlushList(); listType = "ul"; }
                    listItems.Add(InlineToHtml(bullet.Groups[1].Value));
                    continue;
                }

                // Numbered list
                var numbered = Regex.Match(l, @"^\d+[.)]\s+(.+)$");
                if (numbered.Success)
                {
                    if (listType != "ol") { FlushList(); listType = "ol"; }
                    listItems.Add(InlineToHtml(numbered.Groups[1].Value));
                    continue;
                }

                // Quote
                if (l.StartsWith(">"))
                {
                    FlushList();
                    blocks.Add($"<blockquote>{InlineToHtml(l.TrimStart('>', ' '))}</blockquote>");
                    continue;
                }

                // Skip a paragraph that just repeats the title
                if (Regex.Replace(CleanTitle(l).ToLowerInvariant(), @"[^a-z0-9]", "") == normalizedTitle)
                    continue;

                FlushList();
                blocks.Add($"<p>{InlineToHtml(l)}</p>");
            }
            FlushList();

            // Insert the image just before the heading closest to the middle (falls back to the middle block)
            if (!string.IsNullOrWhiteSpace(imageUrl) && blocks.Count > 0)
            {
                int middle = blocks.Count / 2;
                int insertAt = Enumerable.Range(1, blocks.Count - 1)
                    .Where(i => blocks[i].StartsWith("<h3") || blocks[i].StartsWith("<h4"))
                    .OrderBy(i => Math.Abs(i - middle))
                    .DefaultIfEmpty(Math.Max(1, middle))
                    .First();
                string safeUrl = WebUtility.HtmlEncode(imageUrl);
                string safeAlt = WebUtility.HtmlEncode(CleanTitle(title ?? ""));
                blocks.Insert(insertAt, $"<figure><img src=\"{safeUrl}\" alt=\"{safeAlt}\"></figure>");
            }

            return string.Concat(blocks);
        }

        /// <summary>Encodes text for HTML, turns **bold** / *italic* into tags and strips any leftover markdown symbols.</summary>
        private static string InlineToHtml(string text)
        {
            // Strip markdown heading marks / hashtags before encoding (encoded entities like &#39; contain '#')
            text = Regex.Replace(text, @"(^|\s)#+(?=\s|$)", "$1");
            text = Regex.Replace(text, @"(^|\s)#(?=[A-Za-z])", "$1");
            text = WebUtility.HtmlEncode(text);
            text = Regex.Replace(text, @"\*\*(.+?)\*\*", "<strong>$1</strong>");
            text = Regex.Replace(text, @"__(.+?)__", "<strong>$1</strong>");
            text = Regex.Replace(text, @"(?<![\w*])\*(?!\s)([^*\n]+?)(?<!\s)\*(?![\w*])", "<em>$1</em>");
            text = Regex.Replace(text, @"`([^`]+)`", "$1");
            text = Regex.Replace(text, @"\[([^\]]+)\]\((https?://[^)]+)\)", "<a href=\"$2\">$1</a>");
            // Remove stray markdown characters that were not part of a pair
            text = text.Replace("**", "");
            text = Regex.Replace(text, @"(?<=\s|^)\*(?=\s|$)", "");
            return text.Trim();
        }

        private static string InlineMarkdown(string text)
        {
            // HTML-encode special chars first so raw text is safe
            text = WebUtility.HtmlEncode(text);
            // Bold: **text**
            text = Regex.Replace(text, @"\*\*(.*?)\*\*", "<strong>$1</strong>");
            // Italic: *text* (single asterisk, not preceded/followed by another)
            text = Regex.Replace(text, @"\*([^*\n]+?)\*", "<em>$1</em>");
            return text;
        }

        // ---------------- Firestore Write (cryptotalkies-b49a9 / BlogPosts) ----------------
        private static async Task WriteToFirestoreAsync(string title, string content, string imageUrl, List<string> tags)
        {
            const string projectId = "cryptotalkies-b49a9";
            string apiKey = AppSecrets.Get("GOOGLE_API_KEY");

            try
            {
                // URL-safe slug from title
                string slug = Regex.Replace(title.ToLower(), @"[^a-z0-9\s]", "").Trim();
                slug = Regex.Replace(slug, @"\s+", "-");
                if (slug.Length > 80) slug = slug.Substring(0, 80).TrimEnd('-');

                // Plain-text excerpt (strip HTML, first 200 chars)
                string plainText = Regex.Replace(content, "<[^>]+>", " ");
                plainText = Regex.Replace(plainText, @"\s+", " ").Trim();
                string excerpt = plainText.Length > 200 ? plainText.Substring(0, 200).TrimEnd() + "..." : plainText;

                // Build Firestore REST document — JsonSerializer handles all escaping
                string tagsJson = "[" + string.Join(",", tags.Select(t => $"{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(t)}}}")) + "]";
                string docJson = "{\"fields\":{"
                    + $"\"title\":{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(title)}}},"
                    + $"\"content\":{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(content)}}},"
                    + $"\"imageUrl\":{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(imageUrl)}}},"
                    + $"\"tags\":{{\"arrayValue\":{{\"values\":{tagsJson}}}}},"
                    + $"\"slug\":{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(slug)}}},"
                    + $"\"publishedAt\":{{\"timestampValue\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}\"}},"
                    + $"\"excerpt\":{{\"stringValue\":{System.Text.Json.JsonSerializer.Serialize(excerpt)}}}"
                    + "}}";

                string url = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents/BlogPosts?key={apiKey}";

                using (var client = new HttpClient())
                {
                    var req = new StringContent(docJson, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, req);
                    string body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                        Console.WriteLine("✅ Firestore post saved. Slug: " + slug);
                    else
                        Console.WriteLine($"❌ Firestore error {(int)response.StatusCode}: " + body);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Firestore Write Error: " + ex.Message);
            }
        }
    }
}

