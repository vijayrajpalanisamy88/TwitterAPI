using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.IO;

namespace CryptoTalkiesWeb
{

    class Program
    {
        static async Task Main(string[] args)
        {
            // The URL of the image you want to download
            string imageUrl = "https://crypto.snapi.dev/images/v1/i/x/crypto14-468292.jpg";
            // Download the image
            byte[] imageBytes = await ImageDownloader.DownloadImageAsync(imageUrl);

            // FTP server details
            string ftpServer = "160.153.155.177";
            string ftpUsername = "ph10514681701";
            string ftpPassword = "Crypto@1234";

            // Remote file path on the FTP server
            string remoteFilePath = "ftp://160.153.155.177/httpdocs/index/img/blog/downloaded-ima2.jpg";

            // Upload the image to the FTP server
            FTPUploader uploader = new FTPUploader(ftpServer, ftpUsername, ftpPassword);
            uploader.UploadFile(imageBytes, remoteFilePath);

            // Generate the URL to access the image
            string domain = "https://cryptotalkies.net";
            string imageUrlPath = "ftp://160.153.155.177/httpdocs/index/img/public_html/blog/downloaded-ima2.jpg";
            string fullImageUrl = domain + "/httpdocs/index/img/public_html/blog/downloaded-ima2.jpg";

            // Output the URL
            Console.WriteLine("Image URL: " + fullImageUrl);
        }

        static async Task DownloadFileAsync(string fileUrl, string localFilePath)
        {
            try
            {
                // Create an HttpClient instance
                using (HttpClient client = new HttpClient())
                {
                    // Send a GET request to the URL and get the response
                    HttpResponseMessage response = await client.GetAsync(fileUrl);

                    // Check if the request was successful
                    if (response.IsSuccessStatusCode)
                    {
                        // Get the content of the response as a byte array
                        byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();

                        // Write the byte array to a local file
                        File.WriteAllBytes(localFilePath, fileBytes);
                    }
                    else
                    {
                        Console.WriteLine($"Failed to download file. Status code: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }

}
