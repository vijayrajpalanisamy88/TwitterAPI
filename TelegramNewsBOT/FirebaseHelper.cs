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


        public async Task<List<CoinNewsData>> GetAllCoin()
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
                }).Where(n => DateTime.ParseExact(n.date, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture) > DateTime.Now.AddMinutes(-20)).Distinct().ToList();

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }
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

                }).Where(n => DateTime.ParseExact(n.ListDateTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture) > DateTime.Now.AddMinutes(-5)).OrderByDescending(c => DateTime.ParseExact(c.ListDateTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();
                ar = ch;
                //ar.Reverse();
                return ar;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<AllArticle>> GetAllCoinNews()
        {
            List<AllArticle> ar = new List<AllArticle>();
            try
            {
                var ch = (await firebaseCoinNews
                .Child("DailyCoinAnalysis")
                .OnceAsync<AllArticle>()).Select(item => new AllArticle
                {
                    coinname = item.Object.coinname,
                    tick = item.Object.tick,
                    sentimentscore = item.Object.sentimentscore
                }).Where(n =>  !n.tick.Contains("BTC")).Distinct().ToList(); 

                return ar = ch;

            }
            catch (Exception ex)
            {
                return ar;
            }
        }

        public async Task<List<CoinNewsData>> GetAllCoinBasedNews()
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
                }).Where(n => !n.tickers.Contains("BTC")).Distinct().ToList(); 
                var bar = ch.GroupBy(x => x.title).Select(x => x.First()).ToList();
                return ar = bar;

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
                }).ToList().OrderByDescending(c => DateTime.ParseExact(c.PublishedAt, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)).ToList();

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

    }
}
