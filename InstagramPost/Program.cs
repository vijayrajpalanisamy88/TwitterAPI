using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using FirebaseHelper;

namespace InstagramPost
{
    public class Program
    {
        private static async Task<List<string>> GetCoinNewsTweetfromFirebaseAsync()
        {
            List<string> tweetlist = new List<string>();
            List<CoinNewsData> ar = new List<CoinNewsData>();
            FirebaseHelper.FirebaseHelper fh = new FirebaseHelper.FirebaseHelper();
            ar = await fh.GetAllCoinNews();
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
        //    string accessToken = "REDACTED";

        //    string access = "REDACTED";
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
            List<string> getData = await GetCoinNewsTweetfromFirebaseAsync();
            string apiVersion = "v17.0";
            string igUserId = "319037010703846";
            string imageUrl = getData[1];
            bool isCarouselItem = false;
            string caption = getData[0];
            string accessToken = AppSecrets.Get("FACEBOOK_ACCESS_TOKEN_10");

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
                    using HttpResponseMessage response = await httpClient.PostAsync(requestUrl, null);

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
