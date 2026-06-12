using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.Runtime;
using Firebase.Database;
using Newtonsoft.Json;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.YouTube.v3.Data;
using Google.Apis.YouTube.v3;
using OfficeOpenXml;
using System.Threading;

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

            string title = await EnhanceTweetContent(jsonQuiz);
            if (jsonQuiz.ToString() != "[]")
            {
                // Deserialize JSON to a List of QuizQuestion objects
                var quizQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonQuiz);

                // Generate slides and audio files
                vid.GenerateStyledSlides(quizQuestions);

                // Combine slides and audio into a video
                await vid.GenerateQuizVideo(jsonQuiz);

                string filePath = "C:\\Users\\HIIII\\source\\repos\\TwitterAPI\\YouTubeVideos\\bin\\Debug\\Crypto.xlsx";
                //string filePath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\bin\\Debug\\Crypto.xlsx";
                string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");


                // Set the full path for output.mp4
                string outputFilePath = Path.Combine(downloadsFolder, "CryptoQuiz.mp4");


                Console.WriteLine("YouTube Video Upload");

                // Authenticate using OAuth 2.0
                UserCredential credential;
                using (var stream = new FileStream("client_secret.json", FileMode.Open, FileAccess.Read))
                {
                    credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.Load(stream).Secrets,
                        new[] { YouTubeService.Scope.YoutubeUpload },
                        "user",
                        CancellationToken.None
                    );
                }

                //string filePath = "C:\\Users\\HIIII\\source\\repos\\TwitterAPI\\YouTubeVideos\\bin\\Debug\\Crypto.xlsx";
                ////string filePath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\bin\\Debug\\Crypto.xlsx";

                
        
                var youtubeService = new YouTubeService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "YoutubeQuizVideo"
                });

                // Specify the video file path
                string videoFilePath = outputFilePath;
                string inp = jsonQuiz;
                
                string descript = await EnhanceDescriptionContent(jsonQuiz);

                // Create a video object
                var video = new Video
                {
                    Snippet = new VideoSnippet
                    {
                        Title = title,
                        Description = descript,
                        DefaultAudioLanguage = "en",
                        DefaultLanguage = "en",
                        Tags = new string[] { "CryptoNews", "Bitcoin", "DailyCryptoNews", "Altcoins", "BTC", "BitcoinNews", "BTCNews", "Bitcoin Price", "BTC Price", "Bitcoin News Today", "Bitcoin Today", "BTC News Today", "Bitcoin Price Today", "Cryptocurrency", "Crypto World", "Crypto Predictions Today", "Ethereum", "Bitcoin Price Prediction", "Bitcoin Crash", "Bitcoin Bull Run", "BitcoinPrediction", "BitcoinAnalysis", "BitcoinExpert", "Bitcoin ETF News", "BTCETF", "Bitcoin Prediction Today", "crypto talkies" },
                        CategoryId = "27" // Category ID for "People & Blogs"
                    },
                    Status = new VideoStatus
                    {
                        PrivacyStatus = "private" // Options: "public", "private", "unlisted"
                    }
                };

                // Upload the video
                using (var fileStream = new FileStream(videoFilePath, FileMode.Open))
                {
                    var videosInsertRequest = youtubeService.Videos.Insert(video, "snippet,status", fileStream, "video/*");

                    // Event handler for progress updates
                    videosInsertRequest.ProgressChanged += (progress) =>
                    {
                        Console.WriteLine($"Upload progress: {progress.Status} - {progress.BytesSent} bytes sent");
                    };

                    // Event handler for upload completion
                    videosInsertRequest.ResponseReceived += (uploadedVideo) =>
                    {
                        Console.WriteLine($"Video ID: {uploadedVideo.Id} uploaded successfully!");
                    };

                    await videosInsertRequest.UploadAsync();

                }
                // File.Delete(outputFilePath);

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
                    new { role = "user", content = "I want you to share the format for YouTube descriptions for all 20 crypto quiz questions must, along with a small explanation for each with two top crypto trending hashtags. " + json }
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
                        prompt = "I want you to create the youtube title name take top google youtube ranking keywords for crypto channel based on the given text along with top crypto keywords involved in the content with shocking emotions for quiz video and title should be within 90 characters with emojis\n  " + tweetContent,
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
            string command = $"-i \"{audioFilePath}\"";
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

        public static string ExecuteFFmpegWithOutput(string arguments)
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

            process.Start();
            string output = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return output;
        }

        void GenerateStyledSlides(List<QuizQuestion> questions)
        {
            int slideIndex = 1;
            System.Drawing.Font questionFont = new System.Drawing.Font("Arial Rounded MT Bold", 34);  // Larger font for question
            System.Drawing.Font optionFont = new System.Drawing.Font("Arial", 22); // Slightly smaller font for options
            Brush textBrush = Brushes.White;  // White text for visibility
            Brush optionBrush = Brushes.Black; // Black text for options (or yellow if you prefer contrast)
            string watermarkText = "Join Us, Like, Share and Subscribe Now!";
            string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png";
            //string logoPath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\bin\\Debug\\CTLogo.png"; // Provide the path

            foreach (var question in questions)
            {
                Bitmap slide = new Bitmap(1280, 720);
                using (Graphics graphics = Graphics.FromImage(slide))
                {
                    // Background Color - Dark Blue for good contrast
                    /* graphics.Clear(System.Drawing.Color.Black);*/ // Dark background

                    using (LinearGradientBrush brush = new LinearGradientBrush(
      new Rectangle(0, 0, slide.Width, slide.Height),
      Color.FromArgb(0, 123, 255), // Bright Blue
      Color.FromArgb(10, 45, 100), // Dark Blue
      45)) // Angle of the gradient
                    {
                        graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);
                    }

                    // Draw Question Rectangle with padding
                    RectangleF questionRect = new RectangleF(100, 50, 1080, 150);
                    // graphics.FillRectangle(new SolidBrush(System.Drawing.Color.Black), questionRect); // Darker blue
                    // graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), 100, 50, 1080, 150);

                    // Draw Question Text (Wrapped inside the box)
                    DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                    // Draw Option Rectangles and Text
                    // Draw Option Rectangles and Text
                    int optionStartY = 250;
                    int optionSpacing = 150;  // Increased vertical space between options
                    string[] optionLabels = { "A:", "B:", "C:", "D:" };
                    if (question.Options.Count < 5)
                    {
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
                    }
                }

                slide.Save(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"slide_{slideIndex++}.png"));


                // Second slide: Show Question + Options + Correct Answer Below
                // Second slide: Question with options and the correct answer highlighted
                Bitmap slide2 = new Bitmap(1280, 720);
                using (Graphics graphics = Graphics.FromImage(slide2))
                {
                    // Background Color - Dark Blue for good contrast
                    /* graphics.Clear(System.Drawing.Color.FromArgb(24, 27, 32));*/ // Dark background

                    using (LinearGradientBrush brush = new LinearGradientBrush(
      new Rectangle(0, 0, slide.Width, slide.Height),
      Color.FromArgb(0, 123, 255), // Bright Blue
      Color.FromArgb(10, 45, 100), // Dark Blue
      45)) // Angle of the gradient
                    {
                        graphics.FillRectangle(brush, 0, 0, slide.Width, slide.Height);
                    }

                    // Draw Question Rectangle with padding
                    RectangleF questionRect = new RectangleF(100, 50, 1080, 150);
                    // graphics.FillRectangle(new SolidBrush(System.Drawing.Color.FromArgb(46, 70, 88)), questionRect); // Darker blue
                    //graphics.DrawRectangle(new Pen(System.Drawing.Color.White, 3), 100, 50, 1080, 150);

                    // Draw Question Text (Wrapped inside the box)
                    DrawWrappedTextslide(graphics, question.Question, questionFont, textBrush, questionRect);

                    // Draw Option Rectangles and Text
                    int optionStartY = 250;
                    int optionSpacing = 150;  // Increased vertical space between options
                    string[] optionLabels = { "A:", "B:", "C:", "D:" };
                    if (question.Options.Count < 5)
                    {
                        for (int i = 0; i < question.Options.Count; i++)
                        {
                            int row = i / 2; // For 2 options per row
                            int col = i % 2;
                            int x = 100 + col * 550; // 550px width per option box
                            int y = optionStartY + row * optionSpacing;

                            // Determine background color for the option
                            Color optionColor;
                            if (question.CorrectAnswerIndex == i)  // Check if this option is the correct answer
                            {
                                optionColor = Color.LightGreen;  // Correct answer color (light green)
                            }
                            else
                            {
                                //optionColor = Color.FromArgb(68, 108, 141);  // Default blue for other options
                                optionColor = Color.CornflowerBlue;  // Default blue for other options
                            }

                            // Option Box - Blue with padding
                            RectangleF optionRect = new RectangleF(x, y, 500, 100);
                            graphics.FillRectangle(new SolidBrush(optionColor), optionRect); // Fill with the appropriate color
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
