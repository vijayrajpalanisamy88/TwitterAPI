using Firebase.Database;
using Firebase.Database.Query;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Services;
using System;
using System.Collections.Generic;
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

            // ------------------ Dynamic Title from Description ------------------
            string description = getCryptoNews[1];
            string dynamicTitle = GenerateDynamicTitleAsync(description).Result;
            dynamicTitle = dynamicTitle.Trim('"');

            string clientId = "280293091039-opcuarjj52k9r41469bi7mcrhbtfv63f.apps.googleusercontent.com";
            string clientSecret = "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";
            string blogId = "7333101496954814462";

            // --------------- Generate Image & SEO Tags dynamically ----------------
            string imageUrl = EnhanceMediumContentImage(dynamicTitle).Result;
            List<string> seoTags = GetTrendingSEOTagsAsync(getCryptoNews[0] + " " + getCryptoNews[1]).Result;

            // ------------------ Blogger Authentication -----------------
            UserCredential credential = GetCredential(clientId, clientSecret);
            BloggerService service = new BloggerService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "CryptoTalkies"
            });

            // ------------------ Build HTML Content -----------------
            string html = string.Format(@"
<img src=""{0}"" style=""width:100%;border-radius:12px;"" />
<br/><br/>
<p>{1}</p>", imageUrl, getCryptoNews[1]);

            Post post = new Post
            {
                Title = dynamicTitle,
                Content = html,
                Labels = seoTags.ToArray()
            };

            // ------------------ Insert Post (SYNC) -----------------
            try
            {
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
            string title = description; // fallback

            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);


                var prompt = $@"
Write a detailed, informative, and engaging blog article for the website CryptoTalkies.net about the topic: ""{description}"".

Requirements:
1. Audience: Crypto enthusiasts, investors, and beginners looking for insights.
2. Tone: Professional yet approachable, clear, and engaging.
3. Structure:
   - Catchy title (SEO-friendly)
   - Introduction (hook + overview)
   - Subheadings (H2/H3) to break content into sections
   - Key points, explanations, and examples
   - Latest statistics, trends, or news (if relevant)
   - Actionable insights for readers
   - Conclusion summarizing key takeaways
4. Word count: 800–1200 words.
5. Include a short meta description (150–160 characters) for SEO.
6. Add 3–5 relevant keywords naturally in the content.
7. Use bullet points or numbered lists where appropriate for readability.

Example:
Title: ""Top 5 Altcoins to Watch in 2026: Insights for Smart Crypto Investors""

Then provide:
- A well-written article with headings, subheadings, and paragraphs.
- A meta description.
- Suggested tags for the post.
";

                var payload = new
                {
                    model = "gpt-4o",
                    messages = new[]
                    {
        new
        {
            role = "user",
            content = prompt
        }
    },
                    temperature = 0.7,
                    max_tokens = 3500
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
                Console.WriteLine("Dynamic Description Generation Error: " + ex.Message);
            }

            return title;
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
            string imageUrl = string.Empty;
            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", OPENAI_API_KEY);

                var payload = new
                {
                    model = "dall-e-3",
                    prompt = "Generate a professional crypto blog image without text. Topic: " + prompt,
                    size = "1024x1024",
                    n = 1
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("https://api.openai.com/v1/images/generations", content);
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(responseBody))
                {
                    imageUrl = doc.RootElement.GetProperty("data")[0].GetProperty("url").GetString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Image Generation Error: " + ex.Message);
            }

            return imageUrl;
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
                            content = "Generate 5-10 short trending SEO-friendly tags for a crypto blog. Return only comma-separated tags. Content: " + content
                        }
                    },
                    temperature = 0.7,
                    max_tokens = 100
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
                        string clean = tag.Trim().Replace("#", "");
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
