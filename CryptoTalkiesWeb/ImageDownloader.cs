using System.Net.Http;
using System.Threading.Tasks;

public class ImageDownloader
{
    private static readonly HttpClient client = new HttpClient();

    public static async Task<byte[]> DownloadImageAsync(string imageUrl)
    {
        using HttpResponseMessage response = await client.GetAsync(imageUrl);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync();
    }
}
