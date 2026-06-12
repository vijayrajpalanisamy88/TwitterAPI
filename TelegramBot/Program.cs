using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.BotAPI.AvailableMethods;
using Telegram.BotAPI;
using Telegram.BotAPI.GettingUpdates;
using System.Web.Http;
using Telegram.Bot;

namespace TelegramBot
{
    internal class Program
    {


        static async System.Threading.Tasks.Task Main(string[] args)
        {
            string botToken = "5436218821:AAH2l6lOSUjuUfsB70gmN5aEUemLLiOk-tU";
            long chatId = 1001894589087;
            string message = "Hello, world!";

            var botClient = new TelegramBotClient(botToken);
            await botClient.SendTextMessageAsync(chatId, message);
        }
    }
}
