using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace GmailReader
{
    internal class Program
    {
        static string[] Scopes = { GmailService.Scope.GmailReadonly };
        static string ApplicationName = "Gmail API Example";

        static async Task Main(string[] args)
        {
            UserCredential credential;

            using (var stream = new FileStream(@"C:\Users\HIIII\source\repos\TwitterAPI\GmailReader\credentials.json", FileMode.Open, FileAccess.Read))
            {
                string credPath = "token.json";
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true));
            }

            // Create Gmail service
            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName
            });

            // Retrieve email messages
            List<Message> messages = ListMessages(service, "me", "INBOX", "is:unread");

            foreach (Message message in messages)
            {
                Console.WriteLine("Subject: " + GetMessageSubject(service, "me", message.Id));
                Console.WriteLine("Snippet: " + GetMessageSnippet(service, "me", message.Id));
                Console.WriteLine("--------------------");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static List<Message> ListMessages(GmailService service, string userId, string labelId, string query)
        {
            List<Message> result = new List<Message>();
            UsersResource.MessagesResource.ListRequest request = service.Users.Messages.List(userId);
            request.LabelIds = labelId;
            request.Q = query;

            do
            {
                try
                {
                    ListMessagesResponse response = request.Execute();
                    result.AddRange(response.Messages);
                    request.PageToken = response.NextPageToken;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            } while (!string.IsNullOrEmpty(request.PageToken));

            return result;
        }

        private static string GetMessageSubject(GmailService service, string userId, string messageId)
        {
            Message message = service.Users.Messages.Get(userId, messageId).Execute();
            return message.Payload.Headers.FirstOrDefault(h => h.Name == "Subject")?.Value;
        }

        private static string GetMessageSnippet(GmailService service, string userId, string messageId)
        {
            Message message = service.Users.Messages.Get(userId, messageId).Execute();
            return message.Snippet;
        }

    }
}
