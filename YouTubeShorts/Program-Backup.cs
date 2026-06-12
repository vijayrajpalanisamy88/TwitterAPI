using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.Runtime;
using Firebase.Database;
using Firebase.Database.Query;
using SkiaSharp;

public class CoinNewsData
{
    public string date { get; set; }
    public string image_url { get; set; }
    public string news_url { get; set; }
    public string sentiment { get; set; }
    public string source_name { get; set; }
    public string text { get; set; }
    public List<string> tickers { get; set; }
    public string title { get; set; }

    public string rank_score { get; set; }
}

public class Article
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string UrlToImage { get; set; }
}

public class ImageDownloader
{
    private static readonly HttpClient httpClient = new HttpClient();

    public void DownloadImages(List<CoinNewsData> articles, string downloadPath)
    {
        if (!Directory.Exists(downloadPath))
        {
            Directory.CreateDirectory(downloadPath);
        }

        foreach (var article in articles)
        {
            try
            {
                string imageUrl = article.image_url;
                if (Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute))
                {
                    var fileName = Path.GetFileName(new Uri(imageUrl).LocalPath);
                    var localPath = Path.Combine(downloadPath, fileName);

                    // Download the image
                    using (var client = new WebClient())
                    {
                        client.DownloadFile(imageUrl, localPath);
                    }

                    // Convert .webp to .jpg if needed
                    if (Path.GetExtension(localPath).Equals(".webp", StringComparison.OrdinalIgnoreCase))
                    {
                        string convertedPath = ConvertWebpToJpg(localPath, downloadPath);
                        File.Delete(localPath); // Remove the original .webp file
                        localPath = convertedPath;
                    }

                    Console.WriteLine($"Downloaded: {localPath}");
                }
                else
                {
                    Console.WriteLine($"Invalid URL: {imageUrl}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading image for {article.title}: {ex.Message}");
            }
        }
    }

    private async Task DownloadImageAsync(string imageUrl, string localPath)
    {
        try
        {
            var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
            File.WriteAllBytes(localPath, imageBytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to download image {imageUrl}: {ex.Message}");
        }
    }

    public static string ConvertWebpToJpg(string webpFilePath, string outputDirectory)
    {
        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        string outputFilePath = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(webpFilePath) + ".jpg");

        try
        {
            // Load the WebP image
            using (var input = File.OpenRead(webpFilePath))
            using (var codec = SKCodec.Create(input)) // Open the image as a codec
            {
                // Decode the image to a bitmap
                var info = codec.Info;
                using (var bitmap = new SKBitmap(info.Width, info.Height))
                {
                    codec.GetPixels(bitmap.Info, bitmap.GetPixels());

                    // Encode the bitmap as JPEG
                    using (var image = SKImage.FromBitmap(bitmap))
                    using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 90))
                    using (var output = File.OpenWrite(outputFilePath))
                    {
                        data.SaveTo(output);
                    }
                }
            }

            Console.WriteLine($"Converted {webpFilePath} to {outputFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to convert {webpFilePath}: {ex.Message}");
        }

        return outputFilePath;
    }
}

public class Program
{
    private static readonly string ffmpegPath = "C:\\Users\\HIIII\\OneDrive\\Documents\\ffmpeg-2024-11-11-git-96d45c3b21-full_build\\bin\\ffmpeg.exe";
    private static readonly string outputDirectory = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo";
    //private static readonly string firebaseUrl = "https://icecnewshead-default-rtdb.firebaseio.com/";

    private static readonly string firebaseUrl = "https://ccsdailycoinscore-default-rtdb.firebaseio.com/";


    public static async Task Main(string[] args)
    {
        var articles = FetchArticlesFromFirebase();

        var CoinNewsarticles = await GetAllCoinPositiveNews();


        //string title = FetchArticlesFromFirebasecoin();
        //string youtubetitle = await EnhanceTweetContent(title);
        //string descript = await EnhanceDescriptionContent(title);
        //string imgURL = await EnhanceMediumContentImage(title);

        string downloadDirectory = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\DownloadedImages";
        ImageDownloader downloader = new ImageDownloader();
        downloader.DownloadImages(CoinNewsarticles, downloadDirectory);
        GenerateStyledSlides(CoinNewsarticles);
        GenerateCryptoNewsVideo(CoinNewsarticles);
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
                    prompt = " Please shorten this text and then I want you to create the youtube title name take top google youtube ranking keywords for crypto channel based on the given text along with top crypto keywords involved in the content with shocking emotions for quiz video and title should be within 90 characters with emojis\n  " + tweetContent,
                    temperature = 0.7,
                    max_tokens = 700,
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


    static async Task<string> EnhanceDescriptionContent(string json)
    {

        using (var httpClient = new HttpClient())
        {
            try
            {
                var apiKey = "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";
                var apiUrl = "https://api.openai.com/v1/chat/completions"; // Updated endpoint for ChatGPT

                // Define the request body for the ChatGPT API
                var requestData = new
                {
                    model = "gpt-4", // Use "gpt-3.5-turbo" or "gpt-4"
                    messages = new[]
                    {
                    new { role = "system", content = "You are an assistant skilled at creating YouTube descriptions for better YouTube SEO Ranking and top search result in youtube algorithm" },
                    new { role = "user", content = "I want you to share the format for YouTube descriptions with a small explanation for each with two top crypto trending hashtags. " + json }
                },
                    temperature = 0.7, // Adjust for creativity
                    max_tokens = 3000 // Increased limit to handle long responses
                };

                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

                var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
                var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(apiUrl, httpContent);
                response.EnsureSuccessStatusCode();

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var jsonDocument = JsonDocument.Parse(jsonResponse);
                var root = jsonDocument.RootElement;

                // Extracting the content from the ChatGPT response
                string generatedText = root
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .ToString();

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

    private static string FetchArticlesFromFirebasestring()
    {
        var firebase = new FirebaseClient(firebaseUrl);
        try
        {
            var concatenatedString = firebase
                .Child("ImageNews")
                .OnceAsync<Article>()
                .Result
                .Where(item => item.Object.Description.Length > 100
                            && item.Object.Description.Length < 500
                            && !item.Object.UrlToImage.Contains(".webp"))
                .Select(item => $"{item.Object.Title} - {item.Object.Description}")
                .Aggregate((current, next) => $"{current}\n{next}"); // Join all strings with a newline

            return concatenatedString;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return string.Empty; // Return an empty string on error
        }
    }

    private static List<Article> FetchArticlesFromFirebase()
    {
        var firebase = new FirebaseClient(firebaseUrl);
        try
        {
            var articles = firebase
                .Child("ImageNews")
                .OnceAsync<Article>()
                .Result
                .Where(item => item.Object.Description.Length > 100 && item.Object.Description.Length < 500 && !item.Object.UrlToImage.Contains(".webp"))
                .Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Description = item.Object.Description
                })
                .ToList();
            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return new List<Article>();
        }
    }

    private static string FetchArticlesFromFirebasecoin()
    {
        var firebase = new FirebaseClient(firebaseUrl);
        try
        {
            var concatenatedString = firebase
                .Child("CoinNewsAnalysis")
                .OnceAsync<CoinNewsData>()
                .Result
                .Where(item => item.Object.text.Length > 100
                            && item.Object.text.Length < 500
                            && !item.Object.image_url.Contains(".webp"))
                .OrderByDescending(item => item.Object.rank_score)
                .Select(item => $"{item.Object.title} ")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(15)
                .Aggregate((current, next) => $"{current}\n{next}"); // Join all strings with a newline

            return concatenatedString;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return string.Empty; // Return an empty string on error
        }
    }

    public static async Task<List<CoinNewsData>> GetAllCoinPositiveNews()
    {
        List<CoinNewsData> ar = new List<CoinNewsData>();
        var firebase = new FirebaseClient(firebaseUrl);
        try
        {
            var ch = (await firebase
     .Child("CoinNewsAnalysis")
     .OnceAsync<CoinNewsData>())
     .Select(item => new CoinNewsData
     {
         image_url = item.Object.image_url,
         news_url = item.Object.news_url,
         title = item.Object.title,
         sentiment = item.Object.sentiment,
         text = item.Object.text,
         tickers = item.Object.tickers,
         source_name = item.Object.source_name,
         date = item.Object.date,
         rank_score = item.Object.rank_score
     })
     .Where(n => n.sentiment == "Positive" && !n.tickers.Contains("BTC") )
     .ToList();

            // Group by ticker and select top 2 news ordered by rank_score for each ticker
            var groupedNews = ch
                .SelectMany(news => news.tickers.Select(ticker => new { Ticker = ticker, News = news }))
                .GroupBy(x => x.Ticker)
                .Select(g => g.OrderByDescending(x => x.News.rank_score)
                              .Take(1)
                              .Select(x => x.News))
                .SelectMany(x => x)
                .GroupBy(news => news.title)
                .Select(g => g.First())
                .ToList();

            return groupedNews;


        }
        catch (Exception ex)
        {
            return ar;
        }
    }


    private static List<Article> FetchCoinArticlesFromFirebase()
    {
        var firebase = new FirebaseClient(firebaseUrl);
        try
        {
            var articles = firebase
                .Child("ImageNews")
                .OnceAsync<Article>()
                .Result
                .Where(item => item.Object.Description.Length > 100 && item.Object.Description.Length < 500 && !item.Object.UrlToImage.Contains(".webp"))
                .Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Description = item.Object.Description
                })
                .ToList();
            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return new List<Article>();
        }
    }


    //private static void GenerateStyledSlides(List<Article> articles)
    //{
    //    string slideDirectory = Path.Combine(outputDirectory, "StyledSlides");
    //    Directory.CreateDirectory(slideDirectory);

    //    foreach (var article in articles)
    //    {
    //        Bitmap slide = new Bitmap(1280, 720);
    //        using (Graphics graphics = Graphics.FromImage(slide))
    //        {
    //            LinearGradientBrush brush = new LinearGradientBrush(
    //                new Rectangle(0, 0, slide.Width, slide.Height),
    //                Color.FromArgb(0, 123, 255),
    //                Color.FromArgb(10, 45, 100),
    //                90);
    //            graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);

    //            RectangleF titleRect = new RectangleF(50, 50, 1180, 150);
    //            DrawWrappedText(graphics, article.Title, new Font("Arial-Bold", 36), Brushes.White, titleRect);

    //            RectangleF descRect = new RectangleF(50, 250, 1180, 350);
    //            DrawWrappedText(graphics, article.Description, new Font("Arial", 24), Brushes.White, descRect);

    //            graphics.DrawString("Join Us, Like, Share and Subscribe!", new Font("Arial-Italic", 18), Brushes.LightGray, new PointF(50, 650));
    //        }
    //        string slidePath = Path.Combine(slideDirectory, $"{GetFirstWord(article.Title)}.png");
    //        slide.Save(slidePath);
    //    }
    //}

    //private static void DrawWrappedText(Graphics graphics, string text, Font font, Brush brush, RectangleF rect)
    //{
    //    StringFormat format = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near };
    //    graphics.DrawString(text, font, brush, rect, format);
    //}

    //public static void DrawWrappedTextTitle(Graphics graphics, string text, Font font, Brush brush, RectangleF rectangle)
    //{
    //    // Create a StringFormat to allow for word wrapping
    //    StringFormat stringFormat = new StringFormat
    //    {
    //        FormatFlags = StringFormatFlags.DirectionRightToLeft,
    //        LineAlignment = StringAlignment.Far,
    //        Alignment = StringAlignment.Near
    //    };

    //    // Draw the string inside the rectangle
    //    graphics.DrawString(text, font, brush, rectangle, stringFormat);
    //}

    private static void GenerateStyledSlides(List<CoinNewsData> articles)
    {
        string slideDirectory = Path.Combine(outputDirectory, "StyledSlides");
        string imageDownloadDirectory = Path.Combine(outputDirectory, "DownloadedImages");
        Directory.CreateDirectory(slideDirectory);
        Directory.CreateDirectory(imageDownloadDirectory);

        // Download images
        ImageDownloader imageDownloader = new ImageDownloader();
        imageDownloader.DownloadImages(articles, imageDownloadDirectory);
        string imageFileName = string.Empty;
        string imagePath = string.Empty;

        foreach (var article in articles)
        {
            Bitmap slide = new Bitmap(1280, 720);
            using (Graphics graphics = Graphics.FromImage(slide))
            {
                LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, slide.Width, slide.Height),
                    Color.FromArgb(0, 123, 255),  // Lighter Blue (news focus)
                    Color.FromArgb(10, 35, 65),   // Darker Blue (more serious tone)
                    90);
                graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);

                // Calculate 60% of the screen width for the title width
                int screenWidth = slide.Width;
                float titleWidth = screenWidth * 0.6f;

                // Define the title's rectangle position and size
                float titleHeight = GetTextHeight(graphics, article.title, new Font("Arial Rounded MT Bold", 34), titleWidth);
                RectangleF titleRect = new RectangleF(50, 50, titleWidth, titleHeight);

                // Draw wrapped title text
                DrawWrappedTextTitle(graphics, article.title, new Font("Arial Rounded MT Bold", 34), Brushes.White, titleRect);

                // Load the image
                imageFileName = Path.GetFileName(new Uri(article.image_url).LocalPath);
                imagePath = Path.Combine(imageDownloadDirectory, imageFileName);
                if (File.Exists(imagePath) && IsValidImage(imagePath))
                {
                    using (Image articleImage = ResizeAndCropToSquare(imagePath, 400))
                    {
                        float imageWidth = slide.Width * 0.2f;
                        float aspectRatio = (float)articleImage.Height / articleImage.Width;
                        float imageHeight = slide.Height * 0.2f;
                        float imageX = slide.Width * 0.1f;
                        float imageY = titleRect.Bottom + 40;

                        graphics.DrawImage(articleImage, imageX, imageY, imageWidth, imageHeight);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid or missing image: {imagePath}");
                }

                // Draw description
                RectangleF descRect = new RectangleF(50, 370, 1180, 370);
                DrawWrappedText(graphics, article.text, new Font("Arial", 24), Brushes.White, descRect);

                // Footer text
                graphics.DrawString("Join Us, Like, Share and Subscribe!", new Font("Arial-Italic", 18), Brushes.LightGray, new PointF(50, 650));
            }

            // Save the slide
            string slidePath = Path.Combine(slideDirectory, Path.GetFileNameWithoutExtension(imagePath) + ".png");
            slide.Save(slidePath);
        }
    }

    private static float GetTextHeight(Graphics graphics, string text, Font font, float maxWidth)
    {
        // Create a temporary RectangleF to calculate the text height
        SizeF textSize = graphics.MeasureString(text, font, (int)maxWidth);
        return textSize.Height;
    }

    private static void DrawWrappedTextTitle(Graphics graphics, string text, Font font, Brush brush, RectangleF rectangle)
    {
        // Create a StringFormat object to wrap the text and ensure it is aligned properly
        StringFormat stringFormat = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Alignment = StringAlignment.Near
        };

        // Draw the wrapped text inside the rectangle
        graphics.DrawString(text, font, brush, rectangle, stringFormat);
    }

    //private static void GenerateStyledSlides(List<Article> articles)
    //{
    //    string slideDirectory = Path.Combine(outputDirectory, "StyledSlides");
    //    string imageDownloadDirectory = Path.Combine(outputDirectory, "DownloadedImages");
    //    Directory.CreateDirectory(slideDirectory);
    //    Directory.CreateDirectory(imageDownloadDirectory);

    //    // Download images
    //    ImageDownloader imageDownloader = new ImageDownloader();
    //    imageDownloader.DownloadImages(articles, imageDownloadDirectory);
    //    string imageFileName = string.Empty;
    //    string imagePath = string.Empty;
    //    foreach (var article in articles)
    //    {
    //        Bitmap slide = new Bitmap(1280, 720);
    //        using (Graphics graphics = Graphics.FromImage(slide))
    //        {
    //            LinearGradientBrush brush = new LinearGradientBrush(
    // new Rectangle(0, 0, slide.Width, slide.Height),
    // Color.FromArgb(0, 123, 255),  // Lighter Blue (news focus)
    // Color.FromArgb(10, 35, 65),   // Darker Blue (more serious tone)
    // 90);
    //            graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);


    //            // Draw title
    //            //RectangleF titleRect = new RectangleF(50, 50, 1180, 100);
    //            // Get the screen width (or use the form's width)
    //            int screenWidth = Screen.PrimaryScreen.Bounds.Width;

    //            // Calculate 60% of the screen width for the title width
    //            float titleWidth = screenWidth * 0.6f;

    //            // Define the title's rectangle position and size
    //            RectangleF titleRect = new RectangleF(
    //               50,  // Center horizontally
    //                50,                             // Top position (can adjust as needed)
    //                titleWidth,                     // Title width is 60% of screen width
    //                100);                           // Title height (adjust as needed)


    //            DrawWrappedTextTitle(graphics, article.Title, new Font("Arial Rounded MT Bold", 34), Brushes.White, titleRect);

    //            // Load the image
    //            imageFileName = Path.GetFileName(new Uri(article.UrlToImage).LocalPath);
    //            imagePath = Path.Combine(imageDownloadDirectory, imageFileName);
    //            if (File.Exists(imagePath) && IsValidImage(imagePath))
    //            {
    //                using (Image articleImage = ResizeAndCropToSquare(imagePath, 400))
    //                {
    //                    float imageWidth = slide.Width * 0.3f; // Increase width to 60% of slide width
    //                    float aspectRatio = (float)articleImage.Height / articleImage.Width;
    //                    float imageHeight = slide.Height * 0.3f; // Adjust height to maintain aspect ratio
    //                    float imageX = slide.Width * 0.1f;           // Place at the left side (5% padding)
    //                    float imageY = titleRect.Bottom + 80;         // Position below the title

    //                    graphics.DrawImage(articleImage, imageX, imageY, imageWidth, imageHeight);
    //                }
    //            }
    //            else
    //            {
    //                Console.WriteLine($"Invalid or missing image: {imagePath}");
    //            }


    //            // Draw description
    //            RectangleF descRect = new RectangleF(50, 370, 1180, 370);
    //            DrawWrappedText(graphics, article.Description, new Font("Arial", 24), Brushes.White, descRect);

    //            // Footer text
    //            graphics.DrawString("Join Us, Like, Share and Subscribe!", new Font("Arial-Italic", 18), Brushes.LightGray, new PointF(50, 650));
    //        }

    //        // Save the slide
    //        string slidePath = Path.Combine(slideDirectory, Path.GetFileNameWithoutExtension(imagePath) + ".png");
    //        slide.Save(slidePath);
    //    }
    //}

    private static bool IsValidImage(string filePath)
    {
        try
        {
            using (Image img = Image.FromFile(filePath))
            {
                return true;
            }
        }
        catch
        {
            return false;
        }
    }

    private static Image ResizeAndCropToSquare(string imagePath, int squareSize)
    {
        using (Image originalImage = Image.FromFile(imagePath))
        {
            // Determine the square dimensions and crop from the left side
            int cropSize = Math.Min(originalImage.Width, originalImage.Height); // Ensure it's square
            var cropRectangle = new Rectangle(0, 0, cropSize, cropSize); // Crop from the left side

            // Create a cropped and resized image
            Bitmap croppedImage = new Bitmap(squareSize, squareSize);
            using (Graphics graphics = Graphics.FromImage(croppedImage))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(originalImage,
                                   new Rectangle(0, 0, squareSize, squareSize),
                                   cropRectangle,
                                   GraphicsUnit.Pixel);
            }

            return croppedImage;
        }
    }

    private static void DrawWrappedText(Graphics graphics, string text, Font font, Brush brush, RectangleF rect)
    {
        StringFormat format = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near };
        graphics.DrawString(text, font, brush, rect, format);
    }

    private static void GenerateCryptoNewsVideo(List<CoinNewsData> articles)
    {
        string slideDirectory = Path.Combine(outputDirectory, "StyledSlides");
        var slidePaths = Directory.GetFiles(slideDirectory, "*.png").ToList();
        string audioDirectory = Path.Combine(outputDirectory, "Audio");
        Directory.CreateDirectory(audioDirectory);

        foreach (var slidePath in slidePaths)
        {

            // Filter articles based on matching filenames in UrlToImage
            var filteredArticles = articles.Where(item =>
                Path.GetFileNameWithoutExtension(new Uri(item.image_url).LocalPath)
                .Contains(Path.GetFileNameWithoutExtension(slidePath))
            ).ToList();

            // Check if any articles were found
            if (!filteredArticles.Any()) continue;  // Skip the loop iteration if no articles matched
            foreach (var article in filteredArticles)
            {
                string audioPath = Path.Combine(audioDirectory, $"{Path.GetFileNameWithoutExtension(slidePath)}.mp3");
                GenerateVoiceOver(article.title + " " + article.text, audioPath);

                //    // Paths to input audio files
                //    string[] inputFiles = new string[]
                //    {
                //"C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\newsstart.mp3",
                // getAudio,
                //"C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\newsend.mp3"
                //    };

                //    // Re-encode all input MP3 files to ensure they have the same format
                //    for (int i = 0; i < inputFiles.Length; i++)
                //    {
                //        string reencodedFile = Path.Combine(outputDirectory, $"reencoded_{i}.mp3");
                //        ReencodeToSameFormat(inputFiles[i], reencodedFile);
                //        inputFiles[i] = reencodedFile; // Update input files to the re-encoded versions
                //    }

                //    // Merge the re-encoded audio files
                //    MergeAudioFiles(inputFiles, audioDirectory);



                string slideVideoPath = Path.Combine(outputDirectory, "Slides", $"{Path.GetFileNameWithoutExtension(slidePath)}.mp4");
                Directory.CreateDirectory(Path.GetDirectoryName(slideVideoPath));
                string slideDirectoryVideo = @"C:\Users\HIIII\Downloads\CryptoNewsdemo\reader.mp4";
                GenerateSlideVideo(slidePath, audioPath, slideVideoPath, slideDirectoryVideo);
            }
        }

        string finalVideoPath = Path.Combine(outputDirectory, "CryptoNewsToday.mp4");
        ConcatenateVideos(Directory.GetFiles(Path.Combine(outputDirectory, "Slides"), "*.mp4").ToList(), finalVideoPath);
        //string additionalVideoPath = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\BreakingNewsIntro.mp4";
        //string outputPath = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\CryptoNewsDemo.mp4";
        //string outputPathVideo = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\FinalCryptoNews.mp4";
        //ConcatenateVideos(additionalVideoPath, outputPath, outputPathVideo);

    }

    static string GenerateVoiceOver(string text, string outputFilePath)
    {
        string accessKey = "AKIATR5PCK6ICGTZ54PW";
        string secretKey = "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";
        var credentials = new BasicAWSCredentials(accessKey, secretKey);

        //        string ssmlText = $@"
        //<speak>
        //    <prosody rate='85%'>{text}</prosody>
        //</speak>";

        using (var client = new AmazonPollyClient(credentials, Amazon.RegionEndpoint.USEast1))
        {
            var request = new SynthesizeSpeechRequest
            {
                Text = text,
                OutputFormat = OutputFormat.Mp3,
                VoiceId = VoiceId.Joanna,
                Engine = Engine.Neural
            };

            using (var response = client.SynthesizeSpeechAsync(request).Result)
            using (var fileStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
            {
                response.AudioStream.CopyTo(fileStream);
            }

            // Output file path for the merged audio



            return outputFilePath;
        }
    }
    public static void ReencodeToSameFormat(string inputFilePath, string outputFilePath)
    {
        // FFmpeg command to re-encode MP3 to 44100 Hz, stereo, libmp3lame codec, 192k bitrate
        string arguments = $"-i \"{inputFilePath}\" -ar 44100 -ac 2 -c:a libmp3lame -b:a 192k \"{outputFilePath}\"";

        // Run FFmpeg to re-encode the file
        RunFFmpeg(arguments);
    }

    public static void MergeAudioFiles(string[] inputFiles, string outputFilePath)
    {
        // Path to the temporary file list
        string AudioDirectory = Path.Combine(outputDirectory, "MergeAudiotemp");
        string fileListPath = Path.Combine(AudioDirectory, "Audiofile_list.txt");

        // Write the file list to the text file
        using (StreamWriter sw = new StreamWriter(fileListPath))
        {
            foreach (var file in inputFiles)
            {
                sw.WriteLine($"file '{file}'");
            }
        }

        // FFmpeg arguments to merge the files
        string arguments = $"-f concat -safe 0 -i \"{fileListPath}\" -c:a libmp3lame -q:a 4 -y \"{outputFilePath}\"";

        // Run the FFmpeg command to merge the files
        RunFFmpeg(arguments);

        // Clean up the temporary file list
        File.Delete(fileListPath);
        DeleteAllFilesInDirectory(AudioDirectory);
    }
    public static void DeleteAllFilesInDirectory(string directoryPath)
    {
        // Check if the directory exists
        if (Directory.Exists(directoryPath))
        {
            // Get all files in the directory
            string[] files = Directory.GetFiles(directoryPath);

            // Loop through each file and delete it
            foreach (var file in files)
            {
                try
                {
                    File.Delete(file); // Delete the file
                    Console.WriteLine($"Deleted: {file}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting file {file}: {ex.Message}");
                }
            }

            Console.WriteLine("All files deleted.");
        }
        else
        {
            Console.WriteLine("Directory does not exist.");
        }
    }


    static void MergeAudioFiles(string newsfile)
    {
        // Create the file list text
        string fileListPath = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\file_list.txt";  // Path to the list of files to merge
        string[] audioFiles = new string[] { "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\newsstart.mp3", newsfile, "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\newsend.mp3" };

        // Write the file list to the text file
        using (StreamWriter sw = new StreamWriter(fileListPath))
        {
            foreach (var file in audioFiles)
            {
                sw.WriteLine($"file '{file}'");
            }
        }

        // Path to the output merged audio
        string outputPath = newsfile;

        // FFmpeg arguments for merging audio files
        string arguments = $"-f concat -safe 0 -i \"{fileListPath}\" -c:a libmp3lame -q:a 4 -y \"{outputPath}\"";

        // Run the FFmpeg command to merge the files
        RunFFmpeg(arguments);
    }
    private static void GenerateSlideVideo(string imagePath, string audioPath, string outputPath, string videoPath)
    {
        //string arguments = $"-loop 1 -i \"{imagePath}\" -i \"{audioPath}\" -c:v libx264 -tune stillimage -pix_fmt yuv420p -c:a aac -shortest -y \"{outputPath}\"";
        //RunFFmpeg(arguments);
        // Overlay logic: Resize the video and position it at the middle - right of the image
        //string filterComplex = "[1:v]scale=440:-1[resized];[0:v][resized]overlay=W-w-30:H/2-h/2-100";


        //// FFmpeg arguments
        //string arguments = $"-loop 1 -i \"{imagePath}\" -i \"{videoPath}\" -i \"{audioPath}\" " +
        //                   $"-filter_complex \"{filterComplex}\" " +
        //                   $"-c:v libx264 -tune stillimage -pix_fmt yuv420p -c:a aac -shortest -y \"{outputPath}\"";
        //RunFFmpeg(arguments);
        string filterComplex = "[1:v]scale=320:-1,fade=t=in:st=0:d=2[fadein];" +
                       "[0:v][fadein]overlay=W-w-30:H/2-h/2-200";
        // Randomly choose an animation for each call
        // string filterComplex = GenerateRandomAnimationFilter();

        string arguments = $"-loop 1 -i \"{imagePath}\" -i \"{videoPath}\" -i \"{audioPath}\" " +
                           $"-filter_complex \"{filterComplex}\" " +
                           $"-c:v libx264 -tune stillimage -pix_fmt yuv420p -c:a aac -shortest -y \"{outputPath}\"";

        RunFFmpeg(arguments);

    }

    private static string GenerateRandomAnimationFilter()
    {
        Random random = new Random();
        int animationType = random.Next(1, 7); // Random number between 1 and 6 for different animations

        switch (animationType)
        {
            case 1:
                return "[1:v]scale=440:-1,zoompan=z='min(zoom+0.0005,1.5)':s=440x-1:d=1[zoomed];" +
                       "[0:v][zoomed]overlay=W-w-30:H/2-h/2-100";
            case 2:
                return "[1:v]scale=440:-1,fade=t=in:st=0:d=2[fadein];" +
                       "[0:v][fadein]overlay=W-w-30:H/2-h/2-100";
            case 3:
                return "[1:v]scale=440:-1,zoompan=z='1':x='if(gte(t,2),x+1,n)':y=0:s=440x-1:d=1[slide];" +
                       "[0:v][slide]overlay=W-w-30:H/2-h/2-100";
            case 4:
                return "[1:v]scale=440:-1,rotate='PI*t/5':s=440x-1[rotate];" +
                       "[0:v][rotate]overlay=W-w-30:H/2-h/2-100";
            case 5:
                return "[1:v]scale=440:-1,zoompan=z='1':x='sin(PI*t/2)*50+W/2':y='cos(PI*t/2)*50+H/2':s=440x-1:d=1[bounce];" +
                       "[0:v][bounce]overlay=W-w-30:H/2-h/2-100";
            case 6:
                return "[1:v]scale=440:-1,rotate='PI*t/10':zoompan=z='min(zoom+0.0005,1.5)':s=440x-1:d=1[scaled_rotate];" +
                       "[0:v][scaled_rotate]overlay=W-w-30:H/2-h/2-100";
            default:
                return "[1:v]scale=440:-1[resized];[0:v][resized]overlay=W-w-30:H/2-h/2-100";
        }
    }

    private static void ConcatenateVideos(List<string> videoPaths, string outputPath)
    {
        string tempFile = Path.Combine(outputDirectory, "file_list.txt");
        File.WriteAllLines(tempFile, videoPaths.Select(path => $"file '{path}'"));
        string arguments = $"-f concat -safe 0 -i \"{tempFile}\" -c copy \"{outputPath}\"";
        RunFFmpeg(arguments);
        File.Delete(tempFile);
    }


    private static void ConcatenateVideos(string introVideoPath, string mainVideoPath, string outputPath)
    {
        // Create a temporary text file to list the intro and main video paths
        string tempFile = Path.Combine(outputDirectory, "file_list.txt");
        File.WriteAllLines(tempFile, new[] {
        $"file '{introVideoPath}'",  // Add intro video
        $"file '{mainVideoPath}'"    // Add main video
    });

        // FFmpeg arguments to concatenate the two videos
        // FFmpeg arguments to concatenate the two videos and ensure proper re-encoding
        string slideshowCommand = $"-f concat -safe 0 -i \"{tempFile}\"  -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputPath}\"";
        // Run FFmpeg with the arguments
        RunFFmpeg(slideshowCommand);

        // Clean up the temporary file
        File.Delete(tempFile);
    }



    private static void RunFFmpeg1(string arguments)
    {
        try
        {
            // Specify the path to your FFmpeg executable if it's not in your system PATH
            string ffmpegPath = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe"; // Ensure FFmpeg path is correct

            // Start the process with FFmpeg
            Process process = new Process();
            process.StartInfo.FileName = ffmpegPath;
            process.StartInfo.Arguments = arguments;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            // Capture and display FFmpeg output
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            Console.WriteLine("FFmpeg Output: " + output);
            Console.WriteLine("FFmpeg Error: " + error);

            process.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error running FFmpeg: {ex.Message}");
        }
    }


    private static void RunFFmpeg(string arguments)
    {
        try
        {
            Process process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe", // Ensure FFmpeg path is correct
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };

            process.OutputDataReceived += (sender, e) => Console.WriteLine(e.Data);
            process.ErrorDataReceived += (sender, e) => Console.WriteLine(e.Data);

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new Exception("FFmpeg encountered an error.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing FFmpeg: {ex.Message}");
        }
    }

    static string GetFirstWord(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty; // Return an empty string if input is null or whitespace

        text = text.Replace(':', ' ');
        string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 0 ? words[0] : string.Empty;
    }

}
