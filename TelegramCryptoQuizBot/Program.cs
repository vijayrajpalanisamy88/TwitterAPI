using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Telegram.BotAPI;
using Telegram.BotAPI.AvailableMethods;
using Telegram.BotAPI.AvailableTypes;
using Telegram.BotAPI.GettingUpdates;
using static System.Net.WebRequestMethods;

namespace TelegramCryptoQuizBot
{
    public class MCQQuestion
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public string CorrectAnswer { get; set; }

    }
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Start!");

            var bot = new Telegram.BotAPI.TelegramBotClient("6844455889:AAG9ienaTlmrQ2ydDdh-ug2vZ-ElJUKrssU");
            bot.SetMyCommandsAsync(new[] { new BotCommand("quiz", "Crypto Talkies Quiz") }).Wait();
            var channelId = "-1001894589087";
            var channelId1 = "-1001838312956";
            var quizchannel = "-1001865391703";
            List<MCQQuestion> mcq = await GetNewsDataFromFirebase();

            //  var updates = await bot.GetUpdatesAsync();
            //while (true)
            //{
            //if (updates.Any())
            //{
            try
            {
                string[] quizstring = mcq[0].Options.ToArray();
                var options = quizstring;
                var poll = new SendPollArgs(quizchannel, mcq[0].Question, options)
                {
                    Type = "quiz",
                    CorrectOptionId = mcq[0].CorrectAnswerIndex
                };
                await bot.SendPollAsync(poll);
                //  updates = bot.GetUpdatesAsync(offset: updates.Max(u => u.UpdateId) + 1).Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            finally
            {
                // Close the bot after sending the poll
                //bot.Close();
            }
            //try
            //{
            //    string[] quizstring = mcq[0].Options.ToArray();
            //    var options = quizstring;
            //    var poll = new SendPollArgs(channelId1, mcq[0].Question, options)
            //    {
            //        Type = "quiz",
            //        CorrectOptionId = mcq[0].CorrectAnswerIndex
            //    };
            //    await bot.SendPollAsync(poll);
            //    //  updates = bot.GetUpdatesAsync(offset: updates.Max(u => u.UpdateId) + 1).Result;
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"An error occurred: {ex.Message}");
            //}
            //finally
            //{
            //    // Close the bot after sending the poll
            //    //bot.Close();
            //}
            //}
            //else
            //{
            //    updates = bot.GetUpdatesAsync().Result;
            //}
            //}
        }

        static async Task<List<MCQQuestion>> GetNewsDataFromFirebase()
        {
            var firebaseClient = new FirebaseClient("https://cryptotalkiesqabot-default-rtdb.firebaseio.com/");
            // Retrieve news data from Firebase
            var firebaseResponse = await firebaseClient
                .Child("mcq_questions")
                .OnceAsync<MCQQuestion>();
            // Convert FirebaseObject list to MCQQuestion list
            List<MCQQuestion> mcqQuestions = firebaseResponse.Select(item => item.Object).ToList();
            //mcqQuestions = mcqQuestions.Take(1).ToList();
            Random rand = new Random();
            int randomNumber = 0;
            for (int i = 0; i < 10; i++) // Generating 10 random numbers
            {
                randomNumber = rand.Next(21); // Generates random number between 0 and 20
              
            }

            mcqQuestions = mcqQuestions.GetRange(randomNumber, 1).ToList();
            
            
            return mcqQuestions;
        }
    }
}
