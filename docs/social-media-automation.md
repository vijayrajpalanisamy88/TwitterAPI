# Social Media Automation — Deep Dive

## Overview

Each social media bot follows the same three-step pattern:
1. **Fetch** — pull latest article from Firebase (`GetAllNews()` or `GetAllNewsSliderAsync()`)
2. **Format** — build a platform-appropriate message (length, hashtags, image)
3. **Post** — call the platform API

---

## Facebook (FacebookCryptoNewsBOT)

### Authentication
Uses a long-lived **Page Access Token** hardcoded in `Program.cs`. Facebook page tokens expire
after ~60 days unless extended to a long-lived token (valid 60 days, must be refreshed).

**Page ID:** `103937712237959`

### Posting Logic
Posts plain text to `POST https://graph.facebook.com/v12.0/{pageId}/feed` using
`FormUrlEncodedContent` with `message` and `access_token`.

### Message Formatting
Content length determines hashtag density:
- < 155 chars → full hashtag set (`#BTC #Bitcoin #CryptoNews #cryptomarket #<Sentiment>Sentiment`)
- 155–225 chars → reduced hashtags
- 225–280 chars → no hashtags
- > 280 chars → uses title instead of content

### Issues Identified
| Issue | Status |
|---|---|
| Access token hardcoded and likely expired | Needs refresh — obtain new token from Meta Business Suite |
| Graph API v12 is deprecated (current: v21) | Update URL to `v21.0` |
| `message` is hardcoded as "Hello, Welcome to crypto talkies." | Should use `GetFacebookinput[0]` |
| Large block of commented-out code (~150 lines) | Dead code — safe to remove |

### Fix Needed
Replace the hardcoded test message with the dynamic content:
```csharp
// CURRENT (broken):
string message = "Hello, Welcome to crypto talkies.";

// SHOULD BE:
string message = !string.IsNullOrEmpty(GetFacebookinput[0])
    ? GetFacebookinput[0]
    : GetFacebookinput[2];
```

---

## Facebook Variants

| Project | Difference |
|---|---|
| **FacebookCryptoNewsPost** | Posts with image attachment using `FacebookMediaObject` (byte array upload) |
| **FacebookMainPageCryptoNewsPost** | Targets the main CryptoTalkies page (different page ID) |
| **FacebookPostBOT** | Generic reusable post bot |
| **FacebookPostStoryBOT** | Posts to Facebook Stories (ephemeral 24-hour content) |

---

## Instagram (InstagramPost)

### Authentication
Uses the **Instagram Graph API** via a Facebook Page access token (Instagram Business accounts
are linked to Facebook Pages). Requires:
- Facebook Page linked to an Instagram Business/Creator account
- `instagram_content_publish` permission on the access token

### Posting Flow (Two-Step Media Publish)
```
Step 1: POST /v1/{ig-user-id}/media
        body: { image_url, caption, access_token }
        → returns { id: "media_object_id" }

Step 2: POST /v1/{ig-user-id}/media_publish
        body: { creation_id: "media_object_id", access_token }
        → publishes the post
```

### Issues Identified
- Access token likely expired (same token lifecycle as Facebook)
- Ensure the image URL is publicly accessible (Firebase Storage or Unsplash URLs work)

---

## Telegram (TelegramNewsBOT)

### Authentication
Uses a **Bot Token** from BotFather. Bot tokens do not expire unless revoked.

### Posting
Sends formatted HTML messages to a channel or group chat via:
```
POST https://api.telegram.org/bot{token}/sendMessage
body: { chat_id, text, parse_mode: "HTML" }
```

For images:
```
POST https://api.telegram.org/bot{token}/sendPhoto
body: { chat_id, photo: "<url>", caption }
```

### TelegramNewCoinListingBOT
Monitors the `NewCoinListing` Firebase collection. Fires when a new listing is detected
within the last 5 minutes (`ListDateTime > DateTime.Now.AddMinutes(-5)`).

### TelegramCryptoQuizBot
Sends daily multiple-choice quiz questions using the Telegram Poll API:
```
POST .../sendPoll
body: { chat_id, question, options: [], type: "quiz", correct_option_id }
```

---

## Twitter / X (TwitterAPI, TwitterV2PostTweet)

### Authentication
Uses **OAuth 2.0 Bearer Token** or **OAuth 1.0a** (consumer key + access token) depending on
the sub-project.

- `TwitterAPI` — OAuth 1.0a with `RestSharp`
- `TwitterV2PostTweet` — OAuth 2.0 Bearer Token via `HttpClient`

### Posting
```
POST https://api.twitter.com/2/tweets
Authorization: Bearer {token}
body: { text: "tweet content" }
```

### Character Limits
- Standard tweet: 280 characters
- With image: URL takes ~23 chars, leaving 257 for text

### Issues Identified
- Bearer tokens for the free X API tier are limited to 1 post/15 min
- Ensure the app has `Read and Write` permissions (not just `Read`)

---

## Tumblr

Posts text/image content to a Tumblr blog via the Tumblr API v2:
```
POST https://api.tumblr.com/v2/blog/{blog-identifier}/posts
Authorization: OAuth
body: { type: "text", title, body }
```

Requires OAuth 1.0a with Tumblr consumer key + access token.

---

## Threads (ThreadAPI)

Posts to Meta Threads using the Threads API (similar to Instagram two-step publish flow):
```
Step 1: Create media container → GET creation_id
Step 2: Publish container
```

Requires a Facebook/Instagram linked account with Threads enabled.

---

## General Recommendations for Social Media Bots

1. **Token refresh automation** — Facebook/Instagram tokens expire in 60 days.
   Add a scheduled job to refresh tokens using `GET /oauth/access_token?grant_type=fb_exchange_token`.

2. **Centralize secrets** — Store all tokens in `App.config` `<appSettings>` or Windows Credential Manager.

3. **Add retry logic** — All posting methods should wrap API calls in try/catch with 1–2 retries
   on transient HTTP errors (429, 500, 503).

4. **Logging** — Replace `Console.WriteLine` with a proper logging framework (e.g., `Serilog` or
   `NLog`) so logs are persisted to file and can be reviewed for failures.

5. **Dead code removal** — Several files contain hundreds of lines of commented-out code from
   previous implementations. These should be deleted to improve maintainability.
