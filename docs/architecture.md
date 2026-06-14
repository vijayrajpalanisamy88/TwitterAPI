# System Architecture

## High-Level Data Flow

```
┌─────────────────────────────────────────────────────────────┐
│                   EXTERNAL DATA SOURCES                      │
│  ┌───────────────┐  ┌────────────────┐  ┌────────────────┐  │
│  │ Firebase RTDB │  │ CryptoNews API │  │ CoinMarketCap  │  │
│  │ (news,coins,  │  │ (digest feeds) │  │    API         │  │
│  │  sentiment)   │  └────────────────┘  └────────────────┘  │
│  └──────┬────────┘                                           │
└─────────┼───────────────────────────────────────────────────┘
          │
          ▼
┌─────────────────────────────────────────────────────────────┐
│                   CONTENT ENRICHMENT LAYER                   │
│                                                              │
│   ┌─────────────────────────────────────────────────────┐   │
│   │              OpenAI API (GPT-4o-mini)               │   │
│   │  • EnhanceMediumContent  — full article body        │   │
│   │  • EnhanceMediumTitle    — SEO-optimised title      │   │
│   │  • GetTrendingSEOTags    — up to 5 Medium tags      │   │
│   │  • EnhanceTweetContent   — blog HTML paragraphs     │   │
│   │  • EnhanceContent        — Blogger SEO labels       │   │
│   └─────────────────────────────────────────────────────┘   │
│                                                              │
│   ┌─────────────────────────────────────────────────────┐   │
│   │              OpenAI API (DALL-E 3)                  │   │
│   │  • EnhanceMediumContentImage — header image URL     │   │
│   │    Fallback: curated Unsplash static URLs           │   │
│   └─────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
          │
          ▼
┌─────────────────────────────────────────────────────────────┐
│                   PUBLISHING LAYER                           │
│                                                              │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐   │
│  │  Medium  │ │ Blogger  │ │ Facebook │ │  Instagram   │   │
│  │   API    │ │  API v3  │ │  Graph   │ │  Graph API   │   │
│  └──────────┘ └──────────┘ └──────────┘ └──────────────┘   │
│                                                              │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐   │
│  │ Telegram │ │Twitter/X │ │  Tumblr  │ │   YouTube    │   │
│  │ Bot API  │ │  API v2  │ │   API    │ │  Data API    │   │
│  └──────────┘ └──────────┘ └──────────┘ └──────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

---

## Firebase Database Structure

The following Firebase Realtime Databases are used:

| Firebase Project | URL | Data |
|---|---|---|
| iecnews | `iecnews-59fbf-default-rtdb.firebaseio.com` | `articles/` — news items with title, content, sentiment, image |
| icecnewshead | `icecnewshead-default-rtdb.firebaseio.com` | `ImageNews/` — news slider images |
| ccsdailycoinscore | `ccsdailycoinscore-default-rtdb.firebaseio.com` | `CoinNewsAnalysis/`, `DailyCoinAnalysis/` |
| weeklyscore | `weeklyscore-24bf7-default-rtdb.firebaseio.com` | `WeeklyAnalysis/` |
| monthlyscore | `monthlyscore-default-rtdb.firebaseio.com` | `MonthlyAnalysis/` |
| ccstrendingtopics | `ccstrendingtopics-default-rtdb.asia-southeast1` | `Web3/`, `Metaverse/`, `NFT/` |
| ctcoinlistingalert | `ctcoinlistingalert-default-rtdb.firebaseio.com` | `NewCoinListing/` |
| cryptotalkiesblog | `cryptotalkiesblog-default-rtdb.firebaseio.com` | `Events/` — digest summaries |
| cryptotube | `cryptotube-5adf9-default-rtdb.firebaseio.com` | `Video/` — YouTube video records |
| icecairdropnew / best / highvalue | Various | Airdrop listings |

---

## Article Data Model

```
Article {
  Title        : string   // Headline
  Description  : string   // Short summary
  Content      : string   // Full article body
  Author       : string   // Source name
  PublishedAt  : string   // "dd-MM-yyyy HH:mm:ss"
  Url          : string   // Original source URL
  UrlToImage   : string   // Header image URL
  Sentiment    : string   // "Positive" | "Negative" | "Neutral"
  SentimentColor: string  // CSS colour name
}
```

---

## MediumPostContentAPI — Execution Flow

```
Main()
  │
  ├─ GetCoinNewsTweetfromFirebaseAsync()
  │    └─ FirebaseHelper.GetAllNews() → List<Article> (ordered by date desc)
  │         extract: title, content, imageUrl
  │
  ├─ EnhanceMediumTitle(title)           ← GPT-4o-mini chat/completions
  ├─ EnhanceMediumContent(title, content) ← GPT-4o-mini chat/completions
  ├─ GetTrendingSEOTagsAsync(content)    ← GPT-4o-mini chat/completions
  ├─ EnhanceMediumContentImage(title)   ← DALL-E 3 images/generations
  │    └─ ValidateImageUrlAsync(url) x3  ← HEAD/GET check
  │         if all fail → Unsplash fallback
  │
  └─ SendPostRequestAsync(title, body, imageUrl, tags)
       └─ POST https://api.medium.com/v1/users/{userId}/posts
            body: HTML with image embedded at midpoint
```

---

## CryptoNewsBlogWriterBOT — Execution Flow

```
Main()
  │
  ├─ GetNewsTweetfromFirebaseAsync()
  │    └─ FirebaseHelper.GetAllNewsSliderAsync() → List<Article>
  │
  ├─ ScanAndFixSoft404Posts(service, blogId)
  │    └─ BloggerService.Posts.List → delete soft-404 posts
  │
  ├─ EnhanceTweetContent(description)    ← GPT-4o-mini
  ├─ EnhanceContent(description)         ← GPT-4o-mini → 8 SEO labels
  │
  └─ BloggerService.Posts.Insert(post, blogId)
       post: JSON-LD schema + GPT content + sentiment + image
```
