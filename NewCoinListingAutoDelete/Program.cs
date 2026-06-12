using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewCoinListingAutoDelete
{
    public class CoinListingClass
    {
        public string ListingExchangeName { get; set; }
        public string ListingCoinName { get; set; }
        public string staticContent { get; set; }
        public string ListDateTime { get; set; }
        public string ListingCoinLink { get; set; }
        public string AboutCoin { get; set;}

        public string CoinIconURL { get; set; }
        public string CoinIconURL64  { get; set; }
        public string CoinPrice { get; set; }
        public string ExchangeIconURL { get; set; }


    }
    internal class Program
    {
        FirebaseClient firebaseCoinListing = new FirebaseClient("https://ctcoinlistingalert-default-rtdb.firebaseio.com/");


        static async Task Main(string[] args)
        {

            var program = new Program();
            await program.TrimAndFetchNewCoinListing();


        }


        public async Task<List<CoinListingClass>> TrimAndFetchNewCoinListing()
        {
            List<CoinListingClass> ar = new List<CoinListingClass>();

            try
            {
                // Fetch all records
                var allRecords = (await firebaseCoinListing
                    .Child("NewCoinListing")
                    .OnceAsync<CoinListingClass>())
                    .Select(item => new
                    {
                        Key = item.Key,
                        Data = new CoinListingClass
                        {
                            ListingExchangeName = item.Object.ListingExchangeName,
                            ListingCoinName = item.Object.ListingCoinName,
                            staticContent = item.Object.staticContent,
                            ListDateTime = item.Object.ListDateTime,
                            ListingCoinLink = item.Object.ListingCoinLink,
                            AboutCoin = item.Object.AboutCoin,
                            CoinIconURL = item.Object.CoinIconURL,
                            CoinIconURL64 = item.Object.CoinIconURL64,
                            CoinPrice= item.Object.CoinPrice,
                            ExchangeIconURL = item.Object.ExchangeIconURL 
                            
                        }
                    })
                    .ToList();

                // Sort records by ListDateTime in descending order
                var sortedRecords = allRecords
                    .OrderByDescending(item => DateTime.ParseExact(item.Data.ListDateTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture))
                    .ToList();

                // Keep only the last 50 records
                var recordsToKeep = sortedRecords.Take(50).ToList();
                var recordsToDelete = sortedRecords.Skip(50).ToList();

                var Records = recordsToKeep
                    .OrderByDescending(item => DateTime.ParseExact(item.Data.ListDateTime, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture))
                    .ToList();

               
                // Delete extra records
                foreach (var record in Records)
                {
                    await firebaseCoinListing
                        .Child("NewCoinListing")
                        .Child(record.Key)
                        .DeleteAsync();
                    Console.WriteLine($"Deleted record: {record.Key}");
                }

                foreach (var record in Records)
                {
                    // Generate a new key for reinsertion
                    var newRecord = await firebaseCoinListing
                        .Child("NewCoinListing")
                        .PostAsync(record.Data);

                    Console.WriteLine($"Reinserted record: {newRecord.Key}");
                }

                // Return the latest 50 records
                ar = recordsToKeep.Select(item => item.Data).ToList();
                return ar;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return ar;
            }

        }
    }
}
