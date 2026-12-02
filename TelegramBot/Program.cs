using Telegram.Bot;

namespace TelegramBot
{
    internal class Program
    {


        static async System.Threading.Tasks.Task Main(string[] args)
        {
            string botToken = AppSecrets.Get("TELEGRAM_BOT_TOKEN");
            long chatId = 1001894589087;
            string message = "Hello, world!";

            var botClient = new TelegramBotClient(botToken);
            await botClient.SendMessage(chatId, message);
        }
    }
}
