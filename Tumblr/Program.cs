using System;
using System.Threading.Tasks;
using DontPanic.TumblrSharp;
using DontPanic.TumblrSharp.Client;
using DontPanic.TumblrSharp.OAuth;
//using TumblrSharp;
//using TumblrSharp.Simple;

class Program
{
    static async Task Main()
    {
        // Your Tumblr API key and secret
        string apiKey = AppSecrets.Get("TUMBLR_API_KEY");
        // Tumblr API credentials
        string consumerKey = AppSecrets.Get("TUMBLR_API_KEY");
        string consumerSecret = AppSecrets.Get("TUMBLR_CONSUMER_SECRET");
        string accessToken = AppSecrets.Get("TUMBLR_ACCESS_TOKEN");
        string accessTokenSecret = AppSecrets.Get("TUMBLR_ACCESS_TOKEN_SECRET");


        // Create Tumblr client with API key, consumer secret, and token
        var tumblrClient = new TumblrClientFactory().Create<TumblrClient>(apiKey, consumerSecret, new Token(consumerKey, consumerSecret));

        // Content for the post
        var blogName = "cryptotalkiesblog.tumblr.com";

        //// Make API request to get blog info
        var response = await tumblrClient.GetBlogInfoAsync(blogName);
        // Create a text post
        PostData textPost = PostData.CreateText(
            body: "Your Text Post Body",
            title: "Your Text Post Title",
            tags: new[] { "tag1", "tag2" });

        // Create a photo post
        PostData photoPost = PostData.CreatePhoto(
            sourceUrl: "path_to_your_image.jpg", // Provide the path to your image file
            caption: "Your Photo Post Caption",
            clickThroughUrl: null,
            tags: new[] { "tag1", "tag2" });



        // Make API requests to create posts
        var textPostResponse = await tumblrClient.CreatePostAsync(blogName, textPost);
        var photoPostResponse = await tumblrClient.CreatePostAsync(blogName, photoPost);

        //// Handle response
        if (response.IsAskEnabled)
        {
            Console.WriteLine("Blog Info:");
            Console.WriteLine($"Title: {response.Title}");
            Console.WriteLine($"Description: {response.Description}");
            Console.WriteLine($"Number of Posts: {response.PostsCount}");
        }
        else
        {
            Console.WriteLine($"Failed to get blog info. Error: {response}");
        }
        // Download image bytes


    }


    static async Task<byte[]> DownloadImage(string imageUrl)
    {
        using (var client = new System.Net.Http.HttpClient())
        {
            return await client.GetByteArrayAsync(imageUrl);
        }
    }
}

