# Setup & Installation Guide

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| Visual Studio | 2019 or 2022 | Community edition is sufficient |
| .NET SDK | 4.7.2+ or 6.0+ | Varies per sub-project |
| NuGet | Bundled with VS | Package restore is automatic |
| Git | Any | For version control |

---

## Clone the Repository

```bash
git clone https://github.com/vijayrajpalanisamy88/TwitterAPI.git
cd TwitterAPI
```

Open `TwitterAPI.sln` in Visual Studio.

---

## NuGet Package Restore

Right-click the Solution → **Restore NuGet Packages**, or run:

```bash
nuget restore TwitterAPI.sln
```

Key packages used across projects:

| Package | Purpose |
|---|---|
| FirebaseDatabase.net | Firebase Realtime Database client |
| Newtonsoft.Json | JSON serialization |
| RestSharp | REST API client |
| Facebook (FacebookSDK) | Facebook Graph API |
| Google.Apis.Blogger.v3 | Google Blogger API |
| SSH.NET (Renci.SshNet) | SFTP file uploads |
| LiteDB | Embedded local database (BlogWriter) |

---

## Environment Variables / Configuration

**Important:** API keys are currently hardcoded in `Program.cs` files. Before deploying to any shared
environment, move all keys to environment variables or `App.config` `<appSettings>`.

### Required Secrets

| Key | Used In | Description |
|---|---|---|
| `OPENAI_API_KEY` | MediumPostContentAPI, CryptoNewsBlogWriterBOT | OpenAI GPT + DALL-E |
| `MEDIUM_TOKEN` | MediumPostContentAPI | Medium Integration Token |
| `MEDIUM_USER_ID` | MediumPostContentAPI | Medium user ID for posting |
| `BLOGGER_CLIENT_ID` | CryptoNewsBlogWriterBOT | Google OAuth2 client ID |
| `BLOGGER_CLIENT_SECRET` | CryptoNewsBlogWriterBOT | Google OAuth2 secret |
| `BLOGGER_ID` | CryptoNewsBlogWriterBOT | Target blog ID |
| `FACEBOOK_ACCESS_TOKEN` | FacebookCryptoNewsBOT, etc. | Page access token |
| `FACEBOOK_PAGE_ID` | FacebookCryptoNewsBOT, etc. | Facebook page ID |
| `CRYPTONEWS_API_TOKEN` | CryptoNewsDigestBlogBot | CryptoNews API token |

### Recommended: App.config Pattern

Add to each project's `App.config`:

```xml
<configuration>
  <appSettings>
    <add key="OpenAI_ApiKey" value="YOUR_KEY_HERE" />
    <add key="Medium_Token" value="YOUR_TOKEN_HERE" />
    <!-- etc. -->
  </appSettings>
</configuration>
```

Then in code:

```csharp
var apiKey = System.Configuration.ConfigurationManager.AppSettings["OpenAI_ApiKey"];
```

---

## Building a Single Project

1. Right-click a project in Solution Explorer → **Set as Startup Project**
2. Press **F5** (Debug) or **Ctrl+F5** (Run without debugging)

Or from CLI:

```bash
cd MediumPostContentAPI
dotnet build
dotnet run
```

---

## Scheduler Setup (Windows Task Scheduler)

Each console app is designed to run once per invocation. To automate:

1. Open **Task Scheduler** → Create Basic Task
2. Set trigger: Daily / Hourly as needed
3. Action: Start program → `MediumPostContentAPI.exe`
4. Set working directory to the project's output folder

Recommended schedule:

| Project | Frequency | Suggested Time |
|---|---|---|
| MediumPostContentAPI | Daily | 09:00 AM |
| CryptoNewsBlogWriterBOT | Daily | 08:30 AM |
| CryptoNewsDigestBlogBot | Daily | 11:00 PM |
| FacebookCryptoNewsBOT | Daily | 10:00 AM |
| TelegramNewsBOT | Hourly | — |
| NewCoinListingTweet | Every 5 min | — |
