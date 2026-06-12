using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using Firebase.Database;
using Firebase.Database.Query;
using SkiaSharp;




public class Article
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string UrlToImage { get; set; }
    public decimal rank_score { get; set; }
}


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

    public decimal rank_score { get; set; }
}


public class ImageDownloader
{
    private static readonly HttpClient httpClient = new HttpClient();

    public void DownloadImages(List<Article> articles, string downloadPath)
    {
        if (!Directory.Exists(downloadPath))
        {
            Directory.CreateDirectory(downloadPath);
        }

        foreach (var article in articles)
        {
            try
            {
                string imageUrl = article.UrlToImage;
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
                Console.WriteLine($"Error downloading image for {article.Title}: {ex.Message}");
            }
        }
    }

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
            // Create an SKCodec to decode the image
            using (var codec = SKCodec.Create(input))
            {
                if (codec == null)
                {
                    Console.WriteLine("Failed to create codec. Ensure the file is a valid WebP image.");

                }

                // Retrieve the image info
                var info = codec.Info;

                // Create a bitmap with the appropriate size
                using (var bitmap = new SKBitmap(info.Width, info.Height))
                {
                    // Decode the image into the bitmap
                    var result = codec.GetPixels(bitmap.Info, bitmap.GetPixels());
                    if (result != SKCodecResult.Success && result != SKCodecResult.IncompleteInput)
                    {
                        Console.WriteLine($"Failed to decode image: {result}");

                    }

                    // Create an SKImage from the bitmap and encode it as JPEG
                    using (var image = SKImage.FromBitmap(bitmap))
                    using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 90))
                    {
                        // Save the JPEG data to the output file
                        using (var output = File.OpenWrite(outputFilePath))
                        {
                            data.SaveTo(output);
                        }
                    }
                }
                Console.WriteLine($"Converted {webpFilePath} to {outputFilePath}");
            }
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
    private static readonly string firebaseUrl = "https://icecnewshead-default-rtdb.firebaseio.com/";

    private static readonly string firebaseUrlNews = "https://iecnews-59fbf-default-rtdb.firebaseio.com/";

    private static readonly string firebaseCoinUrl = "https://ccsdailycoinscore-default-rtdb.firebaseio.com/";



    public static async Task Main(string[] args)
    {
        var articles = FetchArticlesFromFirebase();

        var newsarticles = FetchNewsArticlesFromFirebase();

        var CoinNewsarticles = await GetAllCoinPositiveNews();


        string downloadDirectory = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\DownloadedImages";
        ImageDownloader downloader = new ImageDownloader();
        downloader.DownloadImages(articles, downloadDirectory);
        downloader.DownloadImages(CoinNewsarticles, downloadDirectory);
        downloader.DownloadImages(newsarticles, downloadDirectory);
        string background = "C:\\Users\\HIIII\\Downloads\\CryptoNewsdemo\\NewsBackground.jpg";
        GenerateStyledSlides(articles, background);
        GenerateStyledCoinSlides(CoinNewsarticles, background);
        GenerateStylednewsSlides(newsarticles, background);
        GenerateCryptoNewsVideo(articles, CoinNewsarticles, newsarticles);
        //GenerateCoinBasedCryptoNewsVideo(CoinNewsarticles);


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
                //.Where(item => item.Object.Description.Length > 70 && item.Object.Description.Length < 600 && !item.Object.UrlToImage.Contains(".webp"))
                .Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Description = item.Object.Description,
                    rank_score = Convert.ToDecimal(item.Object.rank_score)
                })
                 .OrderByDescending(a => a.rank_score).Take(15)
                .ToList();
            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return new List<Article>();
        }
    }

    private static List<Article> FetchNewsArticlesFromFirebase()
    {
        var firebase = new FirebaseClient(firebaseUrlNews);
        try
        {
            var articles = firebase
                .Child("ImageNews")
                .OnceAsync<Article>()
                .Result
                //.Where(item => item.Object.Description.Length > 70 && item.Object.Description.Length < 600 && !item.Object.UrlToImage.Contains(".webp"))
                .Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Description = item.Object.Description,
                    rank_score = Convert.ToDecimal(item.Object.rank_score)
                })
                 .OrderByDescending(a => a.rank_score).Take(15)
                .ToList();
            return articles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching articles: {ex.Message}");
            return new List<Article>();
        }
    }

    public static async Task<List<CoinNewsData>> GetAllCoinPositiveNews()
    {
        List<CoinNewsData> ar = new List<CoinNewsData>();
        var firebase = new FirebaseClient(firebaseCoinUrl);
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
     //.Where(n => n.sentiment == "Positive" && !n.tickers.Contains("BTC") && !n.tickers.Contains("ETH") && n.tickers.Count(ticker => n.tickers.Contains(ticker)) <= 1)
     .Where(n => n.tickers.Count(ticker => n.tickers.Contains(ticker)) <= 1)
     .OrderByDescending(n => n.rank_score)
     .Take(30)
     .ToList();

            // Group by ticker and select top 2 news ordered by rank_score for each ticker
            //var groupedNews = ch
            //    .SelectMany(news => news.tickers.Select(ticker => new { Ticker = ticker, News = news }))
            //    .GroupBy(x => x.Ticker)
            //    .Select(g => g.OrderByDescending(x => x.News.rank_score)
            //                  .Take(1)
            //                  .Select(x => x.News))
            //    .SelectMany(x => x)
            //    .GroupBy(news => news.title)
            //    .Select(g => g.First())
            //    .ToList();

            return ch;


        }
        catch (Exception ex)
        {
            return ar;
        }
    }

    private static void GenerateStyledCoinSlides(List<CoinNewsData> articles, string backgroundImagePath)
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
                // Set background image
                if (File.Exists(backgroundImagePath))
                {
                    using (Image bgImage = Image.FromFile(backgroundImagePath))
                    {
                        graphics.DrawImage(bgImage, 0, 0, slide.Width, slide.Height);
                    }
                }

                // Left Section: Image
                imageFileName = Path.GetFileName(new Uri(article.image_url).LocalPath);
                imagePath = Path.Combine(imageDownloadDirectory, imageFileName);

                if (File.Exists(imagePath) && IsValidImage(imagePath))
                {
                    // Left Section: Image
                    int imageX = 40, imageY = 175, imageWidth = 360, imageHeight = 360;
                    graphics.FillRectangle(Brushes.White, imageX - 5, imageY - 5, imageWidth + 10, imageHeight + 10); // Border
                    using (Image articleImage = ResizeAndCropToSquare(imagePath, 300))
                    {
                        graphics.DrawImage(articleImage, imageX, imageY, imageWidth, imageHeight);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid or missing image: {imagePath}");
                }

                // Right Section: Description
                // Right Section: Description Text
                RectangleF descriptionRect = new RectangleF(450, 120, slide.Width - 500, 550);

                StringFormat leftAlignFormat = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };

                DrawWrappedText(graphics, article.text, new Font("Arial Bold", 30), Brushes.White, descriptionRect);

                // Bottom Section: Heading

                //// Bottom Section: Headline
                //RectangleF headlineRect = new RectangleF(0, slide.Height - 100, slide.Width, 100);
                //graphics.DrawString(article.Title, new Font("Arial Bold", 28), Brushes.White, new PointF(50, 620));
                // Bottom Section: Headline
                RectangleF headlineRect = new RectangleF(270, slide.Height - 150, slide.Width - 250, 100); // Adjusted to move right and wrap text
                StringFormat headlineFormat = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    FormatFlags = StringFormatFlags.LineLimit // Ensures text wrapping
                };

                // Draw the headline
                graphics.DrawString(
                    article.title,
                    new Font("Arial Bold", 26),
                    Brushes.White,
                    headlineRect,
                    headlineFormat
                );


                // Optional Footer Text
                graphics.DrawString(
                    "Join Us, Like, Share and Subscribe!",
                    new Font("Arial-Italic", 20),
                    Brushes.DarkRed,
                    new PointF(300, 680) // Moved to the right by increasing the X coordinate
                );

            }

            // Save the slide
            string slidePath = Path.Combine(slideDirectory, Path.GetFileNameWithoutExtension(imagePath) + ".png");
            slide.Save(slidePath);
        }
    }

    private static void GenerateStylednewsSlides(List<Article> articles, string backgroundImagePath)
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
                // Set background image
                if (File.Exists(backgroundImagePath))
                {
                    using (Image bgImage = Image.FromFile(backgroundImagePath))
                    {
                        graphics.DrawImage(bgImage, 0, 0, slide.Width, slide.Height);
                    }
                }

                // Left Section: Image
                imageFileName = Path.GetFileName(new Uri(article.UrlToImage).LocalPath);
                imagePath = Path.Combine(imageDownloadDirectory, imageFileName);

                if (File.Exists(imagePath) && IsValidImage(imagePath))
                {
                    // Left Section: Image
                    int imageX = 40, imageY = 175, imageWidth = 360, imageHeight = 360;
                    graphics.FillRectangle(Brushes.White, imageX - 5, imageY - 5, imageWidth + 10, imageHeight + 10); // Border
                    using (Image articleImage = ResizeAndCropToSquare(imagePath, 300))
                    {
                        graphics.DrawImage(articleImage, imageX, imageY, imageWidth, imageHeight);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid or missing image: {imagePath}");
                }

                // Right Section: Description
                // Right Section: Description Text
                RectangleF descriptionRect = new RectangleF(450, 120, slide.Width - 500, 550);

                StringFormat leftAlignFormat = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };

                DrawWrappedText(graphics, article.Description, new Font("Arial Bold", 30), Brushes.White, descriptionRect);

                // Bottom Section: Heading

                //// Bottom Section: Headline
                //RectangleF headlineRect = new RectangleF(0, slide.Height - 100, slide.Width, 100);
                //graphics.DrawString(article.Title, new Font("Arial Bold", 28), Brushes.White, new PointF(50, 620));
                // Bottom Section: Headline
                RectangleF headlineRect = new RectangleF(270, slide.Height - 150, slide.Width - 250, 100); // Adjusted to move right and wrap text
                StringFormat headlineFormat = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    FormatFlags = StringFormatFlags.LineLimit // Ensures text wrapping
                };

                // Draw the headline
                graphics.DrawString(
                    article.Title,
                    new Font("Arial Bold", 26),
                    Brushes.White,
                    headlineRect,
                    headlineFormat
                );


                // Optional Footer Text
                graphics.DrawString(
                    "Join Us, Like, Share and Subscribe!",
                    new Font("Arial-Italic", 20),
                    Brushes.DarkRed,
                    new PointF(300, 680) // Moved to the right by increasing the X coordinate
                );

            }

            // Save the slide
            string slidePath = Path.Combine(slideDirectory, Path.GetFileNameWithoutExtension(imagePath) + ".png");
            slide.Save(slidePath);
        }
    }


    private static void GenerateStyledSlides(List<Article> articles, string backgroundImagePath)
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
                // Set background image
                if (File.Exists(backgroundImagePath))
                {
                    using (Image bgImage = Image.FromFile(backgroundImagePath))
                    {
                        graphics.DrawImage(bgImage, 0, 0, slide.Width, slide.Height);
                    }
                }

                // Left Section: Image
                imageFileName = Path.GetFileName(new Uri(article.UrlToImage).LocalPath);
                imagePath = Path.Combine(imageDownloadDirectory, imageFileName);

                if (File.Exists(imagePath) && IsValidImage(imagePath))
                {
                    // Left Section: Image
                    int imageX = 40, imageY = 175, imageWidth = 360, imageHeight = 360;
                    graphics.FillRectangle(Brushes.White, imageX - 5, imageY - 5, imageWidth + 10, imageHeight + 10); // Border
                    using (Image articleImage = ResizeAndCropToSquare(imagePath, 300))
                    {
                        graphics.DrawImage(articleImage, imageX, imageY, imageWidth, imageHeight);
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid or missing image: {imagePath}");
                }

                // Right Section: Description
                // Right Section: Description Text
                RectangleF descriptionRect = new RectangleF(450, 120, slide.Width - 500, 550);

                StringFormat leftAlignFormat = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };

                DrawWrappedText(graphics, article.Description, new Font("Arial Bold", 30), Brushes.White, descriptionRect);

                // Bottom Section: Heading

                //// Bottom Section: Headline
                //RectangleF headlineRect = new RectangleF(0, slide.Height - 100, slide.Width, 100);
                //graphics.DrawString(article.Title, new Font("Arial Bold", 28), Brushes.White, new PointF(50, 620));
                // Bottom Section: Headline
                RectangleF headlineRect = new RectangleF(270, slide.Height - 150, slide.Width - 250, 100); // Adjusted to move right and wrap text
                StringFormat headlineFormat = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    FormatFlags = StringFormatFlags.LineLimit // Ensures text wrapping
                };

                // Draw the headline
                graphics.DrawString(
                    article.Title,
                    new Font("Arial Bold", 26),
                    Brushes.White,
                    headlineRect,
                    headlineFormat
                );


                // Optional Footer Text
                graphics.DrawString(
                    "Join Us, Like, Share and Subscribe!",
                    new Font("Arial-Italic", 20),
                    Brushes.DarkRed,
                    new PointF(300, 680) // Moved to the right by increasing the X coordinate
                );

            }

            // Save the slide
            string slidePath = Path.Combine(slideDirectory, Path.GetFileNameWithoutExtension(imagePath) + ".png");
            slide.Save(slidePath);
        }
    }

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
        StringFormat format = new StringFormat { LineAlignment = StringAlignment.Near, Alignment = StringAlignment.Near };
        graphics.DrawString(text, font, brush, rect, format);
    }

    private static void GenerateCryptoNewsVideo(List<Article> articles, List<CoinNewsData> art, List<Article> newsarticle)
    {
        string slideDirectory = Path.Combine(outputDirectory, "StyledSlides");
        var slidePaths = Directory.GetFiles(slideDirectory, "*.png").ToList();
        string audioDirectory = Path.Combine(outputDirectory, "Audio");
        Directory.CreateDirectory(audioDirectory);

        foreach (var slidePath in slidePaths)
        {

            //// Filter articles based on matching filenames in UrlToImage
            //var filteredArticles = articles.Where(item =>
            //    Path.GetFileNameWithoutExtension(new Uri(item.UrlToImage).LocalPath)
            //    .Contains(Path.GetFileNameWithoutExtension(slidePath))
            //).ToList();


            // Combine articles and art into a single query
            // Convert both to IEnumerable<Article> (or a compatible base type)
            var filteredArticles = articles
                .Where(item => Path.GetFileNameWithoutExtension(new Uri(item.UrlToImage).LocalPath)
                    .Contains(Path.GetFileNameWithoutExtension(slidePath)))
                .Concat(art.Where(item => Path.GetFileNameWithoutExtension(new Uri(item.image_url).LocalPath)
                    .Contains(Path.GetFileNameWithoutExtension(slidePath)))
                    .Select(item => new Article // Map art to Article type
                    {
                        UrlToImage = item.image_url, // Map fields appropriately
                        Title = item.title,
                        Description = item.text // Add other mappings if needed
                    }))
                .ToList();

            var fArticles = newsarticle.Where(item =>
                Path.GetFileNameWithoutExtension(new Uri(item.UrlToImage).LocalPath)
                .Contains(Path.GetFileNameWithoutExtension(slidePath))
            ).ToList();

            var combinedArticles = filteredArticles
    .Concat(fArticles)
    .ToList();

            // Check if any articles were found
            if (!combinedArticles.Any()) continue;  // Skip the loop iteration if no articles matched
            foreach (var article in combinedArticles)
            {
                string audioPath = Path.Combine(audioDirectory, $"{Path.GetFileNameWithoutExtension(slidePath)}.mp3");
                //GenerateVoiceOver(article.Title, article.Description, audioPath);

                string slideVideoPath = Path.Combine(outputDirectory, "Slides", $"{Path.GetFileNameWithoutExtension(slidePath)}.mp4");
                Directory.CreateDirectory(Path.GetDirectoryName(slideVideoPath));
                // string slideDirectoryVideo = @"C:\Users\HIIII\Downloads\CryptoNewsdemo\reader.mp4";
                GenerateSlideVideo(slidePath, audioPath, slideVideoPath);
            }
        }

        string finalVideoPath = Path.Combine(outputDirectory, "CryptoNewsToday.mp4");
        ConcatenateVideos(Directory.GetFiles(Path.Combine(outputDirectory, "Slides"), "*.mp4").ToList(), finalVideoPath);

    }


    private static void GenerateCoinBasedCryptoNewsVideo(List<CoinNewsData> articles)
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
               // GenerateVoiceOver(article.title, article.text, audioPath);

                string slideVideoPath = Path.Combine(outputDirectory, "Slides", $"{Path.GetFileNameWithoutExtension(slidePath)}.mp4");
                Directory.CreateDirectory(Path.GetDirectoryName(slideVideoPath));
                // string slideDirectoryVideo = @"C:\Users\HIIII\Downloads\CryptoNewsdemo\reader.mp4";
                GenerateSlideVideo(slidePath, audioPath, slideVideoPath);
            }
        }

        string finalVideoPath = Path.Combine(outputDirectory, "CryptoNews.mp4");
        ConcatenateVideos(Directory.GetFiles(Path.Combine(outputDirectory, "Slides"), "*.mp4").ToList(), finalVideoPath);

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
    private static void GenerateSlideVideo(string imagePath, string audioPath, string outputPath)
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

        //string arguments = $"-loop 1 -i \"{imagePath}\"  -i \"{audioPath}\" " +
        //                   $"-c:v libx264 -tune stillimage -pix_fmt yuv420p -c:a aac -shortest -y \"{outputPath}\"";
        string arguments = $"-loop 1 -i \"{imagePath}\" -i \"{audioPath}\" " +
                   $"-c:v libx264 -tune stillimage -pix_fmt yuv420p -c:a aac -shortest " +
                   $"-filter_complex \"[0:v]fade=t=in:st=0:d=1[v]; [v][1:a]concat=n=1:v=1:a=1[vout]\" " +
                   $"-map \"[vout]\" -map 1:a -y \"{outputPath}\"";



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
