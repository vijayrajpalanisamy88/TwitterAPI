using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FirebaseHelper;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TelegramNewsBOT
{
    internal class Program
    {
        static async System.Threading.Tasks.Task Main(string[] args)
        {
            try
            {

                // Set up the bot client with your bot token
                TelegramBotClient botClient = new TelegramBotClient(AppSecrets.Get("TELEGRAM_BOT_TOKEN"));

                // Replace with the channel ID that you want to post to
                string channelName = "@CryptoTalkiesNews_OpenAI";

                string postCoinBasedNews = string.Empty;
                string postSentimentValue = string.Empty;

                List<string> getCoinNews = await GetCoinNewsTweetfromFirebaseAsync();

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
                    await botClient.SendMessage(channelName, tex, parseMode: ParseMode.Html);
                }

                string imageUrl = getCoinNews[1].ToString(); ;

                // Send a photo from the URL to the channel
                InputFileUrl inputPhoto = InputFile.FromUri(imageUrl);
                await botClient.SendPhoto(channelName, inputPhoto);
            }
            catch (Exception)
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

        private static async Task<List<string>> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<CoinNewsData> ar = new List<CoinNewsData>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinNewsData>)await fh.GetAllCoinBasedNews();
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
                    var apiKey = AppSecrets.Get("OPENAI_API_KEY");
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

                    using var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    using JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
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
