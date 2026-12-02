using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FirebaseHelper;
using Telegram.Bot;

namespace TelegramNewCoinListingBOT
{
    internal class Program
    {
        static async Task Main()
        {
            try
            {
                List<string> GetNewsTweet = await GetNewCoinListfromFirebaseAsync();
                TelegramBotClient botClient = new TelegramBotClient(AppSecrets.Get("TELEGRAM_BOT_TOKEN"));

                // Replace with the channel ID that you want to post to
                string channelName = "@CryptoTalkiesNewCoinListing_AI";

                for (int l = 0; l < GetNewsTweet.Count; l++)
                {
                    await botClient.SendMessage(channelName, GetNewsTweet[l]);

                }
            }
            catch (Exception)
            {

            }
            // Send a text message to the channel


        }

        private static async Task<List<string>> GetNewCoinListfromFirebaseAsync()
        {
            List<string> list = new List<string>();
            List<CoinListingClass> ar = new List<CoinListingClass>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinListingClass>)await fh.NewCoinListing();
            string TweetContent = "";
            var sb = new System.Text.StringBuilder();
            if (ar.Count > 0)
            {
                for (int j = 0; j < ar.Count; j++)
                {


                    string newCoinName = ar[j].ListingCoinName;
                    string exchangeName = ar[j].ListingExchangeName;
                    string content = ar[j].staticContent;
                    string tagexcname = exchangeName;
                    //string TweetContent = newCoinName + " 🪙  " + content + " " + exchangeName + " Exchange 🎉🎊. \n Get an instant listing notification in Crypto Talkies Mobile Application. Please visit profile for download link.".Replace("\n",Environment.NewLine);
                    TweetContent = "New Coin Listed : " + newCoinName.Replace("(", " (#").Replace(")", ")") + " " + content + exchangeName + " \n #CryptoTalkies #" + tagexcname.ToString().Replace(" ", "");
                    //TweetContent =  newCoinName.Replace("(", " (#").Replace(")", ")") + " " + content + exchangeName + " \n #" + tagexcname.ToString().Replace(" ", "");
                    list.Add(TweetContent);

                }
            }
            else
            {
                list.Add("");
            }


            return list;
        }
    }
}
