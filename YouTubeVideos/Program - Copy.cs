using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Text;
using FirebaseHelper;
using Firebase.Database;
using System.Threading.Tasks;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.Runtime;
using System.Linq;
using Color = System.Drawing.Color;
using System.Collections;
using System.Text.Json;
using System.Threading;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;

namespace YouTubeVideos
{
    // Define a model for individual quiz questions
    public class QuizQuestion
    {
        public string Question { get; set; }
        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public List<string> Options { get; set; }
        public double SlideDuration { get; set; } // Duration for this slide in seconds
    }

    internal class Program
    {
        FirebaseClient firebaseQA = new FirebaseClient("https://cryptotalkiesqabot-default-rtdb.firebaseio.com/");

        public async Task<string> GetAllQA()
        {
            List<QuizQuestion> ar = new List<QuizQuestion>();
            try
            {
                var ch = (await firebaseQA
                    .Child("mcq_questions")
                    .OnceAsync<QuizQuestion>()).Select(item => new QuizQuestion
                    {
                        Question = item.Object.Question,
                        Options = item.Object.Options,
                        CorrectAnswer = item.Object.CorrectAnswer,
                        CorrectAnswerIndex = item.Object.CorrectAnswerIndex,
                    }).ToList();

                ar = ch;

                // Serialize the list to JSON
                return JsonConvert.SerializeObject(ar);
            }
            catch (Exception ex)
            {
                // Return an empty JSON array in case of an error
                return "[]";
            }
        }

        static async Task Main(string[] args)
        {
            Program vid = new Program();

            // Load quiz questions from a JSON file
            string jsonQuiz = await vid.GetAllQA();
            List<QuizQuestion> quizQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonQuiz);

            Program program = new Program();

            // Define folders for storing generated files
            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string slidesFolder = Path.Combine(downloadsFolder, "slides"); // Folder to store slides
            string outputVideoPath = Path.Combine(downloadsFolder, "finalQuizVideo.mp4");

            // Create the quiz video with synchronized audio and slides
            program.CreateQuizVideoWithSync(quizQuestions, slidesFolder, outputVideoPath);

            Console.WriteLine("Final quiz video created successfully at: " + outputVideoPath);
        }

        public void CreateQuizVideoWithSync(List<QuizQuestion> questions, string slidesFolder, string outputVideoPath)
        {
            string ffmpegPath = @"C:\\Users\\HIIII\\OneDrive\\Documents\\ffmpeg-2024-11-11-git-96d45c3b21-full_build\\bin\\ffmpeg.exe";
            string tempAudioListFile = Path.Combine(Path.GetTempPath(), "audioList.txt");
            string tempSlideListFile = Path.Combine(Path.GetTempPath(), "slidesList.txt");

            string clockSoundPath = Path.Combine(slidesFolder, "clockticking.mp3");
            string correctAnswerSoundPath = Path.Combine(slidesFolder, "correctanswer.mp3");

            Directory.CreateDirectory(slidesFolder);

            // Step 1: Generate slides and audio
            using (var audioWriter = new StreamWriter(tempAudioListFile))
            using (var slideWriter = new StreamWriter(tempSlideListFile))
            {
                try
                {
                    int slideIndex = 1;

                    foreach (var question in questions)
                    {
                        // Generate slides for question and answer
                        string questionSlidePath = Path.Combine(slidesFolder, $"slide_{slideIndex}.png");
                        string answerSlidePath = Path.Combine(slidesFolder, $"slide_{slideIndex + 1}.png");

                        GenerateQuestionSlide(question, questionSlidePath);
                        GenerateAnswerSlide(question, answerSlidePath);

                        // Generate audio for the question
                        string questionAudioPath = Path.Combine(slidesFolder, $"audio_{slideIndex}.mp3");
                        //  GenerateVoiceoverWithPolly(question.Question, questionAudioPath);

                        // Combine audio: Question voice-over + Clock ticking + Correct answer sound
                        string combinedAudioPath = Path.Combine(slidesFolder, $"combined_audio_{slideIndex}.mp3");
                        //CombineAudioTracks(new List<string> { questionAudioPath, clockSoundPath, correctAnswerSoundPath }, combinedAudioPath);

                        // Get the duration of the combined audio file (for the slide duration)
                        double audioDuration = GetAudioDuration(combinedAudioPath);

                        // Write to audio list for FFmpeg
                        audioWriter.WriteLine($"file '{combinedAudioPath}'");

                        // Write to slide list for FFmpeg
                        slideWriter.WriteLine($"file '{questionSlidePath}'");
                        slideWriter.WriteLine($"duration {audioDuration}"); // Duration based on audio length
                        slideWriter.WriteLine($"file '{answerSlidePath}'");
                        slideWriter.WriteLine("duration 2"); // Duration for answer slide

                        slideIndex += 2;
                    }
                }
                finally
                {
                    slideWriter?.Dispose();
                }
            }

            // Step 2: Merge audio and video using FFmpeg
            string finalAudioPath = Path.Combine(slidesFolder, "final_audio.mp3");
            string finalSlidePath = Path.Combine(slidesFolder, "final_slides.mp4");
            string finalTrimSlidePath = Path.Combine(slidesFolder, "final_Slides_Video.mp4");

            // Combine all audio files into one
           // CombineAudioFilesUsingFFmpeg(tempAudioListFile, finalAudioPath);

            // Create video from slides
            string slidesCommand = $"-f concat -safe 0 -i \"{tempSlideListFile}\" -vsync vfr -pix_fmt yuv420p -c:v libx264 -shortest \"{finalSlidePath}\"";
            ExecuteFFmpeg(slidesCommand);

           
            // Merge final slides video with audio
            string finalCommand = $"-i \"{finalSlidePath}\" -i \"{finalAudioPath}\" -c:v copy -c:a aac -shortest \"{outputVideoPath}\"";
            ExecuteFFmpeg(finalCommand);

            // Cleanup temporary files
            File.Delete(tempAudioListFile);
            File.Delete(tempSlideListFile);

            Console.WriteLine($"Quiz video created successfully at: {outputVideoPath}");
        }

        public void SyncAudioAndVideo(string inputVideoPath, string inputAudioPath, string outputVideoPath, int startSeconds)
        {
           
            string arguments = $"-i \"{inputVideoPath}\" -ss {startSeconds} -i \"{inputAudioPath}\" -c:v copy -c:a aac -pix_fmt yuv420p -shortest \"{outputVideoPath}\"";

            // Execute the FFmpeg command
            ExecuteFFmpeg(arguments);
        }

       

        public double GetVideoDuration(string videoFilePath)
        {
            string command = $"-i \"{videoFilePath}\"";
            string output = ExecuteFFmpegWithOut(command);

            // Use regular expression to find the Duration in the output
            string durationPattern = @"Duration: (\d{2}:\d{2}:\d{2}\.\d{2})";
            Regex regex = new Regex(durationPattern);

            Match match = regex.Match(output);
            if (match.Success)
            {
                // Extract the matched duration string (e.g., 00:00:13.64)
                string durationString = match.Groups[1].Value;

                // Log the extracted duration string for debugging
                Console.WriteLine($"Extracted Duration: '{durationString}'");

                // Try parsing the duration string explicitly with TimeSpan.ParseExact (hh:mm:ss.ff format)
                try
                {
                    TimeSpan duration = TimeSpan.ParseExact(durationString, @"hh\:mm\:ss\.ff", null);
                    return duration.TotalSeconds; // Return duration in seconds
                }
                catch (FormatException ex)
                {
                    // If parsing fails, log the error and the string that failed
                    Console.WriteLine($"Failed to parse duration string: {durationString}");
                    Console.WriteLine("Exception: " + ex.Message);
                    throw;
                }
            }

            // If the duration line was not found, log the entire output for debugging
            Console.WriteLine("Duration not found in FFmpeg output:\n" + output);
            return 0; // Default value if duration not found
        }

        public string ExecuteFFmpegWithOut(string command)
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = @"C:\ffmpeg\bin\ffmpeg.exe", // Path to FFmpeg
                Arguments = command,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processStartInfo))
            using (var reader = process.StandardOutput)
            {
                return reader.ReadToEnd();
            }
        }


        public void TrimVideo(string inputVideoPath, string outputVideoPath, int trimSeconds)
        {
          
            string arguments = $"-ss {trimSeconds} -i \"{inputVideoPath}\" -c:v copy -c:a copy \"{outputVideoPath}\"";

            // Execute the FFmpeg command
            ExecuteFFmpeg(arguments);
        }

      

        public double GetAudioDuration(string audioFilePath)
        {
            string command = $"-i \"{audioFilePath}\"";
            string output = ExecuteFFmpegWithOutput(command);

            // Use regular expression to find the Duration in the output
            string durationPattern = @"Duration: (\d{2}:\d{2}:\d{2}\.\d{2})";
            Regex regex = new Regex(durationPattern);

            Match match = regex.Match(output);
            if (match.Success)
            {
                // Extract the matched duration string (e.g., 00:00:13.64)
                string durationString = match.Groups[1].Value;

                // Log the extracted duration string for debugging
                Console.WriteLine($"Extracted Duration: '{durationString}'");

                // Try parsing the duration string explicitly with TimeSpan.ParseExact (hh:mm:ss.ff format)
                try
                {
                    TimeSpan duration = TimeSpan.ParseExact(durationString, @"hh\:mm\:ss\.ff", null);
                    return duration.TotalSeconds; // Return duration in seconds
                }
                catch (FormatException ex)
                {
                    // If parsing fails, log the error and the string that failed
                    Console.WriteLine($"Failed to parse duration string: {durationString}");
                    Console.WriteLine("Exception: " + ex.Message);
                    throw;
                }
            }

            // If the duration line was not found, log the entire output for debugging
            Console.WriteLine("Duration not found in FFmpeg output:\n" + output);
            return 0; // Default value if duration not found
        }


        // Helper to execute FFmpeg and get the output
        public string ExecuteFFmpegWithOutput(string arguments)
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe",
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processStartInfo))
            {
                using (var reader = process.StandardError)
                {
                    string errorOutput = reader.ReadToEnd();
                    return errorOutput;
                }
            }
        }

        public void GenerateQuestionSlide(QuizQuestion question, string slidePath)
        {
            System.Drawing.Font questionFont = new System.Drawing.Font("Arial-Bold", 34);  // Larger font for question
            System.Drawing.Font optionFont = new System.Drawing.Font("Arial", 22); // Slightly smaller font for options
            Brush textBrush = Brushes.White;  // White text for visibility
            Brush optionBrush = Brushes.Black; // Black text for options
            string watermarkText = "Join Us, Like, Share and Subscribe Now!";
            string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png";

            using (Bitmap slide = new Bitmap(1280, 720))
            using (Graphics graphics = Graphics.FromImage(slide))
            {
                // Background Color - Dark Blue for good contrast
                graphics.Clear(System.Drawing.Color.Black); // Dark background

                // Draw Question Rectangle with padding
                RectangleF questionRect = new RectangleF(100, 50, 1080, 150);

                // Draw Question Text (Wrapped inside the box)
                DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                // Draw Option Rectangles and Text
                int optionStartY = 250;
                int optionSpacing = 150;  // Increased vertical space between options
                string[] optionLabels = { "A:", "B:", "C:", "D:" };

                for (int i = 0; i < question.Options.Count; i++)
                {
                    int row = i / 2; // For 2 options per row
                    int col = i % 2;
                    int x = 100 + col * 550; // 550px width per option box
                    int y = optionStartY + row * optionSpacing;

                    // Option Box - Blue with padding
                    RectangleF optionRect = new RectangleF(x, y, 500, 100);
                    graphics.FillRectangle(new SolidBrush(System.Drawing.Color.CornflowerBlue), optionRect); // Medium blue
                    graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), x, y, 500, 100); // White border for contrast

                    // Option Text - Ensuring text stays within the box
                    string optionText = $"{optionLabels[i]} {question.Options[i]}";
                    float padding = 10;
                    RectangleF textRect = new RectangleF(x + padding, y + padding, 500 - 2 * padding, 100 - 2 * padding); // Padding inside box

                    // Draw the Option Text wrapped inside the rectangle
                    DrawWrappedTextslide(graphics, optionText, optionFont, optionBrush, textRect);
                }

                // Watermark Text - Light gray
                graphics.DrawString(watermarkText, new System.Drawing.Font("Arial-Italic", 24), Brushes.LightGray, new PointF(100, 650));

                // Add Logo
                if (File.Exists(logoPath))
                {
                    Image logo = Image.FromFile(logoPath);
                    graphics.DrawImage(logo, 1100, 600, 100, 100);
                }

                // Save the slide
                slide.Save(slidePath, ImageFormat.Png);
                Console.WriteLine($"Question slide saved: {slidePath}");
            }
        }

        public void GenerateAnswerSlide(QuizQuestion question, string slidePath)
        {
            System.Drawing.Font questionFont = new System.Drawing.Font("Arial-Bold", 34);  // Larger font for question
            System.Drawing.Font optionFont = new System.Drawing.Font("Arial", 22); // Slightly smaller font for options
            Brush textBrush = Brushes.White;  // White text for visibility
            Brush optionBrush = Brushes.Black; // Black text for options
            Brush correctAnswerBrush = Brushes.LightGreen; // Highlight correct answer
            string watermarkText = "Join Us, Like, Share and Subscribe Now!";
            string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png"; // Logo Path

            using (Bitmap slide = new Bitmap(1280, 720))
            using (Graphics graphics = Graphics.FromImage(slide))
            {
                // Background Color - Dark Blue for good contrast
                graphics.Clear(System.Drawing.Color.FromArgb(24, 27, 32)); // Dark background

                // Draw Question Rectangle with padding
                RectangleF questionRect = new RectangleF(100, 50, 1080, 150);

                // Draw Question Text (Wrapped inside the box)
                DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                // Draw Option Rectangles and Text
                int optionStartY = 250;
                int optionSpacing = 150;  // Increased vertical space between options
                string[] optionLabels = { "A:", "B:", "C:", "D:" };

                for (int i = 0; i < question.Options.Count; i++)
                {
                    int row = i / 2; // For 2 options per row
                    int col = i % 2;
                    int x = 100 + col * 550; // 550px width per option box
                    int y = optionStartY + row * optionSpacing;

                    // Determine background color for the option
                    Color optionColor = (i == question.CorrectAnswerIndex) ? Color.LightGreen : Color.CornflowerBlue;

                    // Option Box - Highlight correct answer
                    RectangleF optionRect = new RectangleF(x, y, 500, 100);
                    graphics.FillRectangle(new SolidBrush(optionColor), optionRect); // Correct answer is highlighted
                    graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), x, y, 500, 100); // White border for contrast

                    // Option Text - Ensuring text stays within the box
                    string optionText = $"{optionLabels[i]} {question.Options[i]}";
                    float padding = 10;
                    RectangleF textRect = new RectangleF(x + padding, y + padding, 500 - 2 * padding, 100 - 2 * padding); // Padding inside box

                    // Draw the Option Text wrapped inside the rectangle
                    if (i == question.CorrectAnswerIndex)
                    {
                        // Highlight the correct answer with larger font and different color
                        graphics.DrawString(optionText, new System.Drawing.Font("Arial-Bold", 24), Brushes.Black, textRect);
                    }
                    else
                    {
                        graphics.DrawString(optionText, optionFont, optionBrush, textRect);
                    }
                }

                // Watermark Text - Light gray
                graphics.DrawString(watermarkText, new System.Drawing.Font("Arial-Italic", 24), Brushes.LightGray, new PointF(100, 650));

                // Add Logo
                if (File.Exists(logoPath))
                {
                    Image logo = Image.FromFile(logoPath);
                    graphics.DrawImage(logo, 1100, 600, 100, 100);
                }

                // Save the slide
                slide.Save(slidePath, ImageFormat.Png);
                Console.WriteLine($"Answer slide saved: {slidePath}");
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

        public void GenerateVoiceoverWithPolly(string text, string outputFilePath)
        {
            string accessKey = AppSecrets.Get("AWS_ACCESS_KEY_ID");
            string secretKey = AppSecrets.Get("AWS_SECRET_ACCESS_KEY");
            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            using (var client = new AmazonPollyClient(credentials, Amazon.RegionEndpoint.USEast1))
            {
                var request = new SynthesizeSpeechRequest
                {
                    Text = text,
                    OutputFormat = OutputFormat.Mp3,
                    VoiceId = VoiceId.Matthew
                };

                using (var response = client.SynthesizeSpeechAsync(request).Result)
                using (var fileStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
                {
                    response.AudioStream.CopyTo(fileStream);
                }
                Console.WriteLine($"Voiceover saved at: {outputFilePath}");
            }
        }

        public void CombineAudioTracks(List<string> audioPaths, string outputPath)
        {
            string ffmpegPath = @"C:\\Users\\HIIII\\OneDrive\\Documents\\ffmpeg-2024-11-11-git-96d45c3b21-full_build\\bin\\ffmpeg.exe";
            string tempAudioListFile = Path.Combine(Path.GetTempPath(), "audioMergeList.txt");
            string tempFolder = Path.Combine(Path.GetTempPath(), "ReencodedAudio");

            Directory.CreateDirectory(tempFolder);

            List<string> reencodedFiles = new List<string>();

            // Step 1: Re-encode all MP3 files
            foreach (var audioPath in audioPaths)
            {
                string reencodedPath = Path.Combine(tempFolder, Path.GetFileName(audioPath));
                string reencodeCommand = $"-i \"{audioPath}\" -ar 44100 -ac 2 -b:a 128k \"{reencodedPath}\"";
                ExecuteFFmpeg(reencodeCommand);
                reencodedFiles.Add(reencodedPath);
            }

            // Step 2: Create a list file for FFmpeg concatenation
            using (var writer = new StreamWriter(tempAudioListFile))
            {
                foreach (var file in reencodedFiles)
                {
                    writer.WriteLine($"file '{file}'");
                }
            }

            // Step 3: Concatenate the re-encoded audio files
            string concatCommand = $"-f concat -safe 0 -i \"{tempAudioListFile}\" -c copy \"{outputPath}\"";
            ExecuteFFmpeg(concatCommand);

            // Cleanup temporary files
            //Directory.Delete(tempFolder, true);
            // File.Delete(tempAudioListFile);
        }

        public void CombineAudioFilesUsingFFmpeg(string audioListFile, string outputFilePath)
        {
            string ffmpegPath = @"C:\\Users\\HIIII\\OneDrive\\Documents\\ffmpeg-2024-11-11-git-96d45c3b21-full_build\\bin\\ffmpeg.exe";
            string command = $"-f concat -safe 0 -i \"{audioListFile}\" -c:a libmp3lame -y \"{outputFilePath}\"";

            ExecuteFFmpeg(command);
        }

        static void ExecuteFFmpeg(string arguments)
        {
            try
            {
                Process process = new Process();
                process.StartInfo.FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe"; // Ensure FFmpeg path is correct
                process.StartInfo.Arguments = arguments;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                process.OutputDataReceived += (sender, e) => Console.WriteLine(e.Data);
                process.ErrorDataReceived += (sender, e) => Console.WriteLine(e.Data);

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
               // process.WaitForExit();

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

        public void DrawWrappedText(Graphics graphics, string text, Font font, Brush brush, RectangleF rect)
        {
            // Set text alignment properties
            StringFormat stringFormat = new StringFormat
            {
                LineAlignment = StringAlignment.Near, // Align text to the top
                Alignment = StringAlignment.Near     // Align text to the left
            };

            // Break the text into lines that fit the maximum width of the rectangle
            List<string> lines = new List<string>();
            string[] words = text.Split(' ');

            StringBuilder currentLine = new StringBuilder();
            foreach (string word in words)
            {
                currentLine.Append(word + " ");
                if (graphics.MeasureString(currentLine.ToString(), font).Width > rect.Width)
                {
                    lines.Add(currentLine.ToString().Trim());
                    currentLine.Clear();
                    currentLine.Append(word + " ");
                }
            }
            if (currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString().Trim());
            }

            // Draw each line of text within the rectangle
            float lineHeight = font.GetHeight(graphics);
            float currentY = rect.Y;

            foreach (string line in lines)
            {
                graphics.DrawString(line, font, brush, new RectangleF(rect.X, currentY, rect.Width, lineHeight), stringFormat);
                currentY += lineHeight; // Move to the next line
            }
        }
    }
}
