using System;
using System.IO;
using System.Net;

public class FTPUploader
{
    private string ftpServer;
    private string ftpUsername;
    private string ftpPassword;

    public FTPUploader(string server, string username, string password)
    {
        ftpServer = server;
        ftpUsername = username;
        ftpPassword = password;
    }

    public void UploadFile(byte[] fileContents, string remoteFilePath)
    {
      // string ftpFullPath = "ftp://" + ftpServer + remoteFilePath;

        string ftpFullPath =  remoteFilePath.TrimStart('/');
        //CreateDirectoryIfNotExists(remoteFilePath);

        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpFullPath);
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

        request.ContentLength = fileContents.Length;

      

        try
        {
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
            }
        }
        catch (WebException ex)
        {
            // Handle specific FTP errors
            if (ex.Response != null)
            {
                FtpWebResponse ftpResponse = (FtpWebResponse)ex.Response;
                Console.WriteLine($"FTP Error: {ftpResponse.StatusCode} - {ftpResponse.StatusDescription}");
            }
            else
            {
                Console.WriteLine($"FTP Error: {ex.Message}");
            }
        }
    }


    private void CreateDirectoryIfNotExists(string directoryPath)
    {
        string ftpFullPath = directoryPath;

        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpFullPath);
        request.Method = WebRequestMethods.Ftp.MakeDirectory;
        request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                                     
        try
        {
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Directory created successfully, status {response.StatusDescription}");
            }
        }
        catch (WebException ex)
        {
            // Handle directory creation error
            if (((FtpWebResponse)ex.Response).StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
            {
                Console.WriteLine($"Directory already exists or could not be created: {ex.Message}");
            }
            else
            {
                Console.WriteLine($"Directory creation error: {ex.Message}");
            }
        }
    }

    
}
