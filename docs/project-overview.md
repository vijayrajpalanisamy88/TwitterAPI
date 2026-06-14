# Project Overview

## Repository Purpose

The **CryptoTalkies Automation Suite** is a collection of .NET 4.x / .NET 6+ console applications
that automate the entire content pipeline for the CryptoTalkies brand:

1. Pull fresh crypto news from Firebase Realtime Database
2. Enhance the raw content with OpenAI (title, body copy, SEO tags, images)
3. Publish enriched posts to Medium, Blogger, Facebook, Instagram, Telegram, Twitter/X, Tumblr, and YouTube

Each sub-project is an independent console application. They are all contained inside a single Visual
Studio solution (`TwitterAPI.sln`).

---

## Project Inventory

### Content Generation & Publishing

| Project | Purpose |
|---|---|
| **MediumPostContentAPI** | Fetches top crypto news from Firebase, uses GPT-4o-mini to write a full Medium article, generates a DALL-E 3 header image, and publishes via the Medium API |
| **CryptoNewsBlogWriterBOT** | Fetches news from Firebase, uses GPT-4o-mini to write Blogger-formatted HTML, generates SEO labels, and publishes to a Blogger blog via Google Blogger API v3. Also scans and deletes soft-404 posts |
| **CryptoNewsDigestBlogBot** | Calls the CryptoNews API for "Sundown Digest" summaries, replaces the source branding with "Crypto Talkies", and writes events to a Firebase Realtime Database for later consumption |
| **CryptoTalkiesDigestBlogBot** | Variant of the Digest bot targeting the CryptoTalkies Firebase project |
| **CryptoQuizBlogWriteBlog** | Generates cryptocurrency quiz content and writes it to a blog via the Blogger API |
| **MediumPostCryptoQuestions** | Generates quiz-style Medium posts about crypto topics |

### Social Media Automation

| Project | Purpose |
|---|---|
| **FacebookCryptoNewsBOT** | Posts formatted crypto news to a Facebook Page via Graph API v12 |
| **FacebookCryptoNewsPost** | Alternative Facebook poster with image attachment support |
| **FacebookMainPageCryptoNewsPost** | Posts to the main CryptoTalkies Facebook Page |
| **FacebookPostBOT** | Generic Facebook post bot |
| **FacebookPostStoryBOT** | Posts Facebook Stories |
| **InstagramPost** | Posts images with captions to Instagram via the Graph API |
| **TelegramNewsBOT** | Sends formatted crypto news to Telegram channels/groups |
| **TelegramCryptoQuizBot** | Sends daily crypto quizzes to a Telegram bot |
| **TelegramBot** | General-purpose Telegram notification bot |
| **TelegramNewCoinListingBOT** | Alerts Telegram when a new coin listing is detected |
| **ThreadAPI** | Posts to Threads (Meta) |
| **Tumblr** | Posts to Tumblr blogs |
| **TwitterAPI** | Posts to Twitter/X via the v2 API |
| **TwitterV2PostTweet** | Alternate Twitter poster using v2 OAuth2 |
| **PostTweetUsingPostman** | Utility for Postman-based tweet posting |
| **PostNewsTweetAPI** | Combines news fetch + tweet posting in one step |
| **CoinNewsTweet** | Tweets individual coin news |
| **DailySentimentCoinsTweet** | Tweets daily sentiment scores for top coins |
| **CryptoTalkiesMarketingTweet** | Marketing/promotional tweets |
| **NewCoinListingTweet** | Tweets when a new coin listing is detected |

### Data & Market Intelligence

| Project | Purpose |
|---|---|
| **CoinListingPrice** | Tracks and records coin listing prices |
| **CoinMarketCapAPI** | Pulls data from the CoinMarketCap API |
| **CryptoCoinDetails** | Fetches detailed coin metadata |
| **DexCoinListing** | Monitors DEX (decentralized exchange) new coin listings |
| **GetNewCoinListingDetails** | Enriches coin listing data |
| **NewCoinListingAutoDelete** | Automatically removes expired coin listing records from Firebase |
| **ExchangePriceLib** | Shared library for exchange price normalization |
| **CryptoMemes** | Generates and posts crypto meme content |

### YouTube Content

| Project | Purpose |
|---|---|
| **YouTubeShorts** | Generates and uploads YouTube Shorts |
| **YouTubeVideos** | Full-length YouTube video upload automation |
| **YoutTubePodcast** | Podcast-style audio/video generation for YouTube |
| **YoutubeNewsShorts** | YouTube Shorts from news articles |
| **YoutubeSentimentShorts** | Sentiment-driven YouTube Shorts |
| **Youtube Videos Quiz** | Quiz-format YouTube videos |

### Utility & Infrastructure

| Project | Purpose |
|---|---|
| **AzureOpenAI** | Azure OpenAI integration tests / prototypes |
| **FindTelegramChannel** | Utility to locate and validate Telegram channel IDs |
| **TelegramExtractor** | Extracts members or messages from Telegram |
| **GetBlogID** | Utility to retrieve Blogger blog IDs |
| **GmailReader** | Reads Gmail for triggered automation |
| **ConsoleApp1** | Scratch/prototype console app |
| **azure-openai-quickstart** | Azure OpenAI getting-started sample |

---

## Technology Stack

| Layer | Technology |
|---|---|
| Runtime | .NET Framework 4.7+ / .NET 6 (per project) |
| Language | C# |
| AI / Content | OpenAI API (GPT-4o-mini, DALL-E 3) |
| Database | Firebase Realtime Database (FirebaseDatabase.net) |
| Blogger | Google Blogger API v3 (Google.Apis.Blogger.v3) |
| Facebook/Instagram | Meta Graph API v12+ |
| Twitter/X | Twitter API v2 |
| Telegram | Telegram Bot API |
| HTTP | System.Net.Http.HttpClient, RestSharp |
| JSON | Newtonsoft.Json, System.Text.Json |
| Packages | NuGet (packages.config per project) |
