using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TL;

namespace TelegramExtractor
{
    public class Program
    {
        // Telegram returns at most 200 participants per request.
        private const int PageSize = 200;

        static async Task Main()
        {
            await ExtractActiveMembers();
        }

        static async Task ExtractActiveMembers()
        {
            // Only surface WTelegramClient warnings and errors (level 3+), not protocol chatter.
            WTelegram.Helpers.Log = (level, message) =>
            {
                if (level >= 3)
                {
                    Console.Error.WriteLine(message);
                }
            };

            // Credentials come from TELEGRAM_API_ID / TELEGRAM_API_HASH (https://my.telegram.org/apps).
            // The phone number, login code and optional 2FA password are prompted interactively.
            // The login session is cached in WTelegram.session (git-ignored) so later runs skip the code prompt.
            using var client = new WTelegram.Client(Config);
            await client.LoginUserIfNeeded();

            Console.WriteLine("Please enter the username of the channel:");
            string channelUsername = Console.ReadLine()?.Trim().TrimStart('@');

            Contacts_ResolvedPeer resolved = await client.Contacts_ResolveUsername(channelUsername);
            if (resolved.Chat is not Channel channel)
            {
                Console.WriteLine($"'{channelUsername}' is not a channel or supergroup.");
                return;
            }

            // Page through the "recent" participants list and keep members who are present or recently left.
            var activeMembers = new List<string>();
            for (int offset = 0; ; offset += PageSize)
            {
                Channels_ChannelParticipants page = await client.Channels_GetParticipants(
                    channel, new ChannelParticipantsRecent(), offset, PageSize, 0);

                foreach (ChannelParticipantBase participant in page.participants)
                {
                    bool isActive = participant is ChannelParticipant
                        || participant is ChannelParticipantSelf
                        || participant is ChannelParticipantCreator
                        || participant is ChannelParticipantAdmin
                        || participant is ChannelParticipantLeft;

                    if (isActive && page.users.TryGetValue(participant.UserId, out User user))
                    {
                        activeMembers.Add(user.MainUsername ?? user.first_name);
                    }
                }

                if (page.participants.Length < PageSize)
                {
                    break;
                }
            }

            Console.WriteLine($"Active members in channel '{channelUsername}':");
            foreach (string member in activeMembers)
            {
                Console.WriteLine(member);
            }
        }

        private static string Config(string what)
        {
            switch (what)
            {
                case "api_id": return AppSecrets.Get("TELEGRAM_API_ID");
                case "api_hash": return AppSecrets.Get("TELEGRAM_API_HASH");
                case "phone_number": return Prompt("Please enter your phone number (with the country code):");
                case "verification_code": return Prompt("Please enter the received code:");
                case "password": return Prompt("Please enter your two-step verification password:");
                default: return null; // let WTelegramClient use its defaults
            }
        }

        private static string Prompt(string message)
        {
            Console.WriteLine(message);
            return Console.ReadLine();
        }
    }
}
