using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Types.Enums;

namespace FindTelegramChannel
{


    class Program
    {
        // Replace the following values with your own API credentials
        private static readonly string ApiToken = "dee8edd1786dce728042a748ea29e956";
        private static readonly string AppUrl = "https://play.google.com/store/apps/details?id=com.cryptotalkies.ct";

        private static TelegramBotClient botClient;

        static async Task Main()
        {
           

            Console.WriteLine("All app URLs have been sent. Press any key to exit...");
            Console.ReadKey();
        }

        private static async Task SendAppUrlToChatAsync(long chatId)
        {
            var message = await botClient.SendTextMessageAsync(chatId, AppUrl);

            Console.WriteLine($"App URL sent to chat with ID {chatId}. Message ID: {message.MessageId}");
        }
    }


}
