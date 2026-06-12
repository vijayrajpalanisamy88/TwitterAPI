using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using InstaSharp;
using FirebaseHelper;
using InstagramApiSharp;
using InstagramApiSharp.API.Builder;
using InstagramApiSharp.Classes;
using InstagramApiSharp.Classes.Android.DeviceInfo;
using InstagramApiSharp.Enums;
using Facebook;
using System.Net.Http.Headers;

namespace InstagramPost
{
    public class Program
    {
        private static List<string> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<CoinNewsData> ar = new List<CoinNewsData>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = (List<CoinNewsData>)fh.GetAllCoinNews().Result;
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

        //static async Task Main(string[] args)
        //{
        //    string accessToken = "EAAIlafnsCZBIBO7oDvdipLO9BahF13kNsLOnSh7xoETch1KODdAuPrrxxoDc6VdZBFIdJZAgk4lNS1AQBh2JT4EFgKndfJrSKDEB5CfbDzzObuDLQbsOMnVoJ2sdZCZAHIcTnb9PQZCiJlSj44Ax7unizzi2Qs7mdZCnv35FVOtercZAa0RZAk5x5VTfMu3xchYWFtafYJKANa74ZCnuROZCGsf4DyMsimblyYe3uRGK1nmmf3p2cfaazE4";

        //    string access = "EAAIlafnsCZBIBO30Y38OtiZAlP0FY3lUWX8q7wahTEdL65jkAjSF6z4WSGnOalY2mathYirkRuF38mzb8yjkALWlExZAv6MQ9mF8ZADZB4ZBZBSGdldYg9KSs8Xb4kWCBXiN1LztMRNzEWNvbvuDoDeBZCsoBeLtUGzfK2WexZAfaWvpmDEKBTY0wsi4VyIPXNbxKvuSKWKMSuzcJMXsZB";
        //    string url = "https://graph.facebook.com/v17.0/208984638375751?access_token=" + access;

        //    using (var httpClient = new HttpClient())
        //    {
        //        try
        //        {
        //            HttpResponseMessage response = await httpClient.GetAsync(url);

        //            // Check response status
        //            if (response.IsSuccessStatusCode)
        //            {
        //                string responseBody = await response.Content.ReadAsStringAsync();
        //                Console.WriteLine("Response content:\n" + responseBody);
        //            }
        //            else
        //            {
        //                Console.WriteLine("Request failed. Status code: " + response.StatusCode);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine("Error: " + ex.Message);
        //        }
        //    }


        //    using (var httpClient = new HttpClient())
        //    {
        //        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        //        List<string> getData = GetCoinNewsTweetfromFirebaseAsync();
        //        // Construct your API request
        //        var content = new MultipartFormDataContent();
        //        content.Headers.ContentType.MediaType = "multipart/form-data";

        //        // Add image content from URL
        //        byte[] imageBytes = await GetImageBytesFromUrl(getData[1]);
        //        var imageContent = new ByteArrayContent(imageBytes);
        //        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        //        content.Add(imageContent, "image", "image.jpg");


        //        // Add caption or other parameters
        //        content.Add(new StringContent(getData[0]), "caption");
        //        content.Add(new StringContent("1"), "user_id");

        //        var response = await httpClient.PostAsync("https://graph.instagram.com/V17.0/crypto_talkies/media", content);

        //        // Handle response
        //        if (response.IsSuccessStatusCode)
        //        {
        //            string responseContent = await response.Content.ReadAsStringAsync();
        //            Console.WriteLine("Post successful: " + responseContent);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Failed to post: " + response.StatusCode);
        //        }
        //    }
        //}

        static async Task Main(string[] args)
        {
            List<string> getData = GetCoinNewsTweetfromFirebaseAsync();
            string apiVersion = "v17.0";
            string igUserId = "319037010703846";
            string imageUrl = getData[1];
            bool isCarouselItem = false;
            string caption = getData[0];
            string locationId = ""; // Optional
            string userTags = ""; // Optional
            string productTags = ""; // Optional
            string accessToken = "EAAEDtsQ2sPsBO5MTs61ONRUrmqqGtiZBWWnr3ndLOauXXhLtrD9H2IPBgS2JNUHKuIt8N5ZBYoZBpIRZB3iSjyOGCVtCqbPU2D73TbDWtrBOvokGrM1nZBXAY8p4BVvOOSG3bhKDYBuZAnn4Vdbl8PPDYQGX9ZBzs6EPTunJgIZAuloJ3jnZBKkPf2xvWvkhAZAslmHivjf8vRGRcjFb6p";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
                // Construct the API request URL
                string requestUrl = $"https://graph.facebook.com/{apiVersion}/{igUserId}/media" +
                    $"?image_url={imageUrl}" +
                    $"&is_carousel_item={isCarouselItem}" +
                    $"&caption={caption}" +
                    $"&access_token={accessToken}";

                try
                {
                    // Perform the POST request
                    HttpResponseMessage response = await httpClient.PostAsync(requestUrl, null);

                    // Handle response
                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine("Post successful: " + responseContent);
                    }
                    else
                    {
                        Console.WriteLine("Failed to post: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
        static async Task<byte[]> GetImageBytesFromUrl(string imageUrl)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    // Download the image bytes from the URL
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(imageUrl);
                    return imageBytes;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error downloading image: {ex.Message}");
                    return null;
                }
            }
        }


    }

}
