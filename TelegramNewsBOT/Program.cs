using FirebaseHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InputFiles;
using static System.Net.Mime.MediaTypeNames;

namespace TelegramNewsBOT
{
    internal class Program
    {
        static async System.Threading.Tasks.Task Main(string[] args)
        {
            try
            {

                // Set up the bot client with your bot token
                TelegramBotClient botClient = new TelegramBotClient("5436218821:AAH2l6lOSUjuUfsB70gmN5aEUemLLiOk-tU");

                // Replace with the channel ID that you want to post to
                string channelName = "@CryptoTalkiesNews_OpenAI";

                string postCoinBasedNews = string.Empty;
                string postSentimentValue = string.Empty;

                List<string> getCoinNews = GetCoinNewsTweetfromFirebaseAsync();

                postCoinBasedNews = getCoinNews[0].ToString();
                postSentimentValue = getCoinNews[1].ToString();

                string tex = await EnhanceTweetContent(postCoinBasedNews);

                if (postCoinBasedNews.ToString() != string.Empty)
                {
                    //if (postSentimentValue.Contains("Neutral"))
                    //{
                    //    postCoinBasedNews = postCoinBasedNews + "<b><span class=\"tg-spoiler\" style='color:grey'> <code>" + postSentimentValue + "</code></span></b>";
                    //}
                    //else if (postSentimentValue.Contains("Positive"))
                    //{
                    //    postCoinBasedNews = postCoinBasedNews + "<b><span class=\"tg-spoiler\" style='color:green'> <code>" + postSentimentValue + "</code></span></b>";
                    //}
                    //else if (postSentimentValue.Contains("Negative"))
                    //{
                    //    postCoinBasedNews = postCoinBasedNews + "<b><span class=\"tg-spoiler\" style='color:red'> <code>" + postSentimentValue + "</code></span></b>";
                    //}
                    //else
                    //{
                    //    postCoinBasedNews = postCoinBasedNews + "<b><span class=\"tg-spoiler\"> <code>" + postSentimentValue + "</code></span></b>";
                    //}
                    // Send a text message to the channel
                    await botClient.SendTextMessageAsync(channelName, tex, parseMode: ParseMode.Html);
                }

                string imageUrl = getCoinNews[1].ToString(); ;

                // Send a photo from the URL to the channel
                InputOnlineFile inputPhoto = new InputOnlineFile(imageUrl);
                await botClient.SendPhotoAsync(channelName, inputPhoto);
            }
            catch (Exception ex)
            {

            }
        }

        private static List<string> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<Article>)fh.GetAllNews().Result;
            string newTitle = ar[0].Title;

            string newcontent = ar[0].Content;

            string newurl = ar[0].UrlToImage;

            string newsentiment = ar[0].Sentiment;
            List<string> TweetContentList = new List<string>();
            string TweetContent = "";

            int strlen = newcontent.Length;
            string tweetcont = string.Empty;
            if (newcontent.Length > 280)
            {
                tweetcont = newTitle;
            }
            else
            {
                tweetcont = newcontent;
            }

            TweetContent = tweetcont + "\n #BTC #Bitcoin #CryptoNews #cryptomarket ";
            TweetContentList.Add(TweetContent);
            TweetContentList.Add("Sentiment Result : " + newsentiment);
            TweetContentList.Add(newurl);
            return TweetContentList;
        }

        private static List<string> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<CoinNewsData> ar = new List<CoinNewsData>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinNewsData>)fh.GetAllCoinBasedNews().Result;
            string TweetContent = String.Empty;
            if (ar.Count > 0)
            {
                string cointitle = ar[0].title;
                string sentiment = ar[0].sentiment;
                string imgurl = ar[0].image_url;
                List<string> ticker = ar[0].tickers;
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < ticker.Count; i++)
                {
                    if (sb.Length < 30)
                        sb.Append(" #" + ticker[i]);
                }
                if (cointitle.Length < 230)
                {
                    TweetContent = cointitle + ". " + ar[0].text + " #" + sentiment + " " + sb.ToString();
                    tweetlist.Add(TweetContent);
                    tweetlist.Add(imgurl);
                }
            }
            else
            {
                TweetContent = "";
                tweetlist.Add("");
            }
            return tweetlist;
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
                        prompt = " Regenerate this content using AI for twitter post to reach more people with crypto trending hash tags with best Emojis and also don`t encourage to buy or sell crypto just give a hint \n  " + tweetContent + " @Crypto_talkies",
                        temperature = 0.7,
                        max_tokens = 300,
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;

                    string generatedText = root.GetProperty("choices")[0].GetProperty("text").ToString();
                    generatedText = generatedText.Replace("\"", "");
                    generatedText = generatedText.Replace("\n", "");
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

    }
}
