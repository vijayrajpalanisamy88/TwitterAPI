# MediumPostContentAPI — Deep Dive

## Purpose

Fully automated pipeline that:
1. Reads the latest crypto news article from Firebase
2. Generates an AI-written Medium article (title + body)
3. Generates a DALL-E 3 header image (with multi-tier fallback)
4. Generates up to 5 trending SEO tags
5. Publishes the complete post to Medium as `public`

## Key Files

| File | Role |
|---|---|
| `Program.cs` | Entry point + all logic |
| `FirebaseHelper.cs` | Shared Firebase data models and queries |
| `App.config` | NuGet package binding redirects |
| `packages.config` | NuGet dependency list |

## Methods

### `Main()`
Orchestrates the full pipeline. Validates image URL up to 3 attempts before using a fallback.

### `GetCoinNewsTweetfromFirebaseAsync()`
Returns `List<string>` with `[title, content+hashtags, imageUrl]` from the most recent Firebase article.

### `EnhanceMediumTitle(string mediumContent)`
Calls `POST /v1/chat/completions` (gpt-4o-mini) to produce a click-worthy, SEO-optimised headline
under 85 characters.

### `EnhanceMediumContent(string mediumTitle, string mediumContent)`
Calls `POST /v1/chat/completions` (gpt-4o-mini) to write a full Medium article with subheadings,
bold formatting, and a conversational tone. Up to 3,800 tokens.

### `GetTrendingSEOTagsAsync(string content)`
Calls `POST /v1/chat/completions` (gpt-4o-mini) to return 5–10 crypto SEO tags as a comma-separated
string. Parsed and de-duplicated before use.

### `EnhanceMediumContentImage(string imageGen)`
Calls `POST /v1/images/generations` (dall-e-3, standard quality, 1024×1024) and returns the
OpenAI-hosted image URL. Falls back through `GetFallbackImageUrl()` if:
- API returns an error
- URL fails `ValidateImageUrlAsync()`
- All 3 retry attempts are exhausted

### `ValidateImageUrlAsync(string url)`
Performs a HEAD request (then GET if HEAD fails), verifies HTTPS, 200 status, `image/*` content-type,
and reads 8 bytes to confirm the image is downloadable.

### `SendPostRequestAsync(string, string, string, List<string>)`
Builds an HTML body with paragraphs and embeds the image at the midpoint using `<figure>`/`<img>`.
Posts to `https://api.medium.com/v1/users/{userId}/posts` with retry logic (3 attempts).

### `GenerateSlug(string phrase)`
Produces a URL-safe slug (max 100 chars) for the `canonicalUrl` field.

### `RetryAsync<T>(Func<Task<T>>, int, int)`
Generic retry wrapper with exponential back-off (1s × attempt number).

## Issues Fixed

| Issue | Fix |
|---|---|
| `EnhanceMediumContentImage` defined twice — compile error | Removed the duplicate `gpt-image-1` implementation |
| `EnhanceMediumContent` used deprecated `/v1/completions` endpoint | Migrated to `/v1/chat/completions` with `messages` array |
| `EnhanceMediumTitle` used deprecated `/v1/completions` endpoint | Migrated to `/v1/chat/completions` |
| Model `gpt-3.5-turbo-instruct` is deprecated | Updated to `gpt-4o-mini` throughout |
| Response parsing used `choices[0].text` | Updated to `choices[0].message.content` (chat format) |

## Medium API Notes

- **Token expiry:** Medium Integration Tokens do not expire but can be revoked from Medium settings.
- **User ID:** Hardcoded as `1cbaead31d28895e07bba0f8f9092b7f271fcf8059f19162fcd0f809617ce4682`.
  Retrieve fresh with `GET https://api.medium.com/v1/me`.
- **Publish status:** Currently set to `public`. Change to `draft` for review before publishing.
- **Rate limit:** Medium API allows ~unlimited posts but throttles aggressively on errors.
  The 3-attempt retry with delay handles transient 429s.

## Reddit / SFTP Code (Unused)

`GetAccessToken()`, `PostImageLinkToSubreddit()`, and `UploadFileToServer()` exist in the file but
are not called from `Main()`. They are dead code that can be safely removed when no longer needed.
