using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using FirebaseHelper;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Fetch articles from Firebase
                FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
                List<Article> getAllNews = new List<Article>();
                var firebaseArticles = (List<FirebaseHelper.Article>)fh.GetAllNews().Result;

                foreach (var firebaseArticle in firebaseArticles)
                {
                    getAllNews.Add(new Article
                    {
                        Title = firebaseArticle.Title,
                        Description = firebaseArticle.Description,
                        Sentiment = firebaseArticle.Sentiment,
                        Url = firebaseArticle.UrlToImage
                    });
                }

                if (getAllNews == null || getAllNews.Count == 0)
                {
                    Console.WriteLine("No news articles found.");
                    return;
                }

                // Video details
                string inputVideoPath = @"C:\Users\HIIII\Downloads\news.mp4";
                string outputVideoPath = @"C:\Users\HIIII\Downloads\FinalCryptoNews.mp4";
                double videoLengthSeconds = 180; // 5 minutes and 30 seconds
                double imageDurationSeconds = 6;

                // Calculate total images to be used
                int maxImages = (int)(videoLengthSeconds / imageDurationSeconds);
                List<Article> articlesToUse = getAllNews.GetRange(0, Math.Min(maxImages, getAllNews.Count));

                // Generate images with text overlay
                string imagesDirectory = Path.Combine(Path.GetTempPath(), "NewsImages");
                Directory.CreateDirectory(imagesDirectory);

                int imageIndex = 0;
                foreach (Article article in articlesToUse)
                {
                    string imagePath = Path.Combine(imagesDirectory, $"image_{imageIndex++}.png");
                    GenerateImage(article, imagePath);
                }

                // Create video with FFmpeg
                CreateVideoWithImages(inputVideoPath, imagesDirectory, outputVideoPath, imageDurationSeconds);

                Console.WriteLine("Video creation complete: " + outputVideoPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        /// <summary>
        /// Generates an image with text overlay.
        /// </summary>
        /// <summary>
        /// Generates an image with styled text for better alignment and spacing.
        /// </summary>
        /// <summary>
        /// Generates an image with a headline and description. The headline auto-scales, and the description wraps and starts immediately after the headline.
        /// </summary>
        static void GenerateImage(Article article, string outputPath)
        {
            int width = 1920; // HD resolution
            int height = 1080;
            int padding = 50;

            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                // Draw background
                graphics.Clear(Color.Blue);

                // Load article image if available
                if (!string.IsNullOrEmpty(article.Url) && Uri.IsWellFormedUriString(article.Url, UriKind.Absolute))
                {
                    try
                    {
                        using (var webClient = new System.Net.WebClient())
                        {
                            byte[] imageBytes = webClient.DownloadData(article.Url);
                            using (var stream = new MemoryStream(imageBytes))
                            using (var articleImage = Image.FromStream(stream))
                            {
                                graphics.DrawImage(articleImage, 0, 0, width, height);
                            }
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Failed to load image. Using default background.");
                    }
                }

                // Overlay text
                Font headlineFont = new Font("Arial", 36, FontStyle.Bold);
                Font descriptionFont = new Font("Arial", 24);
                Brush textBrush = Brushes.White;

                // Headline area
                RectangleF headlineRect = new RectangleF(padding, padding, width - 2 * padding, height / 3);
                string headline = WrapTextToLines(graphics, article.Title, headlineFont, headlineRect.Width, 2);
                graphics.DrawString(headline, AutoScaleFont(graphics, headline, headlineFont, headlineRect), textBrush, headlineRect);

                // Description area
                RectangleF descriptionRect = new RectangleF(padding, headlineRect.Bottom + 20, width - 2 * padding, height - headlineRect.Bottom - 2 * padding);
                DrawTextWithWrapping(graphics, article.Description, descriptionFont, textBrush, descriptionRect);

                // Save the image
                bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Wraps the text into the specified number of lines based on width.
        /// </summary>
        static string WrapTextToLines(Graphics graphics, string text, Font font, float maxWidth, int maxLines)
        {
            string[] words = text.Split(' ');
            string currentLine = "";
            List<string> lines = new List<string>();

            foreach (string word in words)
            {
                string testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
                SizeF size = graphics.MeasureString(testLine, font);

                if (size.Width > 500)
                {
                    lines.Add(currentLine);
                    currentLine = word;

                    if (lines.Count >= maxLines )
                        break; // Stop when maxLines are reached
                }
                else
                {
                    currentLine = testLine;
                }
            }

            lines.Add(currentLine); // Add the last line

            // Combine lines and truncate if exceeding maxLines
            return string.Join("\n", lines.Take(maxLines));
        }

        /// <summary>
        /// Auto-scales font size to fit text within a given rectangle.
        /// </summary>
        static Font AutoScaleFont(Graphics graphics, string text, Font baseFont, RectangleF rect)
        {
            float fontSize = baseFont.Size;
            Font font = baseFont;

            while (fontSize > 1)
            {
                font = new Font(baseFont.FontFamily, fontSize, baseFont.Style);
                SizeF size = graphics.MeasureString(text, font, (int)rect.Width);

                if (size.Height <= rect.Height)
                    return font;

                fontSize -= 0.5f; // Reduce font size
            }

            return font;
        }

        /// <summary>
        /// Auto-scales font size to fit text into the specified number of lines.
        /// </summary>
        /// <summary>
        /// Auto-scales font size to fit text into the specified number of lines.
        /// </summary>
        static Font AutoScaleFontToLines(Graphics graphics, string text, Font baseFont, RectangleF rect, int maxLines)
        {
            Font font = baseFont;
            float fontSize = font.Size;

            while (fontSize > 1) // Prevent font size from going too small
            {
                font = new Font(baseFont.FontFamily, fontSize, baseFont.Style);

                // Split the text into multiple lines to check how many lines it takes
                StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.Word
                };

                string[] words = text.Split(' ');
                List<string> lines = new List<string>();
                string currentLine = string.Empty;

                foreach (string word in words)
                {
                    string testLine = currentLine.Length > 0 ? $"{currentLine} {word}" : word;
                    SizeF size = graphics.MeasureString(testLine, font, (int)rect.Width);

                    if (size.Width > rect.Width)
                    {
                        lines.Add(currentLine);
                        currentLine = word;

                        if (lines.Count >= maxLines)
                            break; // Stop checking after max lines
                    }
                    else
                    {
                        currentLine = testLine;
                    }
                }

                if (lines.Count < maxLines)
                {
                    lines.Add(currentLine);
                }

                // If text fits within the allowed number of lines, return the font
                if (lines.Count <= maxLines)
                    return font;

                fontSize -= 0.5f; // Decrease font size and try again
            }

            return font; // Return the smallest font size if nothing fits
        }


       

        /// <summary>
        /// Draws text with word wrapping within a rectangle.
        /// </summary>
        static void DrawTextWithWrapping(Graphics graphics, string text, Font font, Brush brush, RectangleF rect)
        {
            StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.Word
            };

            string[] words = text.Split(' ');
            string line = string.Empty;
            float y = rect.Y;

            foreach (string word in words)
            {
                string testLine = line.Length > 0 ? $"{line} {word}" : word;
                SizeF textSize = graphics.MeasureString(testLine, font, (int)rect.Width);

                if (textSize.Width > 550)
                {               
                    graphics.DrawString(line, font, brush, new RectangleF(rect.X, y, rect.Width, textSize.Height), format);
                    line = word;
                    y += textSize.Height;

                    // Stop if we reach the bottom of the rectangle
                    if (y + textSize.Height > rect.Bottom)
                        break;
                }
                else
                {
                    line = testLine;
                }
            }

            // Draw the last remaining line
            if (y <= rect.Bottom)
            {
                graphics.DrawString(line, font, brush, new RectangleF(rect.X, y, rect.Width, rect.Height - y), format);
            }
        }


        /// <summary>
        /// Creates a video by overlaying images onto an input video.
        /// </summary>
        static void CreateVideoWithImages(string inputVideo, string imagesDirectory, string outputVideo, double imageDurationSeconds)
        {
            string ffmpegPath = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe";

            // Create input text file for FFmpeg
            string inputFilePath = Path.Combine(imagesDirectory, "input.txt");
            using (StreamWriter writer = new StreamWriter(inputFilePath))
            {
                string[] imageFiles = Directory.GetFiles(imagesDirectory, "*.png");
                foreach (string imageFile in imageFiles)
                {
                    writer.WriteLine($"file '{imageFile}'");
                    writer.WriteLine($"duration {imageDurationSeconds}");
                }

                // Repeat the last image for seamless looping
                if (imageFiles.Length > 0)
                {
                    writer.WriteLine($"file '{imageFiles[1]}'");
                }
            }

            //// FFmpeg command for better overlay
            //string arguments = $"-y -i \"{inputVideo}\" -f concat -safe 0 -i \"{inputFilePath}\" " +
            //                   "-filter_complex \"[1:v]scale=1280:720[overlay];[0:v][overlay]overlay=0:0\" " +
            //                   "-map 0:a? -c:v libx264 -crf 23 -preset veryfast -shortest " +
            //                   $"\"{outputVideo}\"";

            string arguments = $"-y -i \"{inputVideo}\" -f concat -safe 0 -i \"{inputFilePath}\" " +
                   "-filter_complex \"[1:v]scale=1280:720[overlay];[0:v][overlay]overlay=0:0\" " +
                   "-map 0:a? -c:v libx264 -crf 18 -preset slow -pix_fmt yuv420p -shortest " +
                   $"\"{outputVideo}\"";


            RunFfmpegProcess(ffmpegPath, arguments);
        }

        private static void RunFfmpegProcess(string ffmpegPath, string arguments)
        {
            Process ffmpeg = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            try
            {
                ffmpeg.Start();
                string errorOutput = ffmpeg.StandardError.ReadToEnd();
                ffmpeg.WaitForExit();

                if (ffmpeg.ExitCode != 0)
                {
                    Console.WriteLine("FFmpeg process failed:");
                    Console.WriteLine(errorOutput);
                }
                else
                {
                    Console.WriteLine("Video created successfully: " + arguments);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error running FFmpeg: " + ex.Message);
            }
        }

        public class Article
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string Sentiment { get; set; }
            public string Url { get; set; }
        }
    }
}
