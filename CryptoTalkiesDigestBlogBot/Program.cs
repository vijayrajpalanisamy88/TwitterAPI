using Firebase.Database;
using Firebase.Database.Query;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CryptoTalkiesDigestBlogBot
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

    class Program
    {
        FirebaseClient firebaseDailyNewsEvent = new FirebaseClient("https://cryptotalkiesblog-default-rtdb.firebaseio.com/");

        static readonly HttpClient httpClient = new HttpClient();
        static readonly string OPENAI_API_KEY = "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"; // Replace with your OpenAI Key

        static void Main(string[] args)
        {
            Program prg = new Program();
            List<string> getCryptoNews = GetNewsTweetfromFirebaseAsync();

            // ------------------ Dynamic Title & Formatted Content ------------------
            string rawDescription = getCryptoNews[1];
            string dynamicTitle = GenerateDynamicTitleAsync(rawDescription).Result;
            dynamicTitle = dynamicTitle.Trim('"');

            string formattedContent = GenerateDynamicDescriptionAsync(rawDescription).Result;

            string clientId = "280293091039-opcuarjj52k9r41469bi7mcrhbtfv63f.apps.googleusercontent.com";
            string clientSecret = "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";
            string blogId = "7333101496954814462";

            // --------------- Generate Image & SEO Tags dynamically ----------------
            string imageUrl = EnhanceMediumContentImage(dynamicTitle).Result;
            List<string> seoTags = GetTrendingSEOTagsAsync(getCryptoNews[0] + " " + rawDescription).Result;

            // ------------------ Blogger Authentication -----------------
            UserCredential credential = GetCredential(clientId, clientSecret);
            BloggerService service = new BloggerService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "CryptoTalkies"
            });

            // ------------------ Build HTML Content -----------------
            string html = "<img src=\"" + imageUrl + "\" style=\"width:100%;border-radius:12px;margin-bottom:24px;\" />" + formattedContent;

            Console.WriteLine("Title: " + dynamicTitle);
            Console.WriteLine("Image URL: " + imageUrl);
            Console.WriteLine("Tags: " + string.Join(", ", seoTags));

            Post post = new Post
            {
                Title = dynamicTitle,
                Content = html,
                Labels = seoTags.Count > 0 ? seoTags : null
            };

            // ------------------ Insert Post to Blogger (SYNC) -----------------
            try
            {
                Post insertedPost = service.Posts.Insert(post, blogId).Execute();
                Console.WriteLine("Blogger post created: " + insertedPost.Url);
            }
            catch (Google.GoogleApiException gex)
            {
                Console.WriteLine("Blogger API Error: " + gex.Message);
                if (gex.Error != null)
                    Console.WriteLine("Error details: " + JsonSerializer.Serialize(gex.Error));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Blogger error: " + ex.Message);
            }

            // ------------------ Save to Firestore (cryptotalkies.net) -----------------
            WriteToFirestoreAsync(dynamicTitle, formattedContent, imageUrl, seoTags).Wait();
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


        // ---------------- OpenAI Dynamic Title ----------------
        static async Task<string> GenerateDynamicTitleAsync(string description)
        {
            string title = description; // fallback

            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);

                var payload = new
                {
                    model = "gpt-4o",
                    messages = new[]
                    {
                   new
                   {
                       role = "user",
                       content = "Generate a short, catchy, SEO-friendly blog title based on this content: " + description + ". Keep it under 12 words."
                   }
               },
                    temperature = 0.7,
                    max_tokens = 20
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    string result = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    if (!string.IsNullOrWhiteSpace(result))
                        title = result.Trim().Replace("\n", "");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dynamic Title Generation Error: " + ex.Message);
            }

            return title;
        }


        // ---------------- OpenAI Dynamic Description ----------------
        static async Task<string> GenerateDynamicDescriptionAsync(string description)
        {
            // Fallback: wrap raw text in a readable paragraph
            string fallback = "<p style=\"font-size:17px;line-height:1.8;color:#333;\">" + description + "</p>";

            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);

                var prompt = "Write an engaging HTML blog article for CryptoTalkies.net based on this news: \"" + description + "\". " +
                    "Requirements: " +
                    "Return ONLY valid HTML — no markdown, no code fences, no extra commentary. " +
                    "Structure: one <h2> introduction heading, 2-3 <h3> section headings, <p> paragraphs with font-size:17px and line-height:1.8, " +
                    "<ul>/<li> bullet lists where appropriate, and a <p><strong>Key Takeaway:</strong> ...</p> closing paragraph. " +
                    "Tone: professional yet approachable. Audience: crypto enthusiasts and investors. Length: 400-600 words.";

                var payload = new
                {
                    model = "gpt-4o",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.7,
                    max_tokens = 2000
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    string result = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    if (!string.IsNullOrWhiteSpace(result))
                        return result.Trim();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dynamic Description Generation Error: " + ex.Message);
            }

            return fallback;
        }


        private static List<string> GetNewsTweetfromFirebaseAsync()
        {
            Program prg = new Program();
            List<Datum> ar = prg.GetTodayNewsAnalysis().Result;

            string title = ar[0].headline;
            string description = ar[0].text;

            return new List<string> { title, description };
        }

        public async Task<List<Datum>> GetTodayNewsAnalysis()
        {
            try
            {
                var ch = (await firebaseDailyNewsEvent
                    .Child("Events")
                    .OnceAsync<Datum>())
                    .Select(item => new Datum
                    {
                        headline = item.Object.headline,
                        text = item.Object.text,
                        date = item.Object.date
                    }).Reverse().Take(1).ToList();

                return ch;
            }
            catch
            {
                return new List<Datum>();
            }
        }

        // ---------------- OpenAI Image Generation ----------------
        static async Task<string> EnhanceMediumContentImage(string prompt)
        {
            const string fallbackUrl = "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=1024&h=1024&fit=crop&q=80";
            const string mediumToken = "2579ffb241a6a3cb058aa403bfe77f9fc0c1287232f0a312ef13e95411022afb2";
            string tempFile = Path.Combine(Path.GetTempPath(), $"digest_img_{Guid.NewGuid():N}.png");

            try
            {
                // Step 1: Generate image with gpt-image-1
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);

                var payload = new
                {
                    model = "gpt-image-1",
                    prompt = "Generate a professional crypto blog image without text. Topic: " + prompt,
                    size = "1024x1024",
                    quality = "medium",
                    n = 1
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("https://api.openai.com/v1/images/generations", content);
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
                byte[] imageBytes;
                using (JsonDocument doc = JsonDocument.Parse(responseBody))
                {
                    string b64 = doc.RootElement.GetProperty("data")[0].GetProperty("b64_json").GetString();
                    imageBytes = Convert.FromBase64String(b64);
                }

                // Step 2: Save to temp file
                File.WriteAllBytes(tempFile, imageBytes);
                Console.WriteLine("Image saved to temp: " + tempFile);

                // Step 3: Upload to Medium CDN using manually constructed multipart (unquoted boundary)
                string boundary = $"FormBoundary{Guid.NewGuid():N}";
                byte[] header = Encoding.UTF8.GetBytes(
                    $"--{boundary}\r\n" +
                    "Content-Disposition: form-data; name=\"image\"; filename=\"digest_image.png\"\r\n" +
                    "Content-Type: image/png\r\n\r\n");
                byte[] footer = Encoding.ASCII.GetBytes($"\r\n--{boundary}--\r\n");

                byte[] body;
                using (var ms = new MemoryStream(header.Length + imageBytes.Length + footer.Length))
                {
                    ms.Write(header, 0, header.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);
                    ms.Write(footer, 0, footer.Length);
                    body = ms.ToArray();
                }

                using (var uploadClient = new HttpClient())
                {
                    var uploadRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.medium.com/v1/images");
                    uploadRequest.Headers.Add("Authorization", $"Bearer {mediumToken}");
                    uploadRequest.Headers.Add("Accept", "application/json");
                    uploadRequest.Content = new ByteArrayContent(body);
                    uploadRequest.Content.Headers.TryAddWithoutValidation("Content-Type", $"multipart/form-data; boundary={boundary}");

                    var uploadResponse = await uploadClient.SendAsync(uploadRequest);
                    string uploadBody = await uploadResponse.Content.ReadAsStringAsync();
                    Console.WriteLine("Medium upload response: " + uploadBody);
                    uploadResponse.EnsureSuccessStatusCode();

                    using (JsonDocument doc = JsonDocument.Parse(uploadBody))
                    {
                        string cdnUrl = doc.RootElement.GetProperty("data").GetProperty("url").GetString();
                        Console.WriteLine("Image uploaded to Medium CDN: " + cdnUrl);
                        return cdnUrl;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Image Generation/Upload Error: " + ex.Message);
                return fallbackUrl;
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        // ---------------- Firestore Write ----------------
        static async Task WriteToFirestoreAsync(string title, string content, string imageUrl, List<string> tags)
        {
            const string projectId = "cryptotalkies-b49a9";
            const string apiKey = "AIzaSyA8xmCExGKaPACkJA2jUaNfvNQiZ3T1r5Q";

            try
            {
                // Generate URL slug from title
                string slug = System.Text.RegularExpressions.Regex.Replace(title.ToLower(), @"[^a-z0-9\s]", "").Trim();
                slug = System.Text.RegularExpressions.Regex.Replace(slug, @"\s+", "-");
                if (slug.Length > 80) slug = slug.Substring(0, 80).TrimEnd('-');

                // Generate plain-text excerpt (strip HTML tags, first 200 chars)
                string plainText = System.Text.RegularExpressions.Regex.Replace(content, "<[^>]+>", " ");
                plainText = System.Text.RegularExpressions.Regex.Replace(plainText, @"\s+", " ").Trim();
                string excerpt = plainText.Length > 200 ? plainText.Substring(0, 200).TrimEnd() + "..." : plainText;

                // Build Firestore REST API document (using JsonSerializer to safely escape all strings)
                string tagsJson = "[" + string.Join(",", tags.Select(t => $"{{\"stringValue\":{JsonSerializer.Serialize(t)}}}")) + "]";
                string docJson = "{\"fields\":{" +
                    $"\"title\":{{\"stringValue\":{JsonSerializer.Serialize(title)}}}," +
                    $"\"content\":{{\"stringValue\":{JsonSerializer.Serialize(content)}}}," +
                    $"\"imageUrl\":{{\"stringValue\":{JsonSerializer.Serialize(imageUrl)}}}," +
                    $"\"tags\":{{\"arrayValue\":{{\"values\":{tagsJson}}}}}," +
                    $"\"slug\":{{\"stringValue\":{JsonSerializer.Serialize(slug)}}}," +
                    $"\"publishedAt\":{{\"timestampValue\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}\"}}," +
                    $"\"excerpt\":{{\"stringValue\":{JsonSerializer.Serialize(excerpt)}}}" +
                    "}}";

                string url = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents/BlogPosts?key={apiKey}";

                using (var client = new HttpClient())
                {
                    var requestContent = new StringContent(docJson, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, requestContent);
                    string body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                        Console.WriteLine("✅ Firestore post saved. Slug: " + slug);
                    else
                        Console.WriteLine("❌ Firestore error " + (int)response.StatusCode + ": " + body);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Firestore Write Error: " + ex.Message);
            }
        }

        // ---------------- OpenAI SEO Tag Generation ----------------
        static async Task<List<string>> GetTrendingSEOTagsAsync(string content)
        {
            List<string> tags = new List<string>();
            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);

                var payload = new
                {
                    model = "gpt-4o",
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = "Generate exactly 8 SEO-friendly Blogger labels for a crypto blog post. Rules: each label must be 1-3 words, no hyphens, no apostrophes, no special characters, only letters and spaces. Return ONLY a comma-separated list, nothing else. Content: " + content
                        }
                    },
                    temperature = 0.5,
                    max_tokens = 80
                };

                var contentBody = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", contentBody);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    string result = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    foreach (var tag in result.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string clean = System.Text.RegularExpressions.Regex.Replace(tag.Trim(), @"[^a-zA-Z0-9 ]", "").Trim();
                        if (!string.IsNullOrEmpty(clean)) tags.Add(clean);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SEO Tag Generation Error: " + ex.Message);
            }

            return tags.Distinct().Take(10).ToList();
        }
    }
}
