using Firebase.Database;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace FirebaseHelper
{
    public class AirdropRoot
    {
        public string name { get; set; }
        public string token { get; set; }
        public string type { get; set; }
        public string thumbnail { get; set; }
        //public string thumbnail_big { get; set; }
        public string about { get; set; }
        public string value { get; set; }
        //public string token_amount { get; set; }
        public string token_type { get; set; }
        public string url_airdrop { get; set; }
        public string url_king { get; set; }
        public int like_ratio { get; set; }
        public List<string> required_tools { get; set; }
        public DateTime end_date { get; set; }
        public int days_left { get; set; }
    }
    public class Article
    {
        //public Source Source { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string UrlToImage { get; set; }
        public string PublishedAt { get; set; }
        public string Content { get; set; }
        public string Sentiment { get; set; }
        public string SentimentColor { get; set; }
    }
    public class NewsSlider
    {
        //public Source Source { get; set; }
        public string Img { get; set; }
        public string Tim { get; set; }
        public string URL { get; set; }

    }
    public class CoinNewsData
    {
        public string date { get; set; }
        public string image_url { get; set; }
        public string news_url { get; set; }
        public string sentiment { get; set; }
        public string source_name { get; set; }
        public string text { get; set; }
        public List<string> tickers { get; set; }
        public string title { get; set; }
    }
    public class UserWish
    {
        public string deviceID { get; set; }
        public string CoinName { get; set; }
        public string ExchangeName { get; set; }

    }
    public class All
    {
        public int total_mentions { get; set; }
        public int positive_mentions { get; set; }
        public int negative_mentions { get; set; }
        public int neutral_mentions { get; set; }
        public string ticker { get; set; }
        public string name { get; set; }
        public double sentiment_score { get; set; }
        public string SentimentColor { get; set; }
    }
    public class Data
    {
        public List<All> all { get; set; }
    }
    public class Root
    {
        public Data data { get; set; }
    }
    public class SentiDatum
    {
        public string news_url { get; set; }
        public string image_url { get; set; }
        public string title { get; set; }
        public string SentimentColor { get; set; }
        public string text { get; set; }
        public string source_name { get; set; }
        public string date { get; set; }
        public List<string> topics { get; set; }
        public string sentiment { get; set; }
        public string type { get; set; }
        public List<string> tickers { get; set; }
        public string getTicker { get; set; }
    }
    public class SentiRoot
    {
        public List<SentiDatum> data { get; set; }
    }
    public class AllArticle
    {
        public int totalmentions { get; set; }
        public int positivementions { get; set; }
        public int negativementions { get; set; }
        public int neutralmentions { get; set; }
        public string tick { get; set; }
        public string coinname { get; set; }
        public double sentimentscore { get; set; }
        public string tcolor { get; set; }
    }
    public class CoinListingClass
    {
        public string ListingExchangeName { get; set; }
        public string ListingCoinName { get; set; }
        public string staticContent { get; set; }
        public string ListDateTime { get; set; }
        public string ListingCoinLink { get; set; }
    }

    public class FirebaseHelper
    {

        FirebaseClient firebaseCoins = new FirebaseClient("https://iecallcoins-default-rtdb.firebaseio.com/");

        FirebaseClient firebasePrices = new FirebaseClient("https://CCSprice-default-rtdb.firebaseio.com/");

        FirebaseClient firebaseOrderbook = new FirebaseClient("https://iecorderbook-default-rtdb.firebaseio.com/");

        FirebaseClient firebaseNews = new FirebaseClient("https://iecnews-59fbf-default-rtdb.firebaseio.com/");

        FirebaseClient firebaseNewsSlider = new FirebaseClient("https://icecnewshead-default-rtdb.firebaseio.com/");

        FirebaseClient firebaseCoinNews = new FirebaseClient("https://ccsdailycoinscore-default-rtdb.firebaseio.com/");


        FirebaseClient firebaseAnalysis = new FirebaseClient("https://ccsdailycoinscore-default-rtdb.firebaseio.com/");
        FirebaseClient firebaseWeeklyAnalysis = new FirebaseClient("https://weeklyscore-24bf7-default-rtdb.firebaseio.com/");
        FirebaseClient firebaseMonthlyAnalysis = new FirebaseClient("https://monthlyscore-default-rtdb.firebaseio.com/");


        FirebaseClient firebaseNewAirdrop = new FirebaseClient("https://icecairdropnew-default-rtdb.firebaseio.com/");
        FirebaseClient firebaseBestAirdrop = new FirebaseClient("https://icecairdropbest-default-rtdb.firebaseio.com/");
        FirebaseClient firebaseHighValueAirdrop = new FirebaseClient("https://icecairdrophighvalue-default-rtdb.firebaseio.com/");


        FirebaseClient firebaseHotTrending = new FirebaseClient("https://ccstrendingtopics-default-rtdb.asia-southeast1.firebasedatabase.app/");


        FirebaseClient firebaseCoinListing = new FirebaseClient("https://ctcoinlistingalert-default-rtdb.firebaseio.com/");

        FirebaseClient firebaseVideo = new FirebaseClient("https://cryptotube-5adf9-default-rtdb.firebaseio.com/");
        public string bit { get; set; }
        public string buy { get; set; }
        public string coi { get; set; }
        public string gio { get; set; }
        public string waz { get; set; }
        public string zeb { get; set; }


        public async Task<List<Article>> GetAllVideos()
        {
            //Asia/Kolkata
            List<Article> ar = new List<Article>();
            try
            {
                var ch = (await firebaseVideo
                .Child("Video")
                .OnceAsync<Article>()).Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Author = item.Object.Author,
                    Content = item.Object.Content,
                    Description = item.Object.Description,
                    PublishedAt = item.Object.PublishedAt,
                    Url = item.Object.Url,
                    Sentiment = item.Object.Sentiment,
                    SentimentColor = item.Object.SentimentColor
                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.PublishedAt.ToString(), "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }


        public async Task<List<CoinListingClass>> NewCoinListing()
        {
            List<CoinListingClass> ar = new List<CoinListingClass>();
            string UserTimeZoneid = TimeZoneInfo.Local.Id;
            try
            {
                var ch = (await firebaseCoinListing
                .Child("NewCoinListing")
                .OnceAsync<CoinListingClass>()).Select(item => new CoinListingClass
                {
                    ListingExchangeName = item.Object.ListingExchangeName,
                    ListingCoinName = item.Object.ListingCoinName,
                    staticContent = item.Object.staticContent,
                    ListDateTime = item.Object.ListDateTime,
                    ListingCoinLink = item.Object.ListingCoinLink

                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.ListDateTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).Take(10).ToList();  
                ar = ch;
                //ar.Reverse();
                return ar;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<CoinNewsData>> GetAllCoinNews(string coinName, string ticker)
        {
            List<CoinNewsData> ar = new List<CoinNewsData>();
            try
            {
                var ch = (await firebaseCoinNews
                .Child("CoinNewsAnalysis")
                .OnceAsync<CoinNewsData>()).Select(item => new CoinNewsData
                {
                    image_url = item.Object.image_url,
                    news_url = item.Object.news_url,
                    title = item.Object.title,
                    sentiment = item.Object.sentiment,
                    text = item.Object.text,
                    tickers = item.Object.tickers,
                    source_name = item.Object.source_name,
                    date = item.Object.date,
                }).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<CoinNewsData>> GetAllCoinPositiveNews(string coinName, string ticker)
        {
            List<CoinNewsData> ar = new List<CoinNewsData>();
            try
            {
                var ch = (await firebaseCoinNews
                .Child("CoinNewsAnalysis")
                .OnceAsync<CoinNewsData>()).Select(item => new CoinNewsData
                {
                    image_url = item.Object.image_url,
                    news_url = item.Object.news_url,
                    title = item.Object.title,
                    sentiment = item.Object.sentiment,
                    text = item.Object.text,
                    tickers = item.Object.tickers,
                    source_name = item.Object.source_name,
                    date = item.Object.date,
                }).ToList().Where(n => n.sentiment == "Positive" && n.tickers.Contains(ticker)).Distinct().ToList();
                var bar = ch.GroupBy(x => x.title).Select(x => x.First()).ToList();
                return ar = bar;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }
        public async Task<List<CoinNewsData>> GetAllCoinNegativeNews(string coinName, string ticker)
        {
            List<CoinNewsData> ar = new List<CoinNewsData>();
            try
            {
                var ch = (await firebaseCoinNews
                .Child("CoinNewsAnalysis")
                .OnceAsync<CoinNewsData>()).Select(item => new CoinNewsData
                {
                    image_url = item.Object.image_url,
                    news_url = item.Object.news_url,
                    title = item.Object.title,
                    sentiment = item.Object.sentiment,
                    text = item.Object.text,
                    tickers = item.Object.tickers,
                    source_name = item.Object.source_name,
                    date = item.Object.date,
                }).ToList().Where(n => n.sentiment == "Negative" && n.tickers.Contains(ticker)).Distinct().ToList();

                var bar = ch.GroupBy(x => x.title).Select(x => x.First()).ToList();
                return ar = bar;
            }
            catch (Exception ex)
            {
                return ar;
            }
        }
        public async Task<List<CoinNewsData>> GetAllCoinNeutralNews(string coinName, string ticker)
        {
            List<CoinNewsData> ar = new List<CoinNewsData>();
            try
            {
                var ch = (await firebaseCoinNews
                .Child("CoinNewsAnalysis")
                .OnceAsync<CoinNewsData>()).Select(item => new CoinNewsData
                {
                    image_url = item.Object.image_url,
                    news_url = item.Object.news_url,
                    title = item.Object.title,
                    sentiment = item.Object.sentiment,
                    text = item.Object.text,
                    tickers = item.Object.tickers,
                    source_name = item.Object.source_name,
                    date = item.Object.date,
                }).ToList().Where(n => n.sentiment == "Neutral" && n.tickers.Contains(ticker)).Distinct().ToList();

                var bar = ch.GroupBy(x => x.title).Select(x => x.First()).ToList();
                return ar = bar;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }
        public async Task<List<Article>> GetAllNews()
        {
            List<Article> ar = new List<Article>();

            // string dt = Convert.ToString(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(Convert.ToDateTime(DateTime.Now.ToString()), "Asia/Kolkata", UserTimeZoneid));

            try
            {
                var ch = (await firebaseNews
                .Child("articles")
                .OnceAsync<Article>()).Select(item => new Article
                {

                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Author = item.Object.Author,
                    Content = item.Object.Content,
                    Description = item.Object.Description,
                    PublishedAt = item.Object.PublishedAt,
                    Url = item.Object.Url,
                    Sentiment = item.Object.Sentiment,
                    SentimentColor = item.Object.SentimentColor
                }).Where(n => DateTime.ParseExact(n.PublishedAt, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture) > DateTime.Now.AddMinutes(-60)).OrderByDescending(c => DateTime.ParseExact(c.PublishedAt, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }
  
        public async Task<List<SentiDatum>> GetAllWeb3News()
        {
            List<SentiDatum> ar = new List<SentiDatum>();
            try
            {
                var ch = (await firebaseHotTrending
                .Child("Web3")
                .OnceAsync<SentiDatum>()).Select(Topartic => new SentiDatum
                {
                    text = Topartic.Object.text.ToString(),
                    image_url = Topartic.Object.image_url,
                    title = Topartic.Object.title,
                    source_name = Topartic.Object.source_name,
                    news_url = Topartic.Object.news_url,
                    date = Topartic.Object.date.ToString(),
                    sentiment = Topartic.Object.sentiment,
                    SentimentColor = Topartic.Object.SentimentColor,
                    tickers = Topartic.Object.tickers,
                    getTicker = Topartic.Object.getTicker
                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.date, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }
        public async Task<List<SentiDatum>> GetAllMetaNews()
        {
            List<SentiDatum> ar = new List<SentiDatum>();
            try
            {
                var ch = (await firebaseHotTrending
                .Child("Metaverse")
                .OnceAsync<SentiDatum>()).Select(Topartic => new SentiDatum
                {
                    text = Topartic.Object.text.ToString(),
                    image_url = Topartic.Object.image_url,
                    title = Topartic.Object.title,
                    source_name = Topartic.Object.source_name,
                    news_url = Topartic.Object.news_url,
                    date = Topartic.Object.date.ToString(),
                    sentiment = Topartic.Object.sentiment,
                    SentimentColor = Topartic.Object.SentimentColor,
                    tickers = Topartic.Object.tickers,
                    getTicker = Topartic.Object.getTicker
                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.date, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<SentiDatum>> GetAllNFTNews()
        {
            List<SentiDatum> ar = new List<SentiDatum>();
            try
            {
                var ch = (await firebaseHotTrending
                .Child("NFT")
                .OnceAsync<SentiDatum>()).Select(Topartic => new SentiDatum
                {
                    text = Topartic.Object.text.ToString(),
                    image_url = Topartic.Object.image_url,
                    title = Topartic.Object.title,
                    source_name = Topartic.Object.source_name,
                    news_url = Topartic.Object.news_url,
                    date = Topartic.Object.date.ToString(),
                    sentiment = Topartic.Object.sentiment,
                    SentimentColor = Topartic.Object.SentimentColor,
                    tickers = Topartic.Object.tickers,
                    getTicker = Topartic.Object.getTicker
                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.date, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<Article>> GetAllNewsSliderAsync()
        {
            List<Article> a = new List<Article>();
            try
            {
                var c = (await firebaseNewsSlider
                .Child("ImageNews")
                .OnceAsync<Article>()).Select(item => new Article
                {
                    UrlToImage = item.Object.UrlToImage,
                    Title = item.Object.Title,
                    Author = "~ " + item.Object.Author,
                    PublishedAt = item.Object.PublishedAt,
                    SentimentColor = item.Object.SentimentColor,
                    Url = item.Object.Url,
                    Sentiment = item.Object.Sentiment,

                }).ToList();
                return a = c;

            }
            catch (Exception ex)
            {
                return a;
            }


        }
        public async Task<List<NewsSlider>> GetAllNewsSliderliAsync(string imgu)
        {
            List<NewsSlider> a = new List<NewsSlider>();
            try
            {
                var c = (await firebaseNewsSlider
                .Child("ImageNews")
                .OnceAsync<NewsSlider>()).Select(item => new NewsSlider
                {
                    Img = item.Object.Img,
                    URL = item.Object.URL,
                    Tim = item.Object.Tim

                }).Where(n => n.Img == imgu).ToList();
                return a = c;

            }
            catch (Exception ex)
            {
                return a;
            }


        }
  
        public async Task<List<AirdropRoot>> GetAllNewAirdrop()
        {
            List<AirdropRoot> ar = new List<AirdropRoot>();
            try
            {
                var ch = (await firebaseNewAirdrop
                .Child("NewAirdrop")
                .OnceAsync<AirdropRoot>()).Select(item => new AirdropRoot
                {
                    name = item.Object.name,
                    token = item.Object.token,
                    type = item.Object.type,
                    thumbnail = item.Object.thumbnail,
                    about = item.Object.about,
                    value = item.Object.value,
                    token_type = item.Object.token_type,
                    url_airdrop = item.Object.url_airdrop,
                    url_king = item.Object.url_king,
                    like_ratio = item.Object.like_ratio,
                    required_tools = item.Object.required_tools,
                    end_date = item.Object.end_date,
                    days_left = item.Object.days_left

                }).ToList().OrderBy(c => c.days_left).ToList();
                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }
        public async Task<List<AirdropRoot>> GetAllBestAirdrop()
        {
            List<AirdropRoot> ar = new List<AirdropRoot>();
            try
            {
                var ch = (await firebaseBestAirdrop
                .Child("BestAirdrop")
                .OnceAsync<AirdropRoot>()).Select(item => new AirdropRoot
                {
                    name = item.Object.name,
                    token = item.Object.token,
                    type = item.Object.type,
                    thumbnail = item.Object.thumbnail,
                    about = item.Object.about,
                    value = item.Object.value,
                    token_type = item.Object.token_type,
                    url_airdrop = item.Object.url_airdrop,
                    url_king = item.Object.url_king,
                    like_ratio = item.Object.like_ratio,
                    required_tools = item.Object.required_tools,
                    end_date = item.Object.end_date,
                    days_left = item.Object.days_left

                }).ToList().OrderByDescending(c => c.like_ratio).ToList();
                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }
        public async Task<List<AirdropRoot>> GetAllHighAirdrop()
        {
            List<AirdropRoot> ar = new List<AirdropRoot>();
            try
            {
                var ch = (await firebaseHighValueAirdrop
                .Child("HighValueAirdrop")
                .OnceAsync<AirdropRoot>()).Select(item => new AirdropRoot
                {
                    name = item.Object.name,
                    token = item.Object.token,
                    type = item.Object.type,
                    thumbnail = item.Object.thumbnail,
                    about = item.Object.about,
                    value = item.Object.value,
                    token_type = item.Object.token_type,
                    url_airdrop = item.Object.url_airdrop,
                    url_king = item.Object.url_king,
                    like_ratio = item.Object.like_ratio,
                    required_tools = item.Object.required_tools,
                    end_date = item.Object.end_date,
                    days_left = item.Object.days_left

                }).ToList().OrderByDescending(c => c.value).ToList();
                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }
        public async Task<List<AllArticle>> GetAllDailyAnalysis()
        {
            List<AllArticle> ar = new List<AllArticle>();
            try
            {
                var ch = (await firebaseAnalysis
                .Child("DailyCoinAnalysis")
                .OnceAsync<AllArticle>()).Select(item => new AllArticle
                {
                    coinname = item.Object.coinname,
                    tick = item.Object.tick,
                    totalmentions = item.Object.totalmentions,
                    sentimentscore = item.Object.sentimentscore,
                    positivementions = item.Object.positivementions,
                    negativementions = item.Object.negativementions,
                    neutralmentions = item.Object.neutralmentions,
                    tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList().OrderBy(c => c.coinname).ToList();

                //var news = (from c in ch
                //           orderby c.PublishedAt ascending
                //           select c).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }

        public async Task<List<AllArticle>> GetAllDailyAnalysisHome()
        {
            List<AllArticle> ar = new List<AllArticle>();
            try
            {
                var ch = (await firebaseAnalysis
                .Child("DailyCoinAnalysis")
                .OnceAsync<AllArticle>()).Select(item => new AllArticle
                {
                    coinname = item.Object.coinname,
                    tick = item.Object.tick,
                    totalmentions = item.Object.totalmentions,
                    sentimentscore = item.Object.sentimentscore,
                    positivementions = item.Object.positivementions,
                    negativementions = item.Object.negativementions,
                    neutralmentions = item.Object.neutralmentions,
                    tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList();

                //var news = (from c in ch
                //           orderby c.PublishedAt ascending
                //           select c).ToList();
                var chw = (await firebaseWeeklyAnalysis
               .Child("WeeklyAnalysis")
               .OnceAsync<AllArticle>()).Select(item => new AllArticle
               {
                   coinname = item.Object.coinname,
                   tick = item.Object.tick,
                   totalmentions = item.Object.totalmentions,
                   sentimentscore = item.Object.sentimentscore,
                   positivementions = item.Object.positivementions,
                   negativementions = item.Object.negativementions,
                   neutralmentions = item.Object.neutralmentions,
                   tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList().OrderBy(c => c.coinname).ToList();

                var chm = (await firebaseMonthlyAnalysis
               .Child("MonthlyAnalysis")
               .OnceAsync<AllArticle>()).Select(item => new AllArticle
               {
                   coinname = item.Object.coinname,
                   tick = item.Object.tick,
                   totalmentions = item.Object.totalmentions,
                   sentimentscore = item.Object.sentimentscore,
                   positivementions = item.Object.positivementions,
                   negativementions = item.Object.negativementions,
                   neutralmentions = item.Object.neutralmentions,
                   tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList().OrderBy(c => c.coinname).ToList();


                var getDt = ch.Concat((IEnumerable<AllArticle>)chw).Concat((IEnumerable<AllArticle>)chm);
                getDt = getDt.OrderByDescending(x => x.sentimentscore).ToList();

                return ar = (List<AllArticle>)getDt;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }
        public async Task<List<AllArticle>> GetAllWeeklyAnalysis()
        {
            List<AllArticle> ar = new List<AllArticle>();
            try
            {
                var ch = (await firebaseWeeklyAnalysis
                .Child("WeeklyAnalysis")
                .OnceAsync<AllArticle>()).Select(item => new AllArticle
                {
                    coinname = item.Object.coinname,
                    tick = item.Object.tick,
                    totalmentions = item.Object.totalmentions,
                    sentimentscore = item.Object.sentimentscore,
                    positivementions = item.Object.positivementions,
                    negativementions = item.Object.negativementions,
                    neutralmentions = item.Object.neutralmentions,
                    tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList().OrderBy(c => c.coinname).ToList();

                //var news = (from c in ch
                //           orderby c.PublishedAt ascending
                //           select c).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }
        public async Task<List<AllArticle>> GetAllMonthlyAnalysis()
        {
            List<AllArticle> ar = new List<AllArticle>();
            try
            {
                var ch = (await firebaseMonthlyAnalysis
                .Child("MonthlyAnalysis")
                .OnceAsync<AllArticle>()).Select(item => new AllArticle
                {
                    coinname = item.Object.coinname,
                    tick = item.Object.tick,
                    totalmentions = item.Object.totalmentions,
                    sentimentscore = item.Object.sentimentscore,
                    positivementions = item.Object.positivementions,
                    negativementions = item.Object.negativementions,
                    neutralmentions = item.Object.neutralmentions,
                    tcolor = item.Object.sentimentscore.ToString().Contains("-") ? Color.Crimson.Name.ToString() : (item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.Name.ToString() : Color.Gray.Name.ToString())
                    //tcolor = item.Object.sentimentscore.ToString().Contains("1.") ? Color.Green.ToString() : Color.Crimson.ToString()
                }).ToList().OrderBy(c => c.coinname).ToList();

                //var news = (from c in ch
                //           orderby c.PublishedAt ascending
                //           select c).ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }


        }



        public async Task<string> PullWishes(string deviceID)
        {
            List<string> GetCoins = new List<string>();
            List<string> bitbnsCoins = new List<string>();
            List<string> WazirxCoins = new List<string>();
            List<string> zebpayCoins = new List<string>();
            List<string> BuyUCoinCoins = new List<string>();
            List<string> CoinDCXCoins = new List<string>();
            List<string> GiottusCoins = new List<string>();



            FirebaseHelper pg = new FirebaseHelper();
            var list = await pg.GetAllWishes(deviceID);


            foreach (UserWish val in list.ToList())
            {
                GetCoins.Add(val.ExchangeName + " : " + val.CoinName);
            }

            for (int w = 0; w < GetCoins.Count; w++)
            {
                if (GetCoins[w].Contains(" Bitbns"))
                {
                    bitbnsCoins.Add(GetCoins[w].Split(' ').Last());
                }
                if (GetCoins[w].Contains(" WazirX"))
                {
                    WazirxCoins.Add(GetCoins[w].Split(' ').Last());
                }
                if (GetCoins[w].Contains(" Giottus"))
                {
                    GiottusCoins.Add(GetCoins[w].Split(' ').Last());
                }
                if (GetCoins[w].Contains(" CoinDCX"))
                {
                    CoinDCXCoins.Add(GetCoins[w].Split(' ').Last());
                }
                if (GetCoins[w].Contains(" BuyUCoin"))
                {
                    BuyUCoinCoins.Add(GetCoins[w].Split(' ').Last());
                }
                if (GetCoins[w].Contains(" ZebPay"))
                {
                    zebpayCoins.Add(GetCoins[w].Split(' ').Last());
                }
            }

            List<string> wishCollection = new List<string>();
            try
            {
                wishCollection.Add(await pg.WishBitbns(bitbnsCoins));
                wishCollection.Add(await pg.WishBuyUCoin(BuyUCoinCoins));
                wishCollection.Add(await pg.WishzebPay(zebpayCoins));
                wishCollection.Add(await pg.WishCoinDCX(CoinDCXCoins));
                wishCollection.Add(await pg.WishGiottus(GiottusCoins));
                wishCollection.Add(await pg.WishWazriX(WazirxCoins));

            }
            catch (Exception ex)
            {

            }
            var UserWishList = JsonConvert.SerializeObject(new { wishCollection = wishCollection });
            return UserWishList.ToString();
        }

        public async Task<List<UserWish>> GetAllWishes(string deviceID)
        {
            FirebaseClient firebaseWishCoins = new FirebaseClient("https://iecwishlist-default-rtdb.firebaseio.com/");

            var luser = (await firebaseWishCoins
                .Child("UserWish")
              .OnceAsync<UserWish>()).Select(item => new UserWish
              {
                  deviceID = item.Object.deviceID,
                  CoinName = item.Object.CoinName,
                  ExchangeName = item.Object.ExchangeName
              }).Where(a => a.deviceID == deviceID).ToList();
            return luser;
        }

        public async Task<string> WishBitbns(List<string> WishCoins)
        {

            List<string> AllbitbnsCoins = new List<string>();
            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://bitbns.com/order/fetchTickers";
                    var result = await client.GetStringAsync(uri);
                    JObject jObject = JObject.Parse(result);
                    List<string> BitbnsCoinsName = new List<string>();
                    List<string> Bitbns = new List<string>();

                    foreach (JProperty property in jObject.Properties())
                    {
                        for (int i = 0; i < WishCoins.Count; i++)
                        {
                            if (property.Name.Contains(WishCoins[i].ToString()))
                            {
                                string bibnsCoinNamebuy = property.Value["ask"].ToString();
                                string bibnsCoinNamesell = property.Value["bid"].ToString();
                                if (bibnsCoinNamebuy.Contains("."))
                                    bibnsCoinNamebuy = bibnsCoinNamebuy.Substring(0, bibnsCoinNamebuy.IndexOf(".") + 2);
                                else
                                    bibnsCoinNamebuy = bibnsCoinNamebuy + "";
                                if (bibnsCoinNamesell.Contains("."))
                                    bibnsCoinNamesell = bibnsCoinNamesell.Substring(0, bibnsCoinNamesell.IndexOf(".") + 2);
                                else
                                    bibnsCoinNamesell = bibnsCoinNamesell + "";

                                if (property.Name.Contains("INR"))
                                {
                                    Bitbns.Add(property.Name.ToString().Replace("/INR", " :") + "  ₹ " + bibnsCoinNamebuy + "   ₹ " + bibnsCoinNamesell);
                                }
                            }
                        }
                    }

                    Bitbns.Sort();
                    AllbitbnsCoins.Add(JsonConvert.SerializeObject(new { Bitbns = Bitbns }));
                    return bit = AllbitbnsCoins[0].ToString();
                    //AllCryptoCoins.Add(JsonConvert.SerializeObject(new { Bitbns = Bitbns }));
                    //return AllCryptoCoins[0].ToString();
                }
            }
            catch
            {

                //return AllCryptoCoins[0].ToString();
            }
            return bit;
        }
        public async Task<string> WishWazriX(List<string> WishCoins)
        {

            string Price = string.Empty;

            List<string> AllWazrixCoins = new List<string>();

            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://api.wazirx.com/api/v2/tickers";
                    var Wazirxjson = await client.GetStringAsync(uri);
                    var WazirxjObj = JObject.Parse(Wazirxjson);
                    JObject WazirxjObject = JObject.Parse(Wazirxjson);

                    List<string> Wazirix = new List<string>();

                    var files = JObject.Parse(Wazirxjson);
                    var recList = files.SelectTokens("$").ToList();
                    foreach (JProperty item in recList.Children())
                    {
                        for (int i = 0; i < WishCoins.Count; i++)
                        {
                            var key = item.Name.ToString(); //store the root item here
                            var value = item.Value.ToString();
                            //Do your stuffs
                            if (WazirxjObject[key]["name"].ToString().Contains("INR"))
                            {
                                string coinName = WazirxjObject[key]["name"].ToString();
                                coinName = coinName.Replace("/INR", "");
                                if (coinName.Contains(WishCoins[i].ToString()))
                                {
                                    string coinPricebuy = WazirxjObject[key]["sell"].ToString();
                                    string coinPricesell = WazirxjObject[key]["buy"].ToString();
                                    if (coinPricebuy.Contains("."))
                                        coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                    else
                                        coinPricebuy = coinPricebuy + "";
                                    if (coinPricesell.Contains("."))
                                        coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                    else
                                        coinPricesell = coinPricesell + "";
                                    Wazirix.Add(coinName + " : ₹ " + coinPricebuy + "   ₹ " + coinPricesell);
                                }
                            }
                        }

                    }

                    Wazirix.Sort();
                    var wazirixCoin = JsonConvert.SerializeObject(new { Wazirix = Wazirix });

                    AllWazrixCoins.Add(wazirixCoin.ToString());
                    waz = AllWazrixCoins[0].ToString();
                    return waz;
                }
            }
            catch
            {

            }
            return waz;
        }
        public async Task<string> WishzebPay(List<string> WishCoins)
        {

            List<string> AllZebpayCoins = new List<string>();
            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://www.zebapi.com/pro/v1/market/";
                    var ZebPayjson = await client.GetStringAsync(uri);
                    var ZebPayjsonArrayString = ZebPayjson;

                    dynamic ZebPayjsonArray = JsonConvert.DeserializeObject(ZebPayjsonArrayString);
                    JArray ZebpayjsonArray = JArray.Parse(ZebPayjsonArrayString);

                    List<string> Zebpay = new List<string>();

                    for (int Buyu = 0; Buyu < ZebpayjsonArray.Count; Buyu++)
                    {
                        if (ZebpayjsonArray[Buyu]["pair"].ToString().Contains("-INR"))
                        {
                            if (ZebpayjsonArray[Buyu]["sell"] != null)
                            {
                                for (int i = 0; i < WishCoins.Count; i++)
                                {
                                    string coinName = ZebpayjsonArray[Buyu]["pair"].ToString();
                                    coinName = coinName.Replace("-INR", "");
                                    if (coinName.Contains(WishCoins[i].ToString()))
                                    {
                                        string coinPricebuy = ZebpayjsonArray[Buyu]["sell"].ToString();
                                        string coinPricesell = ZebpayjsonArray[Buyu]["buy"].ToString();
                                        if (coinPricebuy.Contains("."))
                                            coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                        else
                                            coinPricebuy = coinPricebuy + "";
                                        if (coinPricesell.Contains("."))
                                            coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                        else
                                            coinPricesell = coinPricesell + "";
                                        Zebpay.Add(coinName + " : ₹ " + coinPricebuy + "   ₹ " + coinPricesell);
                                    }
                                }
                            }
                        }
                    }
                    Zebpay.Sort();
                    var ZebpayCoins = JsonConvert.SerializeObject(new { Zebpay = Zebpay });
                    AllZebpayCoins.Add(ZebpayCoins);
                    zeb = AllZebpayCoins[0].ToString();
                    return zeb;
                }
            }
            catch
            {

            }
            return zeb;
        }
        public async Task<string> WishCoinDCX(List<string> WishCoins)
        {

            List<string> AllCoinDCXCoins = new List<string>();

            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://api.coindcx.com/exchange/ticker";
                    var CoinDCXs = await client.GetStringAsync(uri);
                    var jsonArrayString = CoinDCXs;

                    JArray jsonArray = JArray.Parse(jsonArrayString);

                    List<string> CoinDCX = new List<string>();

                    for (int Buyu = 0; Buyu < jsonArray.Count; Buyu++)
                    {
                        if (jsonArray[Buyu]["market"].ToString().Contains("INR"))
                        {
                            for (int i = 0; i < WishCoins.Count; i++)
                            {
                                string coinName = jsonArray[Buyu]["market"].ToString();
                                coinName = coinName.Replace("INR", "");
                                if (coinName.Contains(WishCoins[i].ToString()))
                                {
                                    string coinPricebuy = jsonArray[Buyu]["ask"].ToString();
                                    string coinPricesell = jsonArray[Buyu]["bid"].ToString();
                                    if (coinPricebuy != "" && coinPricesell != "")
                                    {
                                        //coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                        //coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                        if (coinPricebuy.Contains("."))
                                            coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                        else
                                            coinPricebuy = coinPricebuy + "";
                                        if (coinPricesell.Contains("."))
                                            coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                        else
                                            coinPricesell = coinPricesell + "";
                                        CoinDCX.Add(coinName + " : ₹ " + coinPricebuy + "   ₹ " + coinPricesell);
                                    }
                                }
                            }
                        }
                    }

                    CoinDCX.Sort();
                    var CoinDCXUCoins = JsonConvert.SerializeObject(new { CoinDCX = CoinDCX });
                    AllCoinDCXCoins.Add(CoinDCXUCoins.ToString());
                    coi = AllCoinDCXCoins[0].ToString();
                    return coi;
                }
            }
            catch
            {
            }
            return coi;
        }
        public async Task<string> WishBuyUCoin(List<string> WishCoins)
        {
            List<string> AllbuyUCoinCoins = new List<string>();

            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://api.buyucoin.com/ticker/v1.0/liveData";
                    var BuyUCoinjson = await client.GetStringAsync(uri);

                    var BuyUCoinjObj = JObject.Parse(BuyUCoinjson);
                    JObject BuyUCoinjObject = JObject.Parse(BuyUCoinjson);
                    JArray BuyUAllCoin = JArray.Parse(BuyUCoinjObject["data"].ToString());
                    List<string> BuyUCoin = new List<string>();

                    for (int Buyu = 0; Buyu < BuyUAllCoin.Count; Buyu++)
                    {
                        if (BuyUAllCoin[Buyu]["marketName"].ToString().Contains("INR"))
                        {
                            for (int i = 0; i < WishCoins.Count; i++)
                            {
                                string coinName = BuyUAllCoin[Buyu]["marketName"].ToString();
                                coinName = coinName.Replace("INR-", "");
                                if (coinName.Contains(WishCoins[i].ToString()))
                                {
                                    string coinPricebuy = BuyUAllCoin[Buyu]["ask"].ToString();
                                    string coinPricesell = BuyUAllCoin[Buyu]["bid"].ToString();
                                    if (coinPricebuy.Contains("."))
                                        coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                    else
                                        coinPricebuy = coinPricebuy + "";
                                    if (coinPricesell.Contains("."))
                                        coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                    else
                                        coinPricesell = coinPricesell + "";
                                    BuyUCoin.Add(coinName + " : ₹ " + coinPricebuy + "   ₹ " + coinPricesell);
                                }
                            }
                        }
                    }
                    BuyUCoin.Sort();
                    var AllCoinsBuyUCoin = JsonConvert.SerializeObject(new { BuyUCoin = BuyUCoin });
                    AllbuyUCoinCoins.Add(AllCoinsBuyUCoin.ToString());
                    AllbuyUCoinCoins.Distinct();
                    buy = AllbuyUCoinCoins[0].ToString();
                    return buy;
                }
            }
            catch
            {

            }
            return buy;
        }
        public async Task<string> WishGiottus(List<string> WishCoins)
        {
            List<string> AllGiottusCoins = new List<string>();
            try
            {
                using (var client = new HttpClient())
                {

                    var uri = "https://www.giottus.com/api/v2/ticker";
                    var giottusjson = await client.GetStringAsync(uri);

                    var giottusjsonArrayString = giottusjson;

                    dynamic giottusjsonArray = JsonConvert.DeserializeObject(giottusjsonArrayString);
                    dynamic giottusdata = JObject.Parse(giottusjsonArray.ToString());


                    JObject giottusobj = JObject.Parse(giottusjsonArray.ToString());

                    List<string> Giottus = new List<string>();

                    var files = JObject.Parse(giottusjson);
                    var recList = files.SelectTokens("$").ToList();
                    foreach (JProperty item in recList.Children())
                    {
                        var key = item.Name.ToString(); //store the root item here
                        var value = item.Value.ToString();
                        //Do your stuffs
                        for (int i = 0; i < WishCoins.Count; i++)
                        {
                            string coinName = key.ToString();
                            if (coinName.Contains(WishCoins[i].ToString()))
                            {
                                if (coinName.Contains("inr"))
                                {
                                    string coinPricebuy = giottusdata[key]["sell"].ToString();
                                    string coinPricesell = giottusdata[key]["buy"].ToString();
                                    if (coinPricebuy.Contains("."))
                                        coinPricebuy = coinPricebuy.Substring(0, coinPricebuy.IndexOf(".") + 2);
                                    else
                                        coinPricebuy = coinPricebuy + "";
                                    if (coinPricesell.Contains("."))
                                        coinPricesell = coinPricesell.Substring(0, coinPricesell.IndexOf(".") + 2);
                                    else
                                        coinPricesell = coinPricesell + "";
                                    coinName = coinName.Replace("inr", "");
                                    Giottus.Add(coinName + " : ₹ " + coinPricebuy + "   ₹ " + coinPricesell);
                                }
                            }
                        }

                    }

                    Giottus.Sort();
                    var giottusCoin = JsonConvert.SerializeObject(new { Giottus = Giottus });
                    AllGiottusCoins.Add(giottusCoin.ToString());
                    gio = AllGiottusCoins[0].ToString();
                    return gio;
                }
            }
            catch
            {

            }
            return gio;
        }

    }
}
