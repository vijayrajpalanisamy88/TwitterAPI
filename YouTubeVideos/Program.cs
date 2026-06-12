using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.Runtime;
using Firebase.Database;
using Newtonsoft.Json;

namespace YouTubeVideos
{
    public class QuizQuestion
    {
        public string Question { get; set; }
        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public List<string> Options { get; set; }
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            Program vid = new Program();

            // Mock JSON data for quiz questions (replace with actual JSON input)
            string jsonQuiz = await vid.GetAllQA();
            if (jsonQuiz.ToString() != "[]")
            {
                // Deserialize JSON to a List of QuizQuestion objects
                var quizQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonQuiz);

                // Generate slides and audio files
                vid.GenerateStyledSlides(quizQuestions);

                // Combine slides and audio into a video
                //await vid.GenerateQuizVideo(jsonQuiz);
                await vid.GenerateShortsVideos(jsonQuiz);
            }
        }

        FirebaseClient firebaseQA = new FirebaseClient("https://cryptotalkiesqabot-default-rtdb.firebaseio.com/");

        public async Task<string> GetAllQA()
        {
            try
            {
                var questions = (await firebaseQA.Child("mcq_questions").OnceAsync<QuizQuestion>())
                    .Select(item => new QuizQuestion
                    {
                        Question = item.Object.Question,
                        Options = item.Object.Options,
                        CorrectAnswer = item.Object.CorrectAnswer,
                        CorrectAnswerIndex = item.Object.CorrectAnswerIndex
                    }).ToList();

                return JsonConvert.SerializeObject(questions);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching data: " + ex.Message);
                return "[]";
            }
        }

        public async Task GenerateQuizVideo(string jsonData)
        {
            List<QuizQuestion> questions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonData);

            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string audioFolder = Path.Combine(downloadsFolder, "ReencodedAudio");
            Directory.CreateDirectory(audioFolder);

            string clockSound = Path.Combine(downloadsFolder, "clockticking.mp3");
            string correctSound = Path.Combine(downloadsFolder, "correct1.mp3");

            string tempSlideListFile = Path.Combine(Path.GetTempPath(), "slidesList.txt");
            string concatenatedAudio = Path.Combine(downloadsFolder, "final_audio.mp3");

            // Step 1: Generate audio timings and slide list
            using (var slideWriter = new StreamWriter(tempSlideListFile))
            {
                for (int i = 0; i < questions.Count; i++)
                {
                    string questionSlide = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"slide_{i * 2 + 1}.png");
                    string answerSlide = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"slide_{i * 2 + 2}.png");
                    string audioChunk = Path.Combine(audioFolder, $"output_chunk{i}.mp3");

                    // Generate voiceover for question
                    GenerateVoiceoverWithPolly(questions[i].Question, audioChunk);

                    // Get audio duration
                    double audioDuration = GetAudioDuration(audioChunk);

                    // Write question slide timing
                    slideWriter.WriteLine($"file '{questionSlide}'");
                    slideWriter.WriteLine($"duration {audioDuration + 8}");

                    // Write answer slide timing (fixed 4 seconds)
                    slideWriter.WriteLine($"file '{answerSlide}'");
                    slideWriter.WriteLine("duration 4");
                }

                // Final slide to complete the video
                slideWriter.WriteLine($"file 'slide_{questions.Count * 2}.png'");
            }

            // Step 2: Concatenate audio files
            string tempAudioListFile = Path.Combine(Path.GetTempPath(), "audioFiles.txt");
            using (var audioWriter = new StreamWriter(tempAudioListFile))
            {
                for (int i = 0; i < questions.Count; i++)
                {
                    string audioChunk = Path.Combine(audioFolder, $"output_chunk{i}.mp3");
                    audioWriter.WriteLine($"file '{audioChunk}'");
                    audioWriter.WriteLine($"file '{clockSound}'");
                    audioWriter.WriteLine($"file '{correctSound}'");
                }
            }

            string ffmpegConcatAudioCommand = $"-f concat -safe 0 -i \"{tempAudioListFile}\" -c:a libmp3lame -b:a 192k \"{concatenatedAudio}\"";
            ExecuteFFmpeg(ffmpegConcatAudioCommand);

            // Step 3: Create video from slides and audio
            string outputVideoPath = Path.Combine(downloadsFolder, "CryptoQuiz.mp4");
            string slideshowCommand = $"-f concat -safe 0 -i \"{tempSlideListFile}\" -i \"{concatenatedAudio}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputVideoPath}\"";
            ExecuteFFmpeg(slideshowCommand);

            Console.WriteLine($"Video created successfully at: {outputVideoPath}");

            // Cleanup temporary files
            File.Delete(tempSlideListFile);
            File.Delete(tempAudioListFile);
        }
        public async Task GenerateShortsVideos(string jsonData)
        {
            // Deserialize quiz questions
            List<QuizQuestion> allQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonData);

            // Split questions into chunks of 4
            List<List<QuizQuestion>> chunks = SplitList(allQuestions, 4);

            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            int slideIndex = 1; // Track slide index globally for sequential naming

            for (int i = 0; i < chunks.Count; i++)
            {
                // Temporary files for slide and audio lists
                string tempSlideListFile = Path.Combine(Path.GetTempPath(), $"slidesList_{i}.txt");
                string tempAudioListFile = Path.Combine(Path.GetTempPath(), $"audioFiles_{i}.txt");
                string outputVideoPath = Path.Combine(downloadsFolder, $"shorts{i + 1}.mp4");

                string clockSound = Path.Combine(downloadsFolder, "clockticking.mp3");
                string correctSound = Path.Combine(downloadsFolder, "correct1.mp3");

                // Generate slides and audio for this chunk
                using (var slideWriter = new StreamWriter(tempSlideListFile))
                using (var audioWriter = new StreamWriter(tempAudioListFile))
                {
                    for (int j = 0; j < chunks[i].Count; j++)
                    {
                        // Paths for slides based on global slideIndex
                        string questionSlide = Path.Combine(downloadsFolder, $"slide_{slideIndex++}.png");
                        string answerSlide = Path.Combine(downloadsFolder, $"slide_{slideIndex++}.png");
                        string audioChunk = Path.Combine(downloadsFolder, $"audio_chunk_{i}_{j}.mp3");

                        // Generate voiceover for the question
                        GenerateVoiceoverWithPolly(chunks[i][j].Question, audioChunk);

                        // Verify slides and audio exist
                        if (!File.Exists(questionSlide) || !File.Exists(answerSlide) || !File.Exists(audioChunk))
                        {
                            Console.WriteLine($"Error: Missing files for question {j + 1} in chunk {i + 1}");
                            continue;
                        }

                        // Get audio duration
                        double audioDuration = GetAudioDuration(audioChunk);

                        // Write to slide list
                        slideWriter.WriteLine($"file '{questionSlide}'");
                        slideWriter.WriteLine($"duration {audioDuration + 8}");
                        slideWriter.WriteLine($"file '{answerSlide}'");
                        slideWriter.WriteLine("duration 4");

                        // Write to audio list
                        audioWriter.WriteLine($"file '{audioChunk}'");
                        audioWriter.WriteLine($"file '{clockSound}'");
                        audioWriter.WriteLine($"file '{correctSound}'");
                    }
                }

                // Concatenate audio files
                string concatenatedAudio = Path.Combine(downloadsFolder, $"audio_{i}.mp3");
                string audioConcatCommand = $"-f concat -safe 0 -i \"{tempAudioListFile}\" -c:a libmp3lame -b:a 192k \"{concatenatedAudio}\"";
                ExecuteFFmpeg(audioConcatCommand);

                // Create video from slides and audio
                string slideshowCommand = $"-f concat -safe 0 -i \"{tempSlideListFile}\" -i \"{concatenatedAudio}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputVideoPath}\"";
                ExecuteFFmpeg(slideshowCommand);

                Console.WriteLine($"Video created successfully at: {outputVideoPath}");

                // Cleanup temporary files
                File.Delete(tempSlideListFile);
                File.Delete(tempAudioListFile);
            }
        }

        //public async Task GenerateShortsVideos(string jsonData)
        //{
        //    // Deserialize quiz questions
        //    List<QuizQuestion> allQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonData);

        //    // Split questions into chunks of 4
        //    List<List<QuizQuestion>> chunks = SplitList(allQuestions, 4);

        //    string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        //    for (int i = 0; i < chunks.Count; i++)
        //    {
        //        // Temporary files for slide and audio lists
        //        string tempSlideListFile = Path.Combine(Path.GetTempPath(), $"slidesList_{i}.txt");
        //        string tempAudioListFile = Path.Combine(Path.GetTempPath(), $"audioFiles_{i}.txt");
        //        string outputVideoPath = Path.Combine(downloadsFolder, $"shorts{i + 1}.mp4");

        //        // Generate slides and audio for this chunk
        //        using (var slideWriter = new StreamWriter(tempSlideListFile))
        //        using (var audioWriter = new StreamWriter(tempAudioListFile))
        //        {
        //            for (int j = 0; j < chunks[i].Count; j++)
        //            {
        //                // Paths for slides and audio
        //                string questionSlide = Path.Combine(downloadsFolder, $"slide_{i}_{j * 2 + 1}.png");
        //                string answerSlide = Path.Combine(downloadsFolder, $"slide_{i}_{j * 2 + 2}.png");
        //                string audioChunk = Path.Combine(downloadsFolder, $"audio_chunk_{i}_{j}.mp3");

        //                // Generate slides
        //                GenerateStyledSlides(new List<QuizQuestion> { chunks[i][j] });

        //                // Generate voiceover for the question
        //                GenerateVoiceoverWithPolly(chunks[i][j].Question, audioChunk);

        //                // Verify files
        //                if (!File.Exists(questionSlide) || !File.Exists(answerSlide) || !File.Exists(audioChunk))
        //                {
        //                    Console.WriteLine($"Error: Missing files for question {j + 1} in chunk {i + 1}");
        //                    continue;
        //                }

        //                // Get audio duration
        //                double audioDuration = GetAudioDuration(audioChunk);

        //                // Write to slide list
        //                slideWriter.WriteLine($"file '{questionSlide}'");
        //                slideWriter.WriteLine($"duration {audioDuration + 8}");
        //                slideWriter.WriteLine($"file '{answerSlide}'");
        //                slideWriter.WriteLine("duration 4");

        //                // Write to audio list
        //                audioWriter.WriteLine($"file '{audioChunk}'");
        //            }
        //        }

        //        // Concatenate audio files
        //        string concatenatedAudio = Path.Combine(downloadsFolder, $"audio_{i}.mp3");
        //        string audioConcatCommand = $"-f concat -safe 0 -i \"{tempAudioListFile}\" -c:a libmp3lame -b:a 192k \"{concatenatedAudio}\"";
        //        ExecuteFFmpeg(audioConcatCommand);

        //        // Create video from slides and audio
        //        string slideshowCommand = $"-f concat -safe 0 -i \"{tempSlideListFile}\" -i \"{concatenatedAudio}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputVideoPath}\"";
        //        ExecuteFFmpeg(slideshowCommand);

        //        Console.WriteLine($"Video created successfully at: {outputVideoPath}");

        //        // Cleanup temporary files
        //        File.Delete(tempSlideListFile);
        //        File.Delete(tempAudioListFile);
        //    }
        //}

        // Helper to split a list into chunks
        private List<List<T>> SplitList<T>(List<T> source, int chunkSize)
        {
            return source
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / chunkSize)
                .Select(g => g.Select(x => x.Value).ToList())
                .ToList();
        }


        public void GenerateVoiceoverWithPolly(string text, string outputFilePath)
        {
            // Replace with your AWS credentials
            string accessKey = "AKIATR5PCK6ICGTZ54PW";
            string secretKey = "aiaKW02t15zO5d0/FsMC2EIuS8I6Bbc9yd2RF1bO";
            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            // Initialize Amazon Polly client
            using (var client = new AmazonPollyClient(credentials, Amazon.RegionEndpoint.USEast1))
            {
                // Create speech request
                var request = new SynthesizeSpeechRequest
                {
                    Text = text,
                    OutputFormat = OutputFormat.Mp3,
                    VoiceId = VoiceId.Raveena,
                    LanguageCode = LanguageCode.EnIN

                };

                // Generate speech and save to file
                using (var response = client.SynthesizeSpeechAsync(request).Result)
                using (var fileStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
                {
                    response.AudioStream.CopyTo(fileStream);
                }
                Console.WriteLine($"Voiceover saved at: {outputFilePath}");
            }
        }

        public double GetAudioDuration(string audioFilePath)
        {
            string command = $"-i \"{audioFilePath}\" -f null - -hide_banner";
            string output = ExecuteFFmpegWithOutput(command);

            string durationPattern = @"Duration: (\d{2}):(\d{2}):(\d{2}\.\d{2})";
            var match = System.Text.RegularExpressions.Regex.Match(output, durationPattern);

            if (match.Success)
            {
                double hours = double.Parse(match.Groups[1].Value);
                double minutes = double.Parse(match.Groups[2].Value);
                double seconds = double.Parse(match.Groups[3].Value);
                return hours * 3600 + minutes * 60 + seconds;
            }

            throw new Exception($"Unable to get duration for audio file: {audioFilePath}");
        }

        public string ExecuteFFmpegWithOutput(string arguments)
        {
            using (var process = new Process())
            {
                process.StartInfo.FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe"; // Ensure FFmpeg path is correct
                process.StartInfo.Arguments = arguments;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                string errorOutput = process.StandardError.ReadToEnd(); // Metadata is typically in StandardError
                string standardOutput = process.StandardOutput.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"FFmpeg execution failed. Error Output: {errorOutput}");
                }

                return errorOutput + standardOutput; // Combine outputs for debugging purposes
            }
        }

        public static void ExecuteFFmpeg(string arguments)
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

   

        void GenerateStyledSlides(List<QuizQuestion> questions)
        {
            int slideIndex = 1;
            System.Drawing.Font questionFont = new System.Drawing.Font("Arial Rounded MT Bold", 35);  // Larger font for question
            System.Drawing.Font optionFont = new System.Drawing.Font("Arial", 22); // Slightly smaller font for options
            Brush textBrush = Brushes.White;  // White text for visibility
            Brush optionBrush = Brushes.Black; // Black text for options
            string watermarkText = "Join Us, Like, Share and Subscribe Now!";
            string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png";

            foreach (var question in questions)
            {
                // Update the slide size to 9:16 ratio (portrait mode)
                Bitmap slide = new Bitmap(720, 1280); // Height is larger than width (9:16 ratio)
                using (Graphics graphics = Graphics.FromImage(slide))
                {
                    // Background Color - Dark Blue for good contrast
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new Rectangle(0, 0, slide.Width, slide.Height),
                        Color.FromArgb(0, 123, 255), // Bright Blue
                        Color.FromArgb(10, 45, 100), // Dark Blue
                        45)) // Angle of the gradient
                    {
                        graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);
                    }

                    // Draw Question Rectangle with padding
                    RectangleF questionRect = new RectangleF(50, 50, 620, 200); // Adjusted width and position for portrait mode

                    // Draw Question Text (Wrapped inside the box)
                    DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                    // Draw Option Rectangles and Text (Vertical Layout)
                    int optionStartY = 350;
                    int optionSpacing = 150;  // Adjusted vertical space between options for better readability
                    string[] optionLabels = { "A:", "B:", "C:", "D:" };

                    if (question.Options.Count < 5)
                    {
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            int y = optionStartY + i * optionSpacing; // Increment Y for each option

                            // Option Box - Blue with padding
                            RectangleF optionRect = new RectangleF(50, y, 620, 120); // Adjusted size for portrait layout
                            graphics.FillRectangle(new SolidBrush(System.Drawing.Color.CornflowerBlue), optionRect); // Medium blue
                            graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), optionRect.X, optionRect.Y, (int)optionRect.Width, (int)optionRect.Height);

                            // Option Text - Ensuring text stays within the box
                            string optionText = $"{optionLabels[i]} {question.Options[i]}";
                            float padding = 10;
                            RectangleF textRect = new RectangleF(50 + padding, y + padding, 620 - 2 * padding, 120 - 2 * padding); // Padding inside box

                            // Draw the Option Text wrapped inside the rectangle
                            DrawWrappedTextslide(graphics, optionText, optionFont, optionBrush, textRect);
                        }

                        // Watermark Text - Light gray
                        graphics.DrawString(watermarkText, new System.Drawing.Font("Arial-Italic", 24), Brushes.LightGray, new PointF(50, 1000));

                        // Add Logo
                        if (File.Exists(logoPath))
                        {
                            Image logo = Image.FromFile(logoPath);
                            graphics.DrawImage(logo, 600, 1150, 100, 100);
                        }
                    }
                }

                slide.Save(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"slide_{slideIndex++}.png"));

                // Second slide with correct answers highlighted
                Bitmap slide2 = new Bitmap(720, 1280);
                using (Graphics graphics = Graphics.FromImage(slide2))
                {
                    // Background Color - Dark Blue for good contrast
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new Rectangle(0, 0, slide.Width, slide.Height),
                        Color.FromArgb(0, 123, 255), // Bright Blue
                        Color.FromArgb(10, 45, 100), // Dark Blue
                        45)) // Angle of the gradient
                    {
                        graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);
                    }

                    // Draw Question Rectangle with padding
                    RectangleF questionRect = new RectangleF(50, 50, 620, 200);

                    // Draw Question Text (Wrapped inside the box)
                    DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                    // Draw Option Rectangles and Text (Vertical Layout)
                    int optionStartY = 350;
                    int optionSpacing = 150;  // Adjusted vertical space between options
                    string[] optionLabels = { "A:", "B:", "C:", "D:" };
                    if (question.Options.Count < 5)
                    {
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            int y = optionStartY + i * optionSpacing; // Increment Y for each option

                            // Determine background color for the option
                            Color optionColor;
                            if (question.CorrectAnswerIndex == i)  // Check if this option is the correct answer
                            {
                                optionColor = Color.LightGreen;  // Correct answer color (light green)
                            }
                            else
                            {
                                optionColor = Color.CornflowerBlue;  // Default blue for other options
                            }

                            // Option Box - Blue with padding
                            RectangleF optionRect = new RectangleF(50, y, 620, 120);
                            graphics.FillRectangle(new SolidBrush(optionColor), optionRect);
                            graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), (int)optionRect.X, (int)optionRect.Y, (int)optionRect.Width, (int)optionRect.Height);

                            // Option Text - Ensuring text stays within the box
                            string optionText = $"{optionLabels[i]} {question.Options[i]}";
                            float padding = 10;
                            RectangleF textRect = new RectangleF(50 + padding, y + padding, 620 - 2 * padding, 120 - 2 * padding);

                            // Draw the Option Text wrapped inside the rectangle
                            DrawWrappedTextslide(graphics, optionText, optionFont, optionBrush, textRect);
                        }

                        // Watermark Text - Light gray
                        graphics.DrawString(watermarkText, new System.Drawing.Font("Arial-Italic", 24), Brushes.LightGray, new PointF(50, 1000));

                        // Add Logo
                        if (File.Exists(logoPath))
                        {
                            Image logo = Image.FromFile(logoPath);
                            graphics.DrawImage(logo, 600, 1150, 100, 100);
                        }
                    }
                }
                slide2.Save(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"slide_{slideIndex++}.png"));
            }
        }

        void DrawWrappedTextslide(Graphics graphics, string text, Font font, Brush brush, RectangleF rect)
        {
            // Create a string format to handle text wrapping
            StringFormat stringFormat = new StringFormat
            {
                LineAlignment = StringAlignment.Center, // Center the text vertically
                Alignment = StringAlignment.Near // Align the text to the left within the box
            };

            // Draw the wrapped text within the given rectangle
            graphics.DrawString(text, font, brush, rect, stringFormat);
        }

    }
}
