# Blog Post Projects — Deep Dive

## 1. CryptoNewsBlogWriterBOT

### Purpose
Publishes daily AI-enriched crypto news articles to the CryptoTalkies Blogger blog
(`cryptonewstalkies.com`, blog ID `1620309740430055228`).

### Workflow

```
1. GetNewsTweetfromFirebaseAsync()     → Firebase ImageNews → Article fields
2. ScanAndFixSoft404Posts()            → List + delete soft-404 Blogger posts
3. EnhanceTweetContent(description)   → GPT-4o-mini → HTML-formatted paragraphs
4. EnhanceContent(description)        → GPT-4o-mini → 8 SEO label strings
5. BloggerService.Posts.Insert(post)  → Publish to Blogger
```

### Authentication
Uses Google OAuth2 (`GoogleWebAuthorizationBroker`). The first run opens a browser for the user to
authorise. Credentials are cached in `Blogger.PostExample.Auth.Store` (a local folder).

**Required:** `clientId` and `clientSecret` from Google Cloud Console → APIs & Services → Credentials.

### Soft-404 Scanner
`ScanAndFixSoft404Posts()` fetches up to 500 posts and deletes any whose content:
- Is null/empty/shorter than 50 chars
- Contains "Page Not Found", "No posts found", or "This page doesn't exist"

This prevents Google from penalising the blog for thin/dead pages.

### Post Structure
Each Blogger post includes:
- JSON-LD schema (`NewsArticle` type) for Google rich results
- GPT-generated HTML paragraphs
- Sentiment label paragraph
- `<img>` with the Firebase image URL

### Issues Fixed
- `gpt-3.5-turbo-instruct` deprecated → migrated to `gpt-4o-mini` via `/v1/chat/completions`
- `EnhanceTweetContent` parsed `choices[0].text` → fixed to `choices[0].message.content`
- `EnhanceContent` parsed `choices[0].text` → fixed to `choices[0].message.content`

---

## 2. CryptoNewsDigestBlogBot

### Purpose
Fetches "Sundown Digest" summaries from the CryptoNews API and stores them in Firebase for use by
other bots and the CryptoTalkies web app.

### Workflow

```
1. HTTP GET https://cryptonews-api.com/api/v1/sundown-digest?page=1&items=1&token=...
2. Deserialize Root { data: List<Datum> }
3. Replace "Sundown Digest" → "Crypto Talkies" in headline and text
4. POST each record to Firebase: cryptotalkiesblog-default-rtdb/Events/
```

### Data Model

```csharp
Datum {
  id       : int
  headline : string   // "Crypto Talkies: ..." after replacement
  text     : string   // Article body after replacement
  date     : string   // First 10 chars of ISO date (yyyy-MM-dd)
}
```

### Notes
- Uses `.Result` (blocking) on async calls — acceptable for a console app but could cause deadlocks
  in a UI context. No changes made as it is intentional for this use case.
- The API token is hardcoded (`g4rircqleh3rs4nmg3phlrtu7en7pnsdmomunhp6`). Move to config.

---

## 3. CryptoTalkiesDigestBlogBot

Functionally identical to `CryptoNewsDigestBlogBot` but targets a different Firebase project
(`cryptotalkiesblog-default-rtdb`). Uses the same pattern of fetching, rebranding, and storing.

---

## 4. CryptoQuizBlogWriteBlog

Generates multiple-choice cryptocurrency quiz content and publishes it to Blogger. Uses `FirebaseHelper`
to pull quiz question data and GPT to format answers with explanations.

---

## 5. MediumPostCryptoQuestions

Generates quiz-style Medium posts. Pulls questions from Firebase and uses GPT to elaborate
answers into full articles, then posts via the Medium API (same endpoint as MediumPostContentAPI).
