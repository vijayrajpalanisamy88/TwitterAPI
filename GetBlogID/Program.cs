using Google.Apis.Auth.OAuth2;
using Google.Apis.Blogger.v3;
using Google.Apis.Blogger.v3.Data;
using Google.Apis.Services;
using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Xml;
using HtmlAgilityPack;
using System.Net.Http;
using System.Linq;

namespace GetBlogID
{
    class Program
    {
        static void Main(string[] args)
        {
            // Replace with your client secret file path
            string clientSecretFilePath = "C:\\Users\\HIIII\\Downloads\\googleapiblogger.json";

            // Replace with your blog ID
            string blogId = "7333101496954814462";

            // Scopes for the Blogger API
            string[] scopes = { BloggerService.Scope.Blogger };

            // Create credentials from the client secret file
            UserCredential credential;
            using (var stream = new FileStream(clientSecretFilePath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.Load(stream).Secrets,
                    scopes,
                    "user",
                    CancellationToken.None
                ).Result;
            }

            // Create the Blogger API service
            var service = new BloggerService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "dailycryptotalkiesnews"
            });

            // Get the blog details
            var blog = service.Blogs.Get(blogId).Execute();

            // Output the blog ID and name
            Console.WriteLine("Blog ID: " + blog.Id);
            Console.WriteLine("Blog Name: " + blog.Name);

            // Get the access token
            string accessToken = credential.Token.AccessToken;
            Console.WriteLine("Access Token: " + accessToken);

            var url = "https://cryptodaily.co.uk/2023/03/bitcoin-price-analysis-lacking-clear-sentiment-7-march-2023";//Paste ur url here  

            WebRequest request = HttpWebRequest.Create(url);

            WebResponse response = request.GetResponse();

            StreamReader reader = new StreamReader(response.GetResponseStream());

            string responseText = reader.ReadToEnd();

            //if your response is in json format just uncomment below line  

            //Response.AddHeader("Content-type", "text/json");  

            System.Net.WebClient wc = new System.Net.WebClient();
            byte[] raw = wc.DownloadData("https://www.cryptopolitan.com/ethereum-price-analysis-2023-03-05-2/");

            string webData = System.Text.Encoding.UTF8.GetString(raw);

            var doc = new HtmlDocument();
            doc.LoadHtml(webData);

            HtmlDocument doc1 = new HtmlDocument();
            doc1.LoadHtml(webData);

            foreach (HtmlNode node in doc1.DocumentNode.SelectNodes("//text()"))
            {
                if (node.InnerText.Length > 600)
                {
                    Console.WriteLine("text=" + node.InnerText);
                }
            }
            var innertext = doc.DocumentNode.InnerText;

            var nodes = doc.DocumentNode.SelectNodes("//a");

            foreach (var item in nodes)
            {
                //var herf = ((HtmlAttribute)item.Attributes.Where(x => x.Name == "href").FirstOrDefault()).Value;
                if (item.InnerHtml.Length > 1000)
                {

                    string conent = item.InnerHtml;
                }
                //innertext = innertext.Replace(item.InnerText, item.InnerText + string.Format("({0})", herf));
                
            }
            Console.Write(responseText);

        }



    }
}
