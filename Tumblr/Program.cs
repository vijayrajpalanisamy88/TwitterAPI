using DontPanic.TumblrSharp;
using DontPanic.TumblrSharp.Client;
using DontPanic.TumblrSharp.OAuth;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Tumblr.NetStandard.Api;
//using TumblrSharp;
//using TumblrSharp.Simple;

class Program
{
    static async Task Main()
    {
        // Your Tumblr API key and secret
        string apiKey = "U6hVjAptIEwN9EsdKy5NMfbVlOphjG7oH5qiUi66P8zoTEyKbR";
        // Tumblr API credentials
        string consumerKey = "U6hVjAptIEwN9EsdKy5NMfbVlOphjG7oH5qiUi66P8zoTEyKbR";
        string consumerSecret = "3lGtKHNev5GnrUfTwPYOy9RHjmHVa5CVnMnC43P2MLzCyGxqjT";
        string accessToken = "akDjwIuJAyvOyjE9mn1xNSCPJ6HE8e7Mwm9yUFJ7O0J7N9u7aq";
        string accessTokenSecret = "ZyTAeocdYFydhi3CrWWR8XdlLnSqHksXg4mluGYGHRGyChGr4B";

    
        // Create Tumblr client with API key, consumer secret, and token
        var tumblrClient = new TumblrClientFactory().Create<TumblrClient>(apiKey, consumerSecret, new Token( consumerKey,consumerSecret));

// Content for the post
var blogName = "cryptotalkiesblog.tumblr.com";
        var caption = "This is a test photo post";
        var imageUrl = "https://example.com/image.jpg"; // Replace with the URL of your image

            //// Make API request to get blog info
        var response = tumblrClient.GetBlogInfoAsync(blogName).Result;
        // Create a text post
        var textPost = new DontPanic.TumblrSharp.Client.TextPost
        {
            Title = "Your Text Post Title",
            Body = "Your Text Post Body",
            Tags = new[] { "tag1", "tag2" }
        };

        // Create a photo post
        var photoPost = new DontPanic.TumblrSharp.Client.PhotoPost
        {
            Type = PostType.Photo,
            Tags = new[] { "tag1", "tag2" },
            SourceUrl = "path_to_your_image.jpg", // Provide the path to your image file
            Caption = "Your Photo Post Caption"
        };

   

        // Make API requests to create posts
        var textPostResponse = await tumblrClient.CreatePostAsync(blogName,  textPost );
        var photoPostResponse = await tumblrClient.CreatePostAsync(blogName,  postData);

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

