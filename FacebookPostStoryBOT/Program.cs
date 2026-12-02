using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;
using Facebook;
using FirebaseHelper;

namespace FacebookPostStoryBOT
{
    internal class Program
    {
        private static async Task<List<string>> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = await fh.GetAllNews();
            string newTitle = ar[0].Title;

            string newcontent = ar[0].Content;

            string newurl = ar[0].UrlToImage;

            string newsentiment = ar[0].Sentiment;

            string getDescription = ar[0].Description;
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
            //int str = "#BTC #Bitcoin #CryptoNews #cryptomarket #cryptocurrency ".Length;
            if (strlen < 155)
            {
                TweetContent = tweetcont + " #BTC #Bitcoin #CryptoNews #cryptomarket #" + newsentiment + "Sentiment ";
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 155 && strlen < 225)
            {
                TweetContent = tweetcont + " #Bitcoin #CryptoNews #cryptomarket  ";
                TweetContentList.Add(TweetContent);
            }
            else if (strlen > 225 && strlen < 280)
            {
                TweetContent = tweetcont;
                TweetContentList.Add(TweetContent);
            }
            else if (strlen < 50)
            {
                TweetContent = "";
                TweetContentList.Add(TweetContent);
            }
            else
            {
                TweetContent = "";
                TweetContentList.Add(TweetContent);
            }

            TweetContentList.Add(newurl);
            TweetContentList.Add(getDescription);
            return TweetContentList;
        }





        static async Task Main(string[] args)
        {
            List<string> GetFacebookinput = await GetNewsTweetfromFirebaseAsync();

            var client = new FacebookClient(AppSecrets.Get("FACEBOOK_ACCESS_TOKEN_7"));

            try
            {
                dynamic storyParams = new ExpandoObject();
                storyParams.message = GetFacebookinput[0].ToString();
                storyParams.privacy = new
                {
                    value = "EVERYONE"
                };

                await client.PostTaskAsync("me/stories", storyParams);
            }
            catch (FacebookOAuthException ex)
            {
                Console.WriteLine("Error posting Facebook story: " + ex.Message);
            }
        }

    }
}
