using FirebaseHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;

namespace TelegramNewCoinListingBOT
{
    internal class Program
    {
        static async Task Main()
        {
            try
            {
                List<string> GetNewsTweet = GetNewCoinListfromFirebaseAsync();
                TelegramBotClient botClient = new TelegramBotClient("5436218821:AAH2l6lOSUjuUfsB70gmN5aEUemLLiOk-tU");

                // Replace with the channel ID that you want to post to
                string channelName = "@CryptoTalkiesNewCoinListing_AI";

                for (int l = 0; l < GetNewsTweet.Count; l++)
                {
                    await botClient.SendTextMessageAsync(channelName, GetNewsTweet[l]);

                }
            }
            catch (Exception ex)
            { 
            
            }
            // Send a text message to the channel


        }

        private static List<string> GetNewCoinListfromFirebaseAsync()
        {
            List<string> list = new List<string>();
            List<CoinListingClass> ar = new List<CoinListingClass>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinListingClass>)fh.NewCoinListing().Result;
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
                    TweetContent = "New Coin Listed : " + newCoinName.Replace("(", " (#").Replace(")", ")") + " " + content  + exchangeName + " \n #CryptoTalkies #" + tagexcname.ToString().Replace(" ", "");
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
