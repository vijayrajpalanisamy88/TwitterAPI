using Firebase.Database;
using Firebase.Database.Query;
using FirebaseNetAPICSharp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CryptoNewsDigestBlogBot
{
    internal class Program
    {

        FirebaseClient firebaseNews = new FirebaseClient("https://cryptotalkiesblog-default-rtdb.firebaseio.com/");
        FirebaseDB fbdb = new FirebaseDB("https://cryptotalkiesblog-default-rtdb.firebaseio.com/");


        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Datum
        {
            public int id { get; set; }
            public string headline { get; set; }
            public string text { get; set; }
            public string date { get; set; }
        }

        public class Root
        {
            public List<Datum> data { get; set; }
            public int total_pages { get; set; }
        }

        static async Task Main(string[] args)
        {
            Program p = new Program();
            await p.AddCryptoDigest();
        }
        public async Task AddCryptoDigest()
        {
            // fbdb.Delete();
            string url = "https://cryptonews-api.com/api/v1/sundown-digest?page=1&items=1&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";

           // string url = "https://cryptonews-api.com/api/v1/sundown-digest?page=1&items=100&token=g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                //https://api.xxx.com/v1/profile"/"

                HttpResponseMessage response = client.GetAsync("").Result;
                if (response.IsSuccessStatusCode)
                {
                    var contents = response.Content.ReadAsStringAsync().Result.ToString();

                    // Deserialize the JSON into C# objects
                    Root root = JsonConvert.DeserializeObject<Root>(contents);
                    root.data.Reverse();
                    // Access the data
                    foreach (var eventData in root.data)
                    {
                        string getDate = eventData.date.Substring(0, Math.Min(eventData.date.Length, 10));

                        // Parse the original date string
                        // DateTime eventDate = DateTime.ParseExact(eventData.date, "yyyy-MM-ddTHH:mm:ss.fffffffZ", System.Globalization.CultureInfo.InvariantCulture);


                        // Convert to the desired format
                        //string formattedDate = eventDate.ToString("dd-MM-yyyy");
                        // Parse the date string into a DateTime object

                        string replacedheadline = eventData.headline.Replace("Sundown Digest", "Crypto Talkies");

                        string replacedString = eventData.text.Replace("Sundown Digest", "Crypto Talkies");

                        try
                        {
                            await firebaseNews
                           .Child("Events")
                           .PostAsync(new Datum() { id = eventData.id, date = getDate, text = replacedString, headline = replacedheadline });
                        }
                        catch (Exception ex)
                        {

                        }

                    }

                }
            }



        }
    }
}
