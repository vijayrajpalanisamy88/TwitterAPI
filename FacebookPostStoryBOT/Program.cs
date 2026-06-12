using Facebook;
using FirebaseHelper;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacebookPostStoryBOT
{
    internal class Program
    {
        private static List<string> GetNewsTweetfromFirebaseAsync()
        {


            List<Article> ar = new List<Article>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<Article>)fh.GetAllNews().Result;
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
            List<string> GetFacebookinput = GetNewsTweetfromFirebaseAsync();

            var client = new FacebookClient("EAAEDtsQ2sPsBOwiWRVsfoWwTJ2tIkFMvCGjRLuzbHV8dqubC1rlGzo8qKFwwyhpZAq1zPFzO6rdYwl5cIaaQ9ciZAXNSPdbT296cgVm0PUInfNQilnlBJ6OrFktf7cczFubQGMkZC53U0ltClrHWsgy2FGV6JhTq1i7PECL0SlKDx023YoY1tREeweg9XgyZAzv0tJoFPali7rwZBxmS96QEJ0eyaAsi908Vf3hDGBYZCz5i9OiqdZCWLLvnfvuHf85CwA3EhuRKAZDZD");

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
