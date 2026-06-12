using Firebase.Database;
using Firebase.Database.Query;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using JsonException = System.Text.Json.JsonException;

namespace CryptoTalkiesFirebaseUpdateService
{
    public class Source
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class FearAndGreedDataItem
    {
        public string Value { get; set; }
        public string ValueClassification { get; set; }
        public string Timestamp { get; set; }
       
    }

    public class Article
    {
        public Source Source { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string UrlToImage { get; set; }
        public string PublishedAt { get; set; }
        public String Content { get; set; }
        public string Sentiment { get; set; }
        public string SentimentColor { get; set; }
    }

    public class Datum
    {
        public string news_url { get; set; }
        public string image_url { get; set; }
        public string title { get; set; }
        public string text { get; set; }
        public string source_name { get; set; }
        public DateTime date { get; set; }
        public List<string> topics { get; set; }
        public string sentiment { get; set; }
        public string SentimentColor { get; set; }
        public string type { get; set; }
    }

    public class Root
    {
        public List<Datum> data { get; set; }
    }

    public class SentiDatum
    {
        public string news_url { get; set; }
        public string image_url { get; set; }
        public string title { get; set; }
        public string SentimentColor { get; set; }
        public string text { get; set; }
        public string source_name { get; set; }
        public DateTime date { get; set; }
        public List<string> topics { get; set; }
        public string sentiment { get; set; }
        public string type { get; set; }

        public string getTicker { get; set; }
        public List<string> tickers { get; set; }
    }

    public class SentiDatumRoot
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

        public string getTicker { get; set; }
        public List<string> tickers { get; set; }
    }

    public class SentiRoot
    {
        public List<SentiDatum> data { get; set; }
    }

    public class AllArticle
    {
        internal object tcolor;
        public int totalmentions { get; set; }
        public int positivementions { get; set; }
        public int negativementions { get; set; }
        public int neutralmentions { get; set; }
        public string tick { get; set; }
        public string coinname { get; set; }
        public double sentimentscore { get; set; }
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
    }

    public class Data
    {
        public List<All> all { get; set; }
    }

    public class CoinNewsRoot
    {
        public List<CoinDatum> data { get; set; }
    }

    public class CoinRoot
    {
        public Data data { get; set; }
    }

    public class CoinDatum
    {
        public string news_url { get; set; }
        public string image_url { get; set; }
        public string title { get; set; }
        public string text { get; set; }
        public string source_name { get; set; }
        public string date { get; set; }
        public List<string> topics { get; set; }
        public string sentiment { get; set; }
        public string type { get; set; }
        public List<string> tickers { get; set; }
    }

    public class EventDatum
    {
        public string event_name { get; set; }
        public string event_text { get; set; }
        public string event_id { get; set; }
        public int news_items { get; set; }
        public string date { get; set; }
        public List<string> tickers { get; set; }
    }

    public class EventRoot
    {
        public List<EventDatum> data { get; set; }
        public int total_pages { get; set; }
    }


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class EventNewsDa
    {
        public string title { get; set; }
        public string news_url { get; set; }
        public string image_url { get; set; }
        public string text { get; set; }
        public string sentiment { get; set; }
        public string type { get; set; }
        public string source_name { get; set; }
        public string date { get; set; }
        public List<string> tickers { get; set; }
        public List<string> topics { get; set; }
    }

    public class EventNewsRoot
    {
        public List<EventNewsDa> data { get; set; }
    }

    internal class Program
    {
        FirebaseClient firebaseRealtimeDB = new FirebaseClient("https://cryptotalkies-b49a9-default-rtdb.firebaseio.com/");

        public string FearGreedName { get; private set; }
        public List<FearAndGreedDataItem> Data { get; private set; }



        static async Task Main(string[] args)
        {
            Program obj = new Program();

            //Crypto Talkies News Page Method
            //await obj.AddCryptoNews();

            //Crypto Talkies Heading Method
            //await obj.AddCryptoHeading();

            //Fear&GreedIndex Method
            //await obj.AddCryptoIndex();

            //Sentiment Analysis Method
            //await obj.AddCryptoWeeklyTrend();
            //await obj.AddCryptoMonthlyTrend();
            //await obj.AddCryptoQuaterlyTrend()

            //Crypto Glossary Method - NA

            //Hot Trending Topics Method

            //await obj.AddMetaverseNews();
            //await obj.AddWeb3News();
            //await obj.AddNFTNews();


            //Coin Score Method

            //await obj.AddCryptoSentimentToday();
            //await obj.AddCryptoSentimentNewsToday();
            //await obj.AddCryptoSentimentWeekly();
            //await obj.AddCryptoSentimentNewsWeekly();
            //await obj.AddCryptoSentimentMonthly();
            //await obj.AddCryptoSentimentNewsMonthly();


            //New Coin Listing Method


            //CryptoTube Method
            //await obj.AddCryptoGeneralNews();
            //await obj.AddCryptoAllNews();


            //User Info Method


            //Events 
             // await obj.AddCryptoAllEventsDate();
             // await obj.AddCryptoAllEventsNews();

        }

        #region Crypto Talkies News
        public async Task AddCryptoNews()
        {

            string url = "https://cryptonews-api.com/api/v1/category?section=alltickers&items=20&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6&type=article";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result;

                    var Cryptoarti = JsonConvert.DeserializeObject<Root>(contents);
                    foreach (var Topartic in Cryptoarti.data)
                    {

                        if (Topartic.title != null && Topartic.text != null)
                        {

                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "#00b33c";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "#cc0000";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "#ffffff";

                            try
                            {
                                await firebaseRealtimeDB
                             .Child("News")
                              .PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = "https://cryptotalkies.net/assets/logo.png", Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = "https://cryptotalkies.net/", Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                                //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });



                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }

                }
            }

        }
        #endregion

        #region Crypto Talkies Heading 

        public async Task AddCryptoHeading()
        {

            string url = "https://cryptonews-api.com/api/v1/category?section=alltickers&items=20&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6&type=article";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result;

                    var Cryptoarti = JsonConvert.DeserializeObject<Root>(contents);
                    foreach (var Topartic in Cryptoarti.data)
                    {

                        if (Topartic.title != null && Topartic.text != null)
                        {

                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "#00b33c";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "#cc0000";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "#ffffff";

                            try
                            {
                                await firebaseRealtimeDB
                             .Child("Heading")
                              .PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = "https://cryptotalkies.net/assets/logo.png", Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = "https://cryptotalkies.net/", Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                                //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }

                        }
                    }

                }
            }

        }

        #endregion

        #region Fear & Greed index value

        public async Task AddCryptoIndex()
        {

            try
            {
                string url = "https://api.alternative.me/fng/?limit=1&date_format=us";

                // Create HttpClient instance
                using (var httpClient = new HttpClient())
                {
                    // Make the GET request
                    HttpResponseMessage response = await httpClient.GetAsync(url);

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the JSON response as a string
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse the JSON response using System.Text.Json
                    var jsonDocument = JsonDocument.Parse(jsonResponse);

                    // Access the desired value
                    JsonElement root = jsonDocument.RootElement;
                    string name = root.GetProperty("name").GetString();
                    string value = root.GetProperty("data")[0].GetProperty("value").GetString();
                    string valueClassification = root.GetProperty("data")[0].GetProperty("value_classification").GetString();
                    string timestamp = root.GetProperty("data")[0].GetProperty("timestamp").GetString();


                    try
                    {
                        await firebaseRealtimeDB
                     .Child("Index")
                      .PostAsync(new FearAndGreedDataItem() { Timestamp = timestamp, Value = value, ValueClassification = valueClassification });
                        //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    // Display the result
                    Console.WriteLine($"Name: {name}");
                    Console.WriteLine($"Value: {value}");
                    Console.WriteLine($"Value Classification: {valueClassification}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error parsing JSON: {ex.Message}");
            }
        }
        #endregion

        #region Sentiment Trend Analysis
        public async Task AddCryptoWeeklyTrend()
        {

            try
            {
                string url = "https://api.alternative.me/fng/?limit=7&date_format=us";

                // Create HttpClient instance
                using (var httpClient = new HttpClient())
                {
                    // Make the GET request
                    HttpResponseMessage response = await httpClient.GetAsync(url);

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the JSON response as a string
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse the JSON response using System.Text.Json
                    var jsonDocument = JsonDocument.Parse(jsonResponse);

                    // Access the desired value
                    JsonElement root = jsonDocument.RootElement;
                    
                    // Extract the values from the JSON data and initialize the properties
                    FearGreedName = root.GetProperty("name").GetString();
                    Data = new List<FearAndGreedDataItem>();

                    var dataArray = root.GetProperty("data");
                    foreach (var dataElement in dataArray.EnumerateArray())
                    {
                        FearAndGreedDataItem item = new FearAndGreedDataItem
                        {
                            Value = dataElement.GetProperty("value").GetString(),
                            ValueClassification = dataElement.GetProperty("value_classification").GetString(),
                            Timestamp = dataElement.GetProperty("timestamp").GetString(),
                        };

                        // Optional: If you want to convert the timestamp string to DateTime
                        // You can parse it using a specific date format, for example:
                        DateTime.TryParseExact(
                            item.Timestamp,
                            "MM-dd-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime parsedDate
                        );

                        // Now 'parsedDate' contains the converted DateTime value, or you can use 'item.Timestamp' as it is.


                        Data.Add(item);

                     
                        // Display the result

                    }
                    foreach (var d in Data)
                    {
                        try
                        {
                            await firebaseRealtimeDB
                         .Child("Analysis").Child("Weekly")
                          .PostAsync(new FearAndGreedDataItem() { Timestamp = d.Timestamp, Value = d.Value, ValueClassification = d.ValueClassification });
                            //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);

                        }
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error parsing JSON: {ex.Message}");
            }
        }
        public async Task AddCryptoMonthlyTrend()
        {

            try
            {
                string url = "https://api.alternative.me/fng/?limit=30&date_format=us";

                // Create HttpClient instance
                using (var httpClient = new HttpClient())
                {
                    // Make the GET request
                    HttpResponseMessage response = await httpClient.GetAsync(url);

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the JSON response as a string
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse the JSON response using System.Text.Json
                    var jsonDocument = JsonDocument.Parse(jsonResponse);

                    // Access the desired value
                    JsonElement root = jsonDocument.RootElement;

                    // Extract the values from the JSON data and initialize the properties
                    FearGreedName = root.GetProperty("name").GetString();
                    Data = new List<FearAndGreedDataItem>();

                    var dataArray = root.GetProperty("data");
                    foreach (var dataElement in dataArray.EnumerateArray())
                    {
                        FearAndGreedDataItem item = new FearAndGreedDataItem
                        {
                            Value = dataElement.GetProperty("value").GetString(),
                            ValueClassification = dataElement.GetProperty("value_classification").GetString(),
                            Timestamp = dataElement.GetProperty("timestamp").GetString(),
                        };

                        // Optional: If you want to convert the timestamp string to DateTime
                        // You can parse it using a specific date format, for example:
                        DateTime.TryParseExact(
                            item.Timestamp,
                            "MM-dd-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime parsedDate
                        );

                        // Now 'parsedDate' contains the converted DateTime value, or you can use 'item.Timestamp' as it is.


                        Data.Add(item);


                        // Display the result

                    }
                    foreach (var d in Data)
                    {
                        try
                        {
                            await firebaseRealtimeDB
                         .Child("Analysis").Child("Monthly")
                          .PostAsync(new FearAndGreedDataItem() { Timestamp = d.Timestamp, Value = d.Value, ValueClassification = d.ValueClassification });
                            //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);

                        }
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error parsing JSON: {ex.Message}");
            }
        }
        public async Task AddCryptoQuaterlyTrend()
        {

            try
            {
                string url = "https://api.alternative.me/fng/?limit=90&date_format=us";

                // Create HttpClient instance
                using (var httpClient = new HttpClient())
                {
                    // Make the GET request
                    HttpResponseMessage response = await httpClient.GetAsync(url);

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the JSON response as a string
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Parse the JSON response using System.Text.Json
                    var jsonDocument = JsonDocument.Parse(jsonResponse);

                    // Access the desired value
                    JsonElement root = jsonDocument.RootElement;

                    // Extract the values from the JSON data and initialize the properties
                    FearGreedName = root.GetProperty("name").GetString();
                    Data = new List<FearAndGreedDataItem>();

                    var dataArray = root.GetProperty("data");
                    foreach (var dataElement in dataArray.EnumerateArray())
                    {
                        FearAndGreedDataItem item = new FearAndGreedDataItem
                        {
                            Value = dataElement.GetProperty("value").GetString(),
                            ValueClassification = dataElement.GetProperty("value_classification").GetString(),
                            Timestamp = dataElement.GetProperty("timestamp").GetString(),
                        };

                        // Optional: If you want to convert the timestamp string to DateTime
                        // You can parse it using a specific date format, for example:
                        DateTime.TryParseExact(
                            item.Timestamp,
                            "MM-dd-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime parsedDate
                        );

                        // Now 'parsedDate' contains the converted DateTime value, or you can use 'item.Timestamp' as it is.


                        Data.Add(item);


                        // Display the result

                    }
                    foreach (var d in Data)
                    {
                        try
                        {
                            await firebaseRealtimeDB
                         .Child("Analysis").Child("Quaterly")
                          .PostAsync(new FearAndGreedDataItem() { Timestamp = d.Timestamp, Value = d.Value, ValueClassification = d.ValueClassification });
                            //.PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = Topartic.image_url, Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);

                        }
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error parsing JSON: {ex.Message}");
            }
        }
        #endregion

        #region Trending Topics
        public async Task AddWeb3News()
        {


            //List<string> alltime = new List<string>();
            string web3 = "https://cryptonews-api.com/api/v1/category?section=alltickers&search=Web3&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(web3);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Crypto = JsonConvert.DeserializeObject<SentiRoot>(contents);

                        foreach (var Topartic in Crypto.data)
                        {
                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "#00b33c";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "#cc0000";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "#ffffff";


                            string getAlltickers = string.Join(",", Topartic.tickers);



                            try
                            {
                                if (getAlltickers.Length > 0)
                                {
                                    await firebaseRealtimeDB
                                 .Child("TrendingTopics").Child("Web3")
                                 .PostAsync(new SentiDatumRoot { getTicker = getAlltickers, text = Topartic.text.ToString(), image_url = "https://cryptotalkies.net/assets/logo.png", title = Topartic.title, source_name = Topartic.source_name, news_url = "https://cryptotalkies.net/", date = Topartic.date.ToString("dd-MM-yyyy HH:mm:ss"), sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });

                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }
        public async Task AddMetaverseNews()
        {

            //List<string> alltime = new List<string>();
            string meta = "https://cryptonews-api.com/api/v1/category?section=alltickers&search=Metaverse&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";


            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(meta);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Crypto = JsonConvert.DeserializeObject<SentiRoot>(contents);

                        foreach (var Topartic in Crypto.data)
                        {
                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "#00b33c";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "#cc0000";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "#ffffff";

                            string getAlltickers = string.Join(",", Topartic.tickers);


                            try
                            {
                                if (getAlltickers.Length > 0)
                                {

                                    await firebaseRealtimeDB
                                    .Child("TrendingTopics").Child("Metaverse")
                                   .PostAsync(new SentiDatumRoot { getTicker = getAlltickers, text = Topartic.text.ToString(), image_url = "https://cryptotalkies.net/assets/logo.png", title = Topartic.title, source_name = Topartic.source_name, news_url = "https://cryptotalkies.net/", date = Topartic.date.ToString("dd-MM-yyyy HH:mm:ss"), sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });

                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }
        public async Task AddNFTNews()
        {
          
            //List<string> alltime = new List<string>();
            string nft = "https://cryptonews-api.com/api/v1/category?section=alltickers&search=NFT&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";


            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(nft);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Crypto = JsonConvert.DeserializeObject<SentiRoot>(contents);

                        foreach (var Topartic in Crypto.data)
                        {
                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "#00b33c";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "#cc0000";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "#ffffff";

                            string getAlltickers = string.Join(",", Topartic.tickers);


                            try
                            {
                                if (getAlltickers.Length > 0)
                                {

                                    await firebaseRealtimeDB
                                    .Child("TrendingTopics").Child("NFT")
                                    .PostAsync(new SentiDatumRoot { getTicker = getAlltickers, text = Topartic.text.ToString(), image_url = "https://cryptotalkies.net/assets/logo.png", title = Topartic.title, source_name = Topartic.source_name, news_url = "https://cryptotalkies.net/", date = Topartic.date.ToString("dd-MM-yyyy HH:mm:ss"), sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });

                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }
        #endregion

        #region Daily Coin Score & News 

        public async Task AddCryptoSentimentToday()
        {

            List<string> alltime = new List<string>();
            string today = "https://cryptonews-api.com/api/v1/top-mention?&date=today&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";
            alltime.Add(today);

            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri(today);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Cryptoarti = JsonConvert.DeserializeObject<CoinRoot>(contents);
                        foreach (var Topartic in Cryptoarti.data.all)
                        {
                            try
                            {
                                await firebaseRealtimeDB
                                .Child("CoinScore").Child("Today").Child("CoinSentimentScore")
                               .PostAsync(new AllArticle() { coinname = Topartic.name.ToString(), tick = Topartic.ticker, totalmentions = Topartic.total_mentions, positivementions = Topartic.positive_mentions, negativementions = Topartic.negative_mentions, neutralmentions = Topartic.neutral_mentions, sentimentscore = Topartic.sentiment_score });
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        public async Task AddCryptoSentimentNewsToday()
        {
            
            List<string> coinNames = new List<string>();

            var ch = (await firebaseRealtimeDB
               .Child("CoinScore").Child("Today").Child("CoinSentimentScore")
               .OnceAsync<AllArticle>()).Select(item => new AllArticle
               {
                   tick = item.Object.tick
               }).ToList().OrderBy(c => c.coinname).ToList();


            for (int i = 0; i < ch.Count; i++)
            {
                coinNames.Add(ch[i].tick.ToString());
            }


            for (int n = 0; n < coinNames.Count; n++)
            {
                string CoinNews = "https://cryptonews-api.com/api/v1?tickers=" + coinNames[n].ToString() + "&date=today&type=article&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

                try
                {
                    using (var client = new HttpClient())
                    {

                        client.BaseAddress = new Uri(CoinNews);
                        HttpResponseMessage response = client.GetAsync("").Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var contents = response.Content.ReadAsStringAsync().Result;

                            var Cryptoarti = JsonConvert.DeserializeObject<CoinNewsRoot>(contents);
                            foreach (var Topartic in Cryptoarti.data)
                            {
                                try
                                {
                                    await firebaseRealtimeDB
                                    .Child("CoinScore").Child("Today").Child("CoinSentimentNews")
                                   .PostAsync(new CoinDatum() { tickers = Topartic.tickers, image_url = "https://cryptotalkies.net/assets/logo.png", news_url = "https://cryptotalkies.net/", title = Topartic.title, text = Topartic.text, source_name = Topartic.source_name, sentiment = Topartic.sentiment, date = Convert.ToDateTime(Topartic.date).ToString("dd-MM-yyyy HH:mm:ss") });
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }


        }

        public async Task AddCryptoSentimentWeekly()
        {

            List<string> alltime = new List<string>();
            string today = "https://cryptonews-api.com/api/v1/top-mention?&date=last7days&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";
            alltime.Add(today);

            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri(today);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Cryptoarti = JsonConvert.DeserializeObject<CoinRoot>(contents);
                        foreach (var Topartic in Cryptoarti.data.all)
                        {
                            try
                            {
                                await firebaseRealtimeDB
                                .Child("CoinScore").Child("Weekly").Child("CoinSentimentScore")
                               .PostAsync(new AllArticle() { coinname = Topartic.name.ToString(), tick = Topartic.ticker, totalmentions = Topartic.total_mentions, positivementions = Topartic.positive_mentions, negativementions = Topartic.negative_mentions, neutralmentions = Topartic.neutral_mentions, sentimentscore = Topartic.sentiment_score });
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        public async Task AddCryptoSentimentNewsWeekly()
        {

            List<string> coinNames = new List<string>();

            var ch = (await firebaseRealtimeDB
               .Child("CoinScore").Child("Weekly").Child("CoinSentimentScore")
               .OnceAsync<AllArticle>()).Select(item => new AllArticle
               {
                   tick = item.Object.tick
               }).ToList().OrderBy(c => c.coinname).ToList();


            for (int i = 0; i < ch.Count; i++)
            {
                coinNames.Add(ch[i].tick.ToString());
            }


            for (int n = 0; n < coinNames.Count; n++)
            {
                string CoinNews = "https://cryptonews-api.com/api/v1?tickers=" + coinNames[n].ToString() + "&date=last7days&type=article&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

                try
                {
                    using (var client = new HttpClient())
                    {

                        client.BaseAddress = new Uri(CoinNews);
                        HttpResponseMessage response = client.GetAsync("").Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var contents = response.Content.ReadAsStringAsync().Result;

                            var Cryptoarti = JsonConvert.DeserializeObject<CoinNewsRoot>(contents);
                            foreach (var Topartic in Cryptoarti.data)
                            {
                                try
                                {
                                    await firebaseRealtimeDB
                                    .Child("CoinScore").Child("Weekly").Child("CoinSentimentNews")
                                   .PostAsync(new CoinDatum() { tickers = Topartic.tickers, image_url = "https://cryptotalkies.net/assets/logo.png", news_url = "https://cryptotalkies.net/", title = Topartic.title, text = Topartic.text, source_name = Topartic.source_name, sentiment = Topartic.sentiment, date = Convert.ToDateTime(Topartic.date).ToString("dd-MM-yyyy HH:mm:ss") });
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }


        }

        public async Task AddCryptoSentimentMonthly()
        {

            List<string> alltime = new List<string>();
            string today = "https://cryptonews-api.com/api/v1/top-mention?&date=last30days&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";
            alltime.Add(today);

            try
            {
                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri(today);
                    HttpResponseMessage response = client.GetAsync("").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var contents = response.Content.ReadAsStringAsync().Result;

                        var Cryptoarti = JsonConvert.DeserializeObject<CoinRoot>(contents);
                        foreach (var Topartic in Cryptoarti.data.all)
                        {
                            try
                            {
                                await firebaseRealtimeDB
                                .Child("CoinScore").Child("Monthly").Child("CoinSentimentScore")
                               .PostAsync(new AllArticle() { coinname = Topartic.name.ToString(), tick = Topartic.ticker, totalmentions = Topartic.total_mentions, positivementions = Topartic.positive_mentions, negativementions = Topartic.negative_mentions, neutralmentions = Topartic.neutral_mentions, sentimentscore = Topartic.sentiment_score });
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        public async Task AddCryptoSentimentNewsMonthly()
        {

            List<string> coinNames = new List<string>();

            var ch = (await firebaseRealtimeDB
               .Child("CoinScore").Child("Monthly").Child("CoinSentimentScore")
               .OnceAsync<AllArticle>()).Select(item => new AllArticle
               {
                   tick = item.Object.tick
               }).ToList().OrderBy(c => c.coinname).ToList();


            for (int i = 0; i < ch.Count; i++)
            {
                coinNames.Add(ch[i].tick.ToString());
            }


            for (int n = 0; n < coinNames.Count; n++)
            {
                string CoinNews = "https://cryptonews-api.com/api/v1?tickers=" + coinNames[n].ToString() + "&date=last30days&type=article&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

                try
                {
                    using (var client = new HttpClient())
                    {

                        client.BaseAddress = new Uri(CoinNews);
                        HttpResponseMessage response = client.GetAsync("").Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var contents = response.Content.ReadAsStringAsync().Result;

                            var Cryptoarti = JsonConvert.DeserializeObject<CoinNewsRoot>(contents);
                            foreach (var Topartic in Cryptoarti.data)
                            {
                                try
                                {
                                    await firebaseRealtimeDB
                                    .Child("CoinScore").Child("Monthly").Child("CoinSentimentNews")
                                   .PostAsync(new CoinDatum() { tickers = Topartic.tickers, image_url = "https://cryptotalkies.net/assets/logo.png", news_url = "https://cryptotalkies.net/", title = Topartic.title, text = Topartic.text, source_name = Topartic.source_name, sentiment = Topartic.sentiment, date = Convert.ToDateTime(Topartic.date).ToString("dd-MM-yyyy HH:mm:ss") });
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }


        }


        #endregion

        #region Crypto Tube 
        public async Task AddCryptoGeneralNews()
        {
            
            string url = "https://cryptonews-api.com/api/v1/category?section=general&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6&type=video";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result;

                    var Cryptoarti = JsonConvert.DeserializeObject<Root>(contents);
                    foreach (var Topartic in Cryptoarti.data)
                    {
                        if (Topartic.sentiment == "Positive")
                            Topartic.SentimentColor = "Green";
                        if (Topartic.sentiment == "Negative")
                            Topartic.SentimentColor = "Red";
                        if (Topartic.sentiment == "Neutral")
                            Topartic.SentimentColor = "White";

                        await firebaseRealtimeDB
                     .Child("Video")
                     .PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = "https://cryptotalkies.net/assets/logo.png", Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, PublishedAt = Topartic.date.ToString("dd-MM-yyyy HH:mm:ss"), Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });
                    }

                }
            }



        }
        public async Task AddCryptoAllNews()
        {
            
            string url = "https://cryptonews-api.com/api/v1/category?section=alltickers&items=50&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6&type=video";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result;

                    var Cryptoarti = JsonConvert.DeserializeObject<Root>(contents);
                    foreach (var Topartic in Cryptoarti.data)
                    {

                        if (Topartic.text != null)
                        {

                            if (Topartic.sentiment == "Positive")
                                Topartic.SentimentColor = "Green";
                            if (Topartic.sentiment == "Negative")
                                Topartic.SentimentColor = "Red";
                            if (Topartic.sentiment == "Neutral")
                                Topartic.SentimentColor = "White";

                            await firebaseRealtimeDB
                         .Child("Video")
                         .PostAsync(new Article() { Content = Topartic.text.ToString(), UrlToImage = "https://cryptotalkies.net/assets/logo.png", Title = Topartic.title, Author = Topartic.source_name, Description = Topartic.text, Url = Topartic.news_url, PublishedAt = Topartic.date.ToString("dd-MM-yyyy HH:mm:ss"), Sentiment = Topartic.sentiment, SentimentColor = Topartic.SentimentColor });


                        }
                    }

                }
            }
        }
        #endregion

        #region Events
        public async Task AddCryptoAllEventsDate()
        {

            string url = "https://cryptonews-api.com/api/v1/events?&items=100&page=10&date=last30days&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result;

                    var Cryptoarti = JsonConvert.DeserializeObject<EventRoot>(contents);
                    foreach (var Topartic in Cryptoarti.data)
                    {

                        if (Topartic != null)
                        {
                            await firebaseRealtimeDB
                         .Child("Events").Child("EventbyDate")
                         .PostAsync(new EventDatum() { date = Convert.ToDateTime(Topartic.date).ToString("dd-MM-yyyy"), event_id = Topartic.event_id,  event_name = Topartic.event_name, event_text = Topartic.event_text, news_items = Topartic.news_items, tickers = Topartic.tickers });


                        }
                    }

                }
            }
        }
        public async Task AddCryptoAllEventsNews()
        {

            List<string> getEventNews = new List<string>();

            var ch = (await firebaseRealtimeDB
               .Child("Events").Child("EventbyDate")
               .OnceAsync<EventDatum>()).Select(item => new EventDatum
               {
                   event_id = item.Object.event_id
               }).ToList().OrderBy(c => c.date).ToList();


            for (int i = 0; i < ch.Count; i++)
            {
                getEventNews.Add(ch[i].event_id.ToString());
            }
                                           

            for (int n = 0; n < getEventNews.Count; n++)
            {
                string CoinNews = "https://cryptonews-api.com/api/v1/events?&items=50&page=1&&eventid=" + getEventNews[n].ToString() + "&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

                try
                {
                    using (var client = new HttpClient())
                    {

                        client.BaseAddress = new Uri(CoinNews);
                        HttpResponseMessage response = client.GetAsync("").Result;
                        if (response.IsSuccessStatusCode)
                        {
                            var contents = response.Content.ReadAsStringAsync().Result;

                            var Cryptoarti = JsonConvert.DeserializeObject<EventNewsRoot>(contents);
                            foreach (var Topartic in Cryptoarti.data)
                            {
                                try
                                {
                                    await firebaseRealtimeDB
                                    .Child("Events").Child("EventbyNews")
                                   .PostAsync(new EventNewsDa() { title = Topartic.title, text = Topartic.text, date = Convert.ToDateTime(Topartic.date).ToString("dd-MM-yyyy"), sentiment = Topartic.sentiment, image_url = "https://cryptotalkies.net/assets/logo.png", news_url = "https://cryptotalkies.net/", tickers = Topartic.tickers, topics = Topartic.topics, type = Topartic.type });
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {

                }
            }


        }
        #endregion

    }
}
