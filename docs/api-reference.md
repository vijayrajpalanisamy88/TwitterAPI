# External API Reference

## OpenAI API

| Endpoint | Method | Used By | Purpose |
|---|---|---|---|
| `/v1/chat/completions` | POST | MediumPostContentAPI, CryptoNewsBlogWriterBOT | Text generation (articles, titles, labels, SEO tags) |
| `/v1/images/generations` | POST | MediumPostContentAPI | DALL-E 3 image generation |

### Chat Completions Request (gpt-4o-mini)
```json
POST https://api.openai.com/v1/chat/completions
Authorization: Bearer {OPENAI_API_KEY}
Content-Type: application/json

{
  "model": "gpt-4o-mini",
  "messages": [{ "role": "user", "content": "..." }],
  "temperature": 0.7,
  "max_tokens": 3800
}
```

### Response Parsing
```csharp
var text = root.GetProperty("choices")[0]
               .GetProperty("message")
               .GetProperty("content")
               .GetString();
```

### Image Generation Request (dall-e-3)
```json
POST https://api.openai.com/v1/images/generations
Authorization: Bearer {OPENAI_API_KEY}
Content-Type: application/json

{
  "model": "dall-e-3",
  "quality": "standard",
  "size": "1024x1024",
  "n": 1,
  "response_format": "url",
  "prompt": "..."
}
```

### Response Parsing (Image)
```csharp
var url = root.GetProperty("data")[0]
              .GetProperty("url")
              .GetString();
```

### Rate Limits (gpt-4o-mini)
- Tier 1: 500 RPM, 200,000 TPM
- Cost: ~$0.15 / 1M input tokens, $0.60 / 1M output tokens

---

## Medium API

| Endpoint | Method | Used By | Purpose |
|---|---|---|---|
| `GET /v1/me` | GET | — | Retrieve authenticated user's ID |
| `POST /v1/users/{userId}/posts` | POST | MediumPostContentAPI | Create a new post |

### Create Post Request
```json
POST https://api.medium.com/v1/users/{userId}/posts
Authorization: Bearer {MEDIUM_INTEGRATION_TOKEN}
Content-Type: application/json

{
  "title": "...",
  "contentFormat": "html",
  "content": "<p>...</p>",
  "canonicalUrl": "https://medium.com/@cryptotalkies/slug",
  "tags": ["crypto", "bitcoin", "blockchain", "defi", "nft"],
  "publishStatus": "public"
}
```

### Notes
- `tags` array: max 5 items, each max 25 chars, lowercase, no spaces
- `contentFormat`: `"html"` or `"markdown"`
- `publishStatus`: `"public"`, `"draft"`, or `"unlisted"`
- Integration tokens never expire but can be revoked at medium.com/me/settings

---

## Google Blogger API v3

| Endpoint | Method | Used By | Purpose |
|---|---|---|---|
| `blogs/{blogId}/posts` | GET/POST | CryptoNewsBlogWriterBOT | List and create posts |
| `blogs/{blogId}/posts/{postId}` | DELETE | CryptoNewsBlogWriterBOT | Delete soft-404 posts |

### Authentication
OAuth2 via `GoogleWebAuthorizationBroker`. Scope: `https://www.googleapis.com/auth/blogger`

### Create Post
```csharp
var post = new Post {
    Title = "...",
    Content = "<p>...</p>",
    Labels = new List<string> { "Crypto", "Bitcoin" }
};
service.Posts.Insert(post, blogId).Execute();
```

---

## Facebook Graph API

| Endpoint | Method | Used By | Purpose |
|---|---|---|---|
| `/{pageId}/feed` | POST | FacebookCryptoNewsBOT | Post to page timeline |
| `/{pageId}/photos` | POST | FacebookCryptoNewsPost | Post image to page |

### Post to Feed
```
POST https://graph.facebook.com/v21.0/{pageId}/feed
body: message={text}&access_token={token}
```

### Token Refresh
```
GET https://graph.facebook.com/oauth/access_token
  ?grant_type=fb_exchange_token
  &client_id={app_id}
  &client_secret={app_secret}
  &fb_exchange_token={short_lived_token}
```

---

## Telegram Bot API

| Endpoint | Method | Used By | Purpose |
|---|---|---|---|
| `/sendMessage` | POST | TelegramNewsBOT | Send text message |
| `/sendPhoto` | POST | TelegramNewsBOT | Send image with caption |
| `/sendPoll` | POST | TelegramCryptoQuizBot | Send quiz poll |

### Send Message
```
POST https://api.telegram.org/bot{BOT_TOKEN}/sendMessage
body: { "chat_id": "@channelname", "text": "...", "parse_mode": "HTML" }
```

---

## CryptoNews API

| Endpoint | Used By | Purpose |
|---|---|---|
| `/api/v1/sundown-digest` | CryptoNewsDigestBlogBot | Daily crypto news summaries |

```
GET https://cryptonews-api.com/api/v1/sundown-digest
  ?page=1&items=1&token={CRYPTONEWS_TOKEN}
```

---

## Firebase Realtime Database

Uses the `FirebaseDatabase.net` NuGet package (`Firebase.Database`).

```csharp
var client = new FirebaseClient("https://{project}-default-rtdb.firebaseio.com/");

// Read
var items = await client.Child("articles").OnceAsync<Article>();

// Write
await client.Child("Events").PostAsync(new Datum { ... });
```

Authentication: Currently unauthenticated (Firebase rules must allow public read/write,
or a service account token must be supplied via `FirebaseOptions`).
