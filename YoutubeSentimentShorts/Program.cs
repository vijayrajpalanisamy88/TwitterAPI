using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Collections.Generic;
using Tesseract;

class Program
{
    static void Main()
    {
        string tesseractDataPath = @"C:\Users\HIIII\AppData\Local\Programs\Tesseract-OCR\tessdata";
        string ffmpegPath = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe";
        string imagesDir = @"C:\Users\HIIII\OneDrive\Desktop\CryptoSentiment\coin_screenshots";
        string outputDir = Path.Combine(imagesDir, "with_emoji");
        string tempDir = Path.Combine(imagesDir, "temp_videos");
        string outputVideo = Path.Combine(imagesDir, "coin_shorts.mp4");

        Directory.CreateDirectory(outputDir);
        Directory.CreateDirectory(tempDir);

        List<string> tempVideos = new List<string>();

        foreach (var imagePath in Directory.GetFiles(imagesDir, "coin_*.png"))
        {
            try
            {
                string fileName = Path.GetFileName(imagePath);
                string outputImagePath = Path.Combine(outputDir, fileName);
                string sentimentText = ExtractSentiment(imagePath, tesseractDataPath);

                Console.WriteLine($"[OCR] {fileName} sentiment: '{sentimentText}'");

                string emoji = GetEmoji(sentimentText);
                Color emojiColor = GetEmojiColor(sentimentText);

                // Create a 1080x1920 canvas and center the original image
                using (var canvas = new Bitmap(1080, 1920))
                using (var g = Graphics.FromImage(canvas))
                using (var src = new Bitmap(imagePath))
                {
                    g.Clear(Color.Black);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                    // Calculate scale and position to fit image in 1080x1720 (leave 200px for emoji)
                    int emojiSpace = 200;
                    int targetHeight = 1920 - emojiSpace;
                    float scale = Math.Min(1080f / src.Width, targetHeight / (float)src.Height);
                    int drawWidth = (int)(src.Width * scale);
                    int drawHeight = (int)(src.Height * scale);
                    int x = (1080 - drawWidth) / 2;
                    int y = (targetHeight - drawHeight) / 2;

                    g.DrawImage(src, x, y, drawWidth, drawHeight);

                    // Draw emoji at the bottom center
                    using (var font = new Font("Segoe UI Emoji", 120, FontStyle.Bold))
                    using (var brush = new SolidBrush(emojiColor))
                    {
                        RectangleF emojiRect = new RectangleF(0, 1920 - emojiSpace, 1080, emojiSpace);
                        StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(emoji, font, brush, emojiRect, format);
                    }

                    canvas.Save(outputImagePath, System.Drawing.Imaging.ImageFormat.Png);
                }
                Console.WriteLine($"✅ Saved image with emoji: {outputImagePath}");

                // Create short video from image (vertical 1080x1920)
                string tempVideo = Path.Combine(tempDir, Path.GetFileNameWithoutExtension(fileName) + ".mp4");
                string ffmpegArgs = $"-loop 1 -i \"{outputImagePath}\" -f lavfi -i anullsrc=channel_layout=stereo:sample_rate=44100 -t 3 -r 30 -pix_fmt yuv420p -shortest \"{tempVideo}\"";
                RunFFmpeg(ffmpegPath, ffmpegArgs, "[VIDEO]");

                tempVideos.Add(tempVideo);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to process {imagePath}: {ex.Message}");
            }
        }

        // Create concat.txt
        string concatFile = Path.Combine(tempDir, "concat.txt");
        using (var writer = new StreamWriter(concatFile))
        {
            foreach (var video in tempVideos)
                writer.WriteLine($"file '{video.Replace("\\", "/")}'");
        }

        // Merge all videos
        string mergeArgs = $"-f concat -safe 0 -i \"{concatFile}\" -c copy \"{outputVideo}\"";
        RunFFmpeg(ffmpegPath, mergeArgs, "[MERGE]");

        Console.WriteLine("🎬 Final video created: " + outputVideo);
    }

    static string ExtractSentiment(string imagePath, string tessData)
    {
        try
        {
            using (var engine = new TesseractEngine(tessData, "eng", EngineMode.Default))
            using (var img = Pix.LoadFromFile(imagePath))
            using (var page = engine.Process(img))
            {
                return page.GetText().Trim().ToLower();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[OCR ERROR] {Path.GetFileName(imagePath)}: {ex.Message}");
            return "";
        }
    }

    static string GetEmoji(string sentiment)
    {
        if (string.IsNullOrWhiteSpace(sentiment)) return "❓";
        sentiment = sentiment.ToLower();
        int pos = sentiment.IndexOf("positive");
        int neg = sentiment.IndexOf("negative");
        int neu = sentiment.IndexOf("neutral");

        int min = int.MaxValue;
        string result = "❓";
        if (pos >= 0 && pos < min) { min = pos; result = "😊"; }
        if (neg >= 0 && neg < min) { min = neg; result = "😢"; }
        if (neu >= 0 && neu < min) { min = neu; result = "😐"; }
        return result;
    }

    static Color GetEmojiColor(string sentiment)
    {
        if (string.IsNullOrWhiteSpace(sentiment)) return Color.White;
        sentiment = sentiment.ToLower();
        int pos = sentiment.IndexOf("positive");
        int neg = sentiment.IndexOf("negative");
        int neu = sentiment.IndexOf("neutral");

        int min = int.MaxValue;
        Color result = Color.White;
        if (pos >= 0 && pos < min) { min = pos; result = Color.LimeGreen; }
        if (neg >= 0 && neg < min) { min = neg; result = Color.Red; }
        if (neu >= 0 && neu < min) { min = neu; result = Color.Goldenrod; }
        return result;
    }

    static void RunFFmpeg(string ffmpegPath, string arguments, string tag)
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = arguments,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
            Console.WriteLine($"{tag} ❌ FFmpeg failed: {error}");
        else
            Console.WriteLine($"{tag} ✅ FFmpeg completed.");
    }
}