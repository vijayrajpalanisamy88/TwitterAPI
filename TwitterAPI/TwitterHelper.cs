using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tweetinvi;
using Tweetinvi.Models;

namespace TwitterAPI
{
    public class TwitterHelper
    {
        private TwitterClient _twitterClient { get; set; }
        public TwitterHelper(string apiKey, string apiSecret, string accessToken, string accessSecret)
        {
            _twitterClient = new TwitterClient(apiKey, apiSecret, accessToken, accessSecret);
        }

        public TwitterHelper()
        {
        }

        public async Task<ITweet> TweetAsync(string tweetText)
        {
            if (_twitterClient == null)
                return null;

            try
            {
                
                return await _twitterClient.Tweets.PublishTweetAsync(tweetText);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
