using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Types.Enums;
using TeleSharp.TL;
using TLSharp.Core;
using TeleSharp.TL.Channels;
using TeleSharp.TL.Users;
using TeleSharp.TL.Contacts;
using TeleSharp.TL.Account;
using TeleSharp.TL.Updates;


namespace TelegramExtractor
{
    public class Program
    {
        static TelegramBotClient botClient;

        static void Main()
        {

            ExtractActiveMembers();

        }

        static async Task ExtractActiveMembers()
        {
            // Replace the placeholders with your actual API credentials
            string apiId = "YOUR_API_ID";
            string apiHash = "YOUR_API_HASH";

            // Initialize the Telegram client
            var client = new TelegramClient(int.Parse(apiId), apiHash);

            // Connect to the Telegram server
            await client.ConnectAsync();

            // Prompt the user to enter their phone number and login
            Console.WriteLine("Please enter your phone number (with the country code):");
            string phoneNumber = Console.ReadLine();
            var hash = await client.SendCodeRequestAsync(phoneNumber);
            Console.WriteLine("Please enter the received code:");
            string code = Console.ReadLine();
            var user = await client.MakeAuthAsync(phoneNumber, hash, code);

            // Prompt the user to select a channel
            Console.WriteLine("Please enter the username of the channel:");
            string channelUsername = Console.ReadLine();

            // Resolve the username to the input channel
            var inputChannel = new TLInputChannel
            {
                ChannelId = 0,
                AccessHash = 0
            };
            var resolvedPeer = await client.ResolveUsernameAsync(channelUsername);
            if (resolvedPeer is TLResolvedPeer resolvedChannel)
            {
                inputChannel.ChannelId = resolvedChannel.Chats[0].Id;
                inputChannel.AccessHash = (long)resolvedChannel.Chats[0].AccessHash;
            }

            // Get the channel participants
            var request = new TLRequestGetParticipants
            {
                Channel = inputChannel,
                Filter = new TLChannelParticipantsRecent(),
                Offset = 0,
                Limit = int.MaxValue
            };
            var participants = await client.SendRequestAsync<TLChannelsChannelParticipants>(request);

            // Extract active members
            var activeMembers = new List<string>();
            foreach (var participant in participants.Participants)
            {
                if (participant is TLChannelParticipant participantItem &&
                    (participantItem.Status is TLChannelParticipantStatusRecentlyLeft ||
                    participantItem.Status is TLChannelParticipantStatusCreator ||
                    participantItem.Status is TLChannelParticipantStatusEditor ||
                    participantItem.Status is TLChannelParticipantStatusMember))
                {
                    var userItem = participants.Users.First(u => u.Id == participantItem.UserId) as TLUser;
                    activeMembers.Add(userItem.Username ?? userItem.FirstName);
                }
            }

            // Output the list of active members
            Console.WriteLine($"Active members in channel '{channelUsername}':");
            foreach (var member in activeMembers)
            {
                Console.WriteLine(member);
            }
        }



    }
}
