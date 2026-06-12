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
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Collections;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.YouTube.v3.Data;
using Google.Apis.YouTube.v3;
using System.Threading;
using OfficeOpenXml;
using Color = System.Drawing.Color;
using DocumentFormat.OpenXml.Drawing.Charts;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.Runtime;
using FFmpeg.AutoGen;



namespace YouTubeVideos
{
    // Define a model for individual quiz questions
    public class QuizQuestion
    {
        public string Question { get; set; }
        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public List<string> Options { get; set; }
    }

    // Define a model for the mcq_questions structure
    public class McqQuestions
    {
        public Dictionary<string, QuizQuestion> mcq_questions { get; set; }
    }

    internal class Program
    {

        FirebaseClient firebaseQA = new FirebaseClient("https://cryptotalkiesqabot-default-rtdb.firebaseio.com/");


        public async Task<string> GetAllQA()
        {
            // Asia/Kolkata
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

            string jsonQuiz = await vid.GetAllQA();


            if (jsonQuiz.ToString() != "[]")
            {
                // Get the Downloads folder path
                string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

                // Deserialize JSON to a List of QuizQuestion objects
                var quizQuestions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonQuiz);

                List<string> questionsList = new List<string>();
                foreach (var question in quizQuestions)
                {
                    questionsList.Add(question.Question);
                }

                List<string> audiolist = new List<string>();
                for (int i = 0; i < questionsList.Count; ++i)
                {
                    audiolist.Add(downloadsFolder + "\\output_chunk" + i + ".mp3");
                    vid.GenerateVoiceoverWithPolly(questionsList[i], downloadsFolder + "\\output_chunk" + i + ".mp3");
                }

                string[] audiostringArray = new string[audiolist.Count];
                for (int i = 0; i < audiolist.Count; i++)
                {
                    audiostringArray[i] = audiolist[i];
                }

                vid.CombineAudioFilesUsingFFmpeg1(audiostringArray, downloadsFolder + "\\audionews.mp3");



                await vid.GenerateQuizVideo(jsonQuiz);

                


                // Set the full path for output.mp4
                string outputFilePath = Path.Combine(downloadsFolder, "Crypto News.mp4");


                Console.WriteLine("YouTube Video Upload");
                string filePath = "C:\\Users\\HIIII\\source\\repos\\TwitterAPI\\YouTubeVideos\\bin\\Debug\\Crypto.xlsx";
                //                 string filePath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\bin\\Debug\\Crypto.xlsx";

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

                string title = string.Empty;
                string description = string.Empty;
                string tags = string.Empty;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                // Load the Excel file
                FileInfo fileInfo = new FileInfo(filePath);

                using (ExcelPackage package = new ExcelPackage(fileInfo))
                {


                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // Assuming the first sheet
                    if (worksheet != null)
                    {
                        // Read the first row (Row 1)
                        title = worksheet.Cells[1, 1].Text;       // Column A
                        description = worksheet.Cells[1, 2].Text; // Column B
                        tags = worksheet.Cells[1, 3].Text;        // Column C

                        Console.WriteLine("Title: " + title);
                        Console.WriteLine("Description: " + description);
                        Console.WriteLine("Tags: " + tags);

                        // Delete the first row
                        worksheet.DeleteRow(1);

                        // Save the changes
                        package.Save();
                        Console.WriteLine("First row deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No worksheet found in the file.");
                    }
                }
                // Create the YouTube service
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
                    VoiceId = VoiceId.Salli,
                     Engine = Engine.Neural ,
                     LanguageCode = LanguageCode.EnUS
                     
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

        public void CombineAudioFilesUsingFFmpeg1(string[] inputFiles, string outputFile)
        {
            // Step 1: Create a temporary text file that lists all the input files
            string tempFileList = Path.Combine(Path.GetTempPath(), "inputFiles.txt");
            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string clockSound = Path.Combine(downloadsFolder, "clockticking.mp3");
            string correctAnswerSound = Path.Combine(downloadsFolder, "correct1.mp3");

            using (var writer = new StreamWriter(tempFileList,false))
            {
                foreach (var file in inputFiles)
                {
                    writer.WriteLine($"file '{file}'");
                    writer.WriteLine($"file '{clockSound}'");
                    writer.WriteLine($"file '{correctAnswerSound}'");
                }
            }

            // Step 2: Re-encode all files for uniform metadata
            string tempFolder = Path.Combine(Path.GetTempPath(), "ReencodedAudio");
            Directory.CreateDirectory(tempFolder);

            List<string> reencodedFiles = new List<string>();
            foreach (var file in inputFiles)
            {
                string reencodedFile = Path.Combine(tempFolder, Path.GetFileName(file));
                string reencodeCommand = $"-i \"{file}\" -ar 44100 -ac 2 -b:a 128k -write_xing 0 \"{reencodedFile}\"";
                ExecuteFFmpeg(reencodeCommand);
                reencodedFiles.Add(reencodedFile);
            }

            // Step 3: Update the list file for re-encoded files
            using (var writer = new StreamWriter(tempFileList, false))
            {
                
                foreach (var file in reencodedFiles)
                {
                    writer.WriteLine($"file '{file}'");
                    writer.WriteLine($"file '{clockSound}'");
                    writer.WriteLine($"file '{correctAnswerSound}'");
                }
            }

            // Step 4: Concatenate the audio files
            string concatCommand = $"-f concat -safe 0 -i \"{tempFileList}\" -c:a libmp3lame -b:a 192k \"{outputFile}\"";
            ExecuteFFmpeg(concatCommand);

            // Cleanup
            Directory.Delete(tempFolder, true);
           // File.Delete(tempFileList);
        }


        //public void CombineAudioFilesUsingFFmpeg1(string[] inputFiles, string outputFile)
        //{
        //    // Step 1: Create a temporary text file that lists all the input files
        //    string tempFileList = Path.Combine(Path.GetTempPath(), "inputFiles.txt");
        //    string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");


        //    string clocksounr = Path.Combine(downloadsFolder, "clockticking.mp3");
        //    string correct = Path.Combine(downloadsFolder, "correctanswer.mp3");

        //    using (var writer = new StreamWriter(tempFileList))
        //    {
        //        foreach (var file in inputFiles)
        //        {
        //            writer.WriteLine($"file '{file}'");
        //            writer.WriteLine($"file '{clocksounr}'");
        //            writer.WriteLine($"file '{correct}'");
        //        }
        //    }

        //    // Step 2: Use the text file for FFmpeg's concat input
        //    string command = $"-f concat -safe 0 -i \"{tempFileList}\" -c:a libmp3lame -ab 192k \"{outputFile}\"";

        //    // Step 3: Set up the FFmpeg process

        //    Process process = new Process();
        //    process.StartInfo.FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe"; // Path to FFmpeg
        //    process.StartInfo.Arguments = command;
        //    process.StartInfo.UseShellExecute = false;
        //    process.StartInfo.RedirectStandardOutput = true;
        //    process.StartInfo.RedirectStandardError = true;

        //    process.OutputDataReceived += (sender, e) => { if (!string.IsNullOrEmpty(e.Data)) Console.WriteLine($"FFmpeg Output: {e.Data}"); };
        //    process.ErrorDataReceived += (sender, e) => { if (!string.IsNullOrEmpty(e.Data)) Console.WriteLine($"FFmpeg Error: {e.Data}"); };

        //    process.Start();
        //    process.BeginOutputReadLine();
        //    process.BeginErrorReadLine();
        //    process.WaitForExit();

        //    if (process.ExitCode != 0)
        //    {
        //        Console.WriteLine("FFmpeg process failed.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Video assembled successfully.");
        //    }

        //    // Step 5: Clean up the temporary text file
        //    File.Delete(tempFileList);

        //}




        //static async Task<string> EnhanceDescriptionContent( string json)
        //{
        //    using (var httpClient = new HttpClient())
        //    {
        //        try
        //        {
        //            var apiKey = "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";
        //            var apiUrl = "https://api.openai.com/v1/completions";

        //            var requestData = new
        //            {
        //                prompt = "I want you to share previous formate like before you shared for all 20 questions with small explanation dont show the correct answers  " + json,
        //                temperature = 0.7,
        //                max_tokens = 1000,
        //                model = "gpt-4"
        //            };

        //            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
        //            var jsonRequest = System.Text.Json.JsonSerializer.Serialize(requestData);
        //            var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

        //            var response = await httpClient.PostAsync(apiUrl, httpContent);
        //            response.EnsureSuccessStatusCode();

        //            var jsonResponse = await response.Content.ReadAsStringAsync();
        //            dynamic responseData = System.Text.Json.JsonSerializer.Deserialize<dynamic>(jsonResponse);

        //            JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
        //            JsonElement root = jsonDocument.RootElement;

        //            string generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();
        //            //  generatedText = generatedText.Replace("\"", "");
        //            //generatedText = generatedText.Replace("\n", "");
        //            // Extract and return the generated text from the response
        //            return generatedText;
        //        }
        //        catch (HttpRequestException ex)
        //        {
        //            Console.WriteLine($"HTTP Request Exception: {ex.Message}");
        //            throw;
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Error: {ex.Message}");
        //            throw;
        //        }
        //    }
        //}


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
                        max_tokens = 1000 // Increased limit to handle long responses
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


        public static async Task<string> EnhanceContentImage()
        {
            string imageURL = string.Empty;

            try
            {
                var apiKey = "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"; // Your OpenAI API Key
                string apiUrl = "https://api.openai.com/v1/images/generations"; // OpenAI API endpoint

                // Request body formatted using string interpolation
                // Request payload
                string requestBody = @"{
                            ""model"": ""dall-e-3"",
                            ""quality"":""hd"",
                              ""prompt"": ""Think you are pro designer and share me the youtube thumbnail image based on the today trending crypto news happened add more trending crypto images dont enter any text image should be like youtube thumbnail format"",
                            ""n"": 1,
                            ""size"": ""1024x1024"" 
               
                        }";


                using (var httpClient = new HttpClient())
                {
                    // Set OpenAI API Key in request headers
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                    //httpClient.Timeout = TimeSpan.FromSeconds(30); // Set timeout to 30 seconds

                    // Create StringContent for the request body with correct encoding and media type
                    var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                    // Send POST request to OpenAI API
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    // Handle response
                    if (response.IsSuccessStatusCode)
                    {
                        // Read response content as string
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // Parse the JSON response to get the generated image URL
                        using (var jsonDoc = JsonDocument.Parse(responseBody))
                        {
                            JsonElement root = jsonDoc.RootElement;

                            // Check if the "data" array is present and parse the URL from the first item
                            if (root.TryGetProperty("data", out JsonElement dataElement) && dataElement.ValueKind == JsonValueKind.Array && dataElement.GetArrayLength() > 0)
                            {
                                JsonElement firstObject = dataElement[0];

                                // Extract the URL of the generated image
                                if (firstObject.TryGetProperty("url", out JsonElement urlElement) && urlElement.ValueKind == JsonValueKind.String)
                                {
                                    imageURL = urlElement.GetString();
                                    Console.WriteLine("Generated Image URL: " + imageURL);
                                }
                                else
                                {
                                    Console.WriteLine("URL property not found or not a string.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Data array is missing or not properly formatted.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return imageURL;
        }

        public static async Task<string> EnhanceContentEndCardImage()
        {
            string imageURL = string.Empty;

            try
            {
                var apiKey = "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"; // Your OpenAI API Key
                string apiUrl = "https://api.openai.com/v1/images/generations"; // OpenAI API endpoint

                // Request body formatted using string interpolation
                // Request payload
                string requestBody = @"{
            ""model"": ""dall-e-3"",
            ""quality"":""hd"",
              ""prompt"": ""Create a Quiz YouTube video end card design for a crypto quiz channel. "",
            ""n"": 1,
            ""size"": ""1024x1024"" ,
""style"": ""natural""
        }";

                using (var httpClient = new HttpClient())
                {
                    // Set OpenAI API Key in request headers
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                    //httpClient.Timeout = TimeSpan.FromSeconds(30); // Set timeout to 30 seconds

                    // Create StringContent for the request body with correct encoding and media type
                    var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                    // Send POST request to OpenAI API
                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, content);

                    // Handle response
                    if (response.IsSuccessStatusCode)
                    {
                        // Read response content as string
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // Parse the JSON response to get the generated image URL
                        using (var jsonDoc = JsonDocument.Parse(responseBody))
                        {
                            JsonElement root = jsonDoc.RootElement;

                            // Check if the "data" array is present and parse the URL from the first item
                            if (root.TryGetProperty("data", out JsonElement dataElement) && dataElement.ValueKind == JsonValueKind.Array && dataElement.GetArrayLength() > 0)
                            {
                                JsonElement firstObject = dataElement[0];

                                // Extract the URL of the generated image
                                if (firstObject.TryGetProperty("url", out JsonElement urlElement) && urlElement.ValueKind == JsonValueKind.String)
                                {
                                    imageURL = urlElement.GetString();
                                    Console.WriteLine("Generated Image URL: " + imageURL);
                                }
                                else
                                {
                                    Console.WriteLine("URL property not found or not a string.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Data array is missing or not properly formatted.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP Request Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return imageURL;
        }

        public async Task GenerateQuizVideo(string jsonData)
        {
            // Load JSON data

            List<QuizQuestion> questions = new List<QuizQuestion>();

            // Check if JSON is an array or an object
            if (jsonData.TrimStart().StartsWith("["))
            {
                // JSON is an array
                questions = JsonConvert.DeserializeObject<List<QuizQuestion>>(jsonData);
            }
            else
            {
                // JSON is an object with "mcq_questions" as a dictionary
                McqQuestions mcqQuestions = JsonConvert.DeserializeObject<McqQuestions>(jsonData);
                if (mcqQuestions != null && mcqQuestions.mcq_questions != null)
                {
                    questions = new List<QuizQuestion>(mcqQuestions.mcq_questions.Values);
                }
            }
            //Step 2: Generate Thumbnail
            //
            // Joining all strings into one
            string result = string.Join(Environment.NewLine, questions.Select(q =>
                $"{q.Question}"));


            // string EndcardPath = await EnhanceContentEndCardImage();

            GenerateStyledSlides(questions);
            // Step 3: Gen\erate slide images
            //GenerateSlideImages(questions);

            // Step 2: Combine images into a video
            CreateVideoFromSlides(questions.Count);

        }

        //void GenerateSlideImages(List<QuizQuestion> questions)
        //{
        //    int slideIndex = 1;
        //    System.Drawing.Font font = new System.Drawing.Font("Arial-Bold", 32); // Define the font
        //    Brush brushWhite = Brushes.White; // Brush for white text
        //    Brush brushGreen = Brushes.Yellow; // Brush for green text (for the correct answer)
        //    string watermarkText = "Join Us, Like, Share and Subscribe Now!";
        //    string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png"; // Provide the path
        //    //string logoPath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\bin\\Debug\\CTLogo.png"; // Provide the path

        //    //string logoPath = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos\\CTLogo.png"; // Provide the path
        //    Brush brushGray = new SolidBrush(System.Drawing.Color.LightGray);
        //    int maxWidth = 1000;

        //    float originalFontSize = 52;
        //    float newFontSize = originalFontSize - 30;
        //    System.Drawing.Font newFont = new System.Drawing.Font("Arial-Bold", newFontSize);

        //    foreach (var question in questions)
        //    {
        //        // First slide: Show Question + Options (without the correct answer)
        //        Bitmap questionSlide = new Bitmap(1280, 720);
        //        using (Graphics graphics = Graphics.FromImage(questionSlide))
        //        {
        //            graphics.Clear(System.Drawing.Color.Black);

        //            // Draw question text
        //            int currentY = 100; // Starting Y-coordinate
        //            DrawWrappedText(graphics, question.Question, font, brushWhite, 100, currentY, maxWidth);

        //            // Add space between question and options
        //            currentY += 150; // Adjust this for desired spacing

        //            // Draw options
        //            for (int j = 0; j < question.Options.Count; j++)
        //            {
        //                graphics.DrawString($"{j + 1}. {question.Options[j]}", font, brushWhite, new PointF(100, currentY));
        //                currentY += 50; // Space between each option
        //            }

        //            // Add watermark text
        //            graphics.DrawString(watermarkText, newFont, brushGray, new PointF(100, 650));

        //            // Add logo
        //            if (File.Exists(logoPath))
        //            {
        //                Image logo = Image.FromFile(logoPath);
        //                graphics.DrawImage(logo, 1160, 20, 100, 100); // Top-right corner
        //            }
        //        }
        //        questionSlide.Save($"slide_{slideIndex++}.png");

        //        // Second slide: Show Question + Options + Correct Answer Below
        //        Bitmap answerSlide = new Bitmap(1280, 720);
        //        using (Graphics graphics = Graphics.FromImage(answerSlide))
        //        {
        //            graphics.Clear(System.Drawing.Color.Black);

        //            // Draw question text
        //            int currentY = 100; // Reset Y-coordinate
        //            DrawWrappedText(graphics, question.Question, font, brushWhite, 100, currentY, maxWidth);

        //            // Add space between question and options
        //            currentY += 150; // Adjust for spacing

        //            // Draw options
        //            for (int j = 0; j < question.Options.Count; j++)
        //            {
        //                graphics.DrawString($"{j + 1}. {question.Options[j]}", font, brushWhite, new PointF(100, currentY));
        //                currentY += 50; // Space between each option
        //            }

        //            // Add space between options and correct answer
        //            currentY += 50; // Space before the answer

        //            // Draw correct answer
        //            graphics.DrawString($"Answer: {question.Options[question.CorrectAnswerIndex]}", font, brushGreen, new PointF(100, currentY));

        //            // Add watermark text
        //            graphics.DrawString(watermarkText, newFont, brushGray, new PointF(100, 650));

        //            // Add logo
        //            if (File.Exists(logoPath))
        //            {
        //                Image logo = Image.FromFile(logoPath);
        //                graphics.DrawImage(logo, 1160, 20, 100, 100); // Top-right corner
        //            }
        //        }
        //        answerSlide.Save($"slide_{slideIndex++}.png");
        //    }
        //}

        void GenerateSlideImages(List<QuizQuestion> questions)
        {
            int slideIndex = 1;
            System.Drawing.Font font = new System.Drawing.Font("Arial-Bold", 32); // Define the font
            Brush brushWhite = Brushes.White; // Brush for white text
            Brush brushGreen = Brushes.Yellow; // Brush for the correct answer
            string watermarkText = "Join Us, Like, Share and Subscribe Now!";
            string logoPath = "C:\\Users\\HIIII\\OneDrive\\Desktop\\CTLogo.png"; // Provide the path
            //string logoPath = "C:\\Users\\Administrator\\Downloads\\CTLogo.png";
            Brush brushGray = new SolidBrush(System.Drawing.Color.LightGray);
            int maxWidth = 1000;

            float originalFontSize = 52;
            float newFontSize = originalFontSize - 30;
            System.Drawing.Font newFont = new System.Drawing.Font("Arial-Bold", newFontSize);

            foreach (var question in questions)
            {
                // First slide: Show Question + Options (without the correct answer)
                Bitmap questionSlide = new Bitmap(1280, 720);
                using (Graphics graphics = Graphics.FromImage(questionSlide))
                {
                    graphics.Clear(System.Drawing.Color.Black);

                    // Draw question text
                    int currentY = 100; // Starting Y-coordinate
                    DrawWrappedText(graphics, question.Question, font, brushWhite, 100, currentY, maxWidth);

                    // Add space between question and options
                    currentY += 150; // Adjust this for desired spacing

                    // Dynamically adjust spacing for options
                    int optionSpacing = 720 / (question.Options.Count + 4); // Divide available space dynamically
                    for (int j = 0; j < question.Options.Count; j++)
                    {
                        graphics.DrawString($"{j + 1}. {question.Options[j]}", font, brushWhite, new PointF(100, currentY));
                        currentY += optionSpacing; // Adjust space dynamically
                    }

                    // Add watermark text
                    graphics.DrawString(watermarkText, newFont, brushGray, new PointF(100, 650));

                    // Add logo
                    if (File.Exists(logoPath))
                    {
                        Image logo = Image.FromFile(logoPath);
                        graphics.DrawImage(logo, 1160, 20, 100, 100); // Top-right corner
                    }
                }
                questionSlide.Save($"slide_{slideIndex++}.png");

                // Second slide: Show Question + Options + Correct Answer Below
                Bitmap answerSlide = new Bitmap(1280, 720);
                using (Graphics graphics = Graphics.FromImage(answerSlide))
                {
                    graphics.Clear(System.Drawing.Color.Black);

                    // Draw question text
                    int currentY = 100; // Reset Y-coordinate
                    DrawWrappedText(graphics, question.Question, font, brushWhite, 100, currentY, maxWidth);

                    // Add space between question and options
                    currentY += 150;

                    // Dynamically adjust spacing for options
                    for (int j = 0; j < question.Options.Count; j++)
                    {
                        graphics.DrawString($"{j + 1}. {question.Options[j]}", font, brushWhite, new PointF(100, currentY));
                        currentY += 100;
                    }

                    // Add space between options and correct answer
                    currentY += 50; // Space before the answer

                    // Draw correct answer
                    graphics.DrawString($"Answer: {question.Options[question.CorrectAnswerIndex]}", font, brushGreen, new PointF(100, currentY));

                    // Add watermark text
                    graphics.DrawString(watermarkText, newFont, brushGray, new PointF(100, 650));

                    // Add logo
                    if (File.Exists(logoPath))
                    {
                        Image logo = Image.FromFile(logoPath);
                        graphics.DrawImage(logo, 1160, 20, 100, 100); // Top-right corner
                    }
                }
                answerSlide.Save($"slide_{slideIndex++}.png");



            }
        }

        void GenerateStyledSlides(List<QuizQuestion> questions)
        {
            int slideIndex = 1;
            System.Drawing.Font questionFont = new System.Drawing.Font("Arial-Bold", 34);  // Larger font for question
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
                    graphics.Clear(System.Drawing.Color.Black); // Dark background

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
                slide.Save($"slide_{slideIndex++}.png");


                // Second slide: Show Question + Options + Correct Answer Below
                // Second slide: Question with options and the correct answer highlighted
                Bitmap slide2 = new Bitmap(1280, 720);
                using (Graphics graphics = Graphics.FromImage(slide2))
                {
                    // Background Color - Dark Blue for good contrast
                    graphics.Clear(System.Drawing.Color.FromArgb(24, 27, 32)); // Dark background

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
                slide2.Save($"slide_{slideIndex++}.png");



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
        void CreateVideoFromSlides(int slideCount)
        {
            // Get the Downloads folder path
            string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            //string dfolder = "C:\\Users\\Administrator\\Desktop\\Crypto Talkies\\Crypto Talkies Automated Jobs\\Youtube Videos";
            // Set the full path for audio.mp3
            //string audioFilePath = Path.Combine(downloadsFolder, "Quiz.mp3");
            string audioFilePath = Path.Combine(downloadsFolder, "audionews.mp3");


            // Set the full path for output.mp4
            string outputFilePath = Path.Combine(downloadsFolder, "Crypto News.mp4");

            string outroVideoPath = Path.Combine(downloadsFolder, "outro.mp4");
            string tempSlideshowPath = Path.Combine(downloadsFolder, "temp_slideshow.mp4"); // Temporary slideshow video


            //// FFmpeg command to create a video
            //string ffmpegArgs = $"-framerate 1/8 -i slide_%d.png -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputFilePath}\"";
            // string ffmpegArgs = $"-framerate 1/8 -i slide_%d.png -i \"{audioFilePath}\" -c:v libx264 -r 60 -pix_fmt yuv420p -shortest \"{outputFilePath}\"";
            //string ffmpegArgs = $"-framerate 1/8 -i slide_%d.png -stream_loop -1 -i \"{audioFilePath}\" -c:v libx264 -r 30 -pix_fmt  yuv420p -shortest \"{outputFilePath}\"";

            //string ffmpegArgs = $"-framerate 1/8 -i slide_%d.png -stream_loop -1 -i \"{audioFilePath}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{outputFilePath}\"";

            string ffmpegArgs = $"-framerate 1/7.5 -i slide_%d.png -stream_loop -1 -i \"{audioFilePath}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest temp_slideshow.mp4 && " +
                    $"ffmpeg -i temp_slideshow.mp4 -i \"{outroVideoPath}\" -filter_complex \"[0:v:0][0:a:0][1:v:0][1:a:0]concat=n=2:v=1:a=1[outv][outa]\" -map \"[outv]\" -map \"[outa]\" \"{outputFilePath}\"";

            // Generate the slideshow video
            string slideshowArgs = $"-framerate 1/7.5 -i slide_%d.png -stream_loop -1 -i \"{audioFilePath}\" -s 1920x1080 -c:v libx264 -r 30 -pix_fmt yuv420p -shortest \"{tempSlideshowPath}\"";
            ExecuteFFmpeg(slideshowArgs);
            

            // Append the outro video to the slideshow
            string mergeArgs = $"-i \"{tempSlideshowPath}\" -i \"{outroVideoPath}\" -filter_complex \"[0:v:0][0:a:0][1:v:0][1:a:0]concat=n=2:v=1:a=1[outv][outa]\" -map \"[outv]\" -map \"[outa]\" \"{outputFilePath}\"";
            ExecuteFFmpeg(mergeArgs);

            
            File.Delete(tempSlideshowPath);
            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe", // Ensure FFmpeg path is correct
               //FileName = @"C:\ffmpeg\bin\ffmpeg.exe", // Ensure FFmpeg path is correct
                Arguments = ffmpegArgs,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // Step 4: Execute FFmpeg
            using (var process = Process.Start(processStartInfo))
            {
                process.WaitForExit();

                // Optionally, you can capture the output for debugging
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                // Output for debugging
                Console.WriteLine(output);
                Console.WriteLine(error);
            }



        }

        // Helper function to wrap text based on the maximum width
        private void DrawWrappedText(Graphics graphics, string text, System.Drawing.Font font, Brush brush, float x, float y, int maxWidth)
        {
            // Create a string format for text wrapping
            StringFormat stringFormat = new StringFormat
            {
                LineAlignment = StringAlignment.Near, // Align the text to the top
                Alignment = StringAlignment.Near       // Align the text to the left
            };

            // Break the text into lines that fit the maxWidth
            List<string> lines = new List<string>();
            string[] words = text.Split(' ');

            StringBuilder currentLine = new StringBuilder();
            foreach (string word in words)
            {
                currentLine.Append(word + " ");
                if (graphics.MeasureString(currentLine.ToString(), font).Width > maxWidth)
                {
                    lines.Add(currentLine.ToString().Trim());
                    currentLine.Clear();
                    //currentLine.Append(word + " ");
                }
            }
            if (currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString().Trim());
            }

            // Draw each line of text
            float lineHeight = font.GetHeight(graphics);
            float currentY = y;
            foreach (string line in lines)
            {
                graphics.DrawString(line, font, brush, new PointF(x, currentY), stringFormat);
                currentY += lineHeight;
            }
        }

        static void ExecuteFFmpeg(string arguments)
        {
            try
            {
                Process process = new Process();
                process.StartInfo.FileName = @"C:\Users\HIIII\OneDrive\Documents\ffmpeg-2024-11-11-git-96d45c3b21-full_build\bin\ffmpeg.exe"; // Ensure FFmpeg path is correct
                //process.StartInfo.FileName = @"C:\ffmpeg\bin\ffmpeg.exe";
                process.StartInfo.Arguments = arguments;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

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
    }
}
