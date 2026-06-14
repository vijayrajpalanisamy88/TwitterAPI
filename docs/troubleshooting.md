# Troubleshooting Guide

## MediumPostContentAPI

### Error: "CS0111 Type already defines a member called 'EnhanceMediumContentImage'"
**Cause:** The method `EnhanceMediumContentImage` was defined twice in `Program.cs`.
**Fix:** Applied — the duplicate `gpt-image-1` implementation has been removed. The file now
compiles cleanly with only the `dall-e-3` implementation.

### Error: "401 Unauthorized" from Medium API
**Cause:** Integration token is expired or revoked.
**Fix:**
1. Log in to medium.com → Settings → Security and apps → Integration tokens
2. Generate a new token
3. Update `Program.cs` (or `App.config` if migrated)

### Error: "404 Not Found" from Medium API
**Cause:** The hardcoded Medium User ID is wrong.
**Fix:** Call `GET https://api.medium.com/v1/me` with your token to get your current user ID.

### Image is missing from Medium post
**Cause:** DALL-E URL is a temporary OpenAI-signed URL (expires in ~1 hour). Medium fetches the
image when the post is viewed, not at publish time — so a stale URL results in a broken image.
**Fix:** The fallback system uses permanent Unsplash static URLs. Ensure `ValidateImageUrlAsync`
passes before using the OpenAI URL, or always use an Unsplash fallback.

### Error: "The model `gpt-3.5-turbo-instruct` does not exist"
**Cause:** OpenAI deprecated the `gpt-3.5-turbo-instruct` model and the `/v1/completions` endpoint.
**Fix:** Applied — all calls now use `gpt-4o-mini` via `/v1/chat/completions`.

---

## CryptoNewsBlogWriterBOT

### Error: "Google.GoogleApiException: 401 Unauthorized"
**Cause:** OAuth2 token cache is stale or the refresh token was revoked.
**Fix:**
1. Delete the `Blogger.PostExample.Auth.Store` folder from the application directory
2. Rerun the app — it will open a browser for re-authorisation

### Error: "403 Forbidden — insufficientPermissions"
**Cause:** The Google account authorised does not have editor access to the target blog.
**Fix:** Log in to Blogger with the account that owns blog ID `1620309740430055228`.

### Blog labels are a single string instead of a list
**Cause:** `EnhanceContent` returns a single comma-separated string, not individual labels.
**Fix:** Split the returned string before assigning to `post.Labels`:
```csharp
var rawLabels = getBlogContentReform[0];
post.Labels = rawLabels.Split(',').Select(l => l.Trim()).Where(l => l.Length > 0).Take(8).ToList();
```

---

## FacebookCryptoNewsBOT

### Error: "OAuthException — Invalid OAuth access token"
**Cause:** Facebook Page access tokens expire after 60 days.
**Fix:**
1. Open Meta Business Suite → Settings → Page Access Tokens
2. Generate a new long-lived token
3. Update the token in `Program.cs`

### Post always shows "Hello, Welcome to crypto talkies."
**Cause:** The message variable is hardcoded with a test string instead of using Firebase content.
**Fix:** Replace `string message = "Hello, Welcome to crypto talkies.";` with:
```csharp
string message = !string.IsNullOrEmpty(GetFacebookinput[0])
    ? GetFacebookinput[0]
    : GetFacebookinput[2];
```

### Error: "Graph API v12 deprecated"
**Cause:** The API URL uses `/v12.0/` which Meta has sunset.
**Fix:** Update to `/v21.0/` in all Facebook project URLs.

---

## Firebase / FirebaseHelper

### Error: "Index out of range" on `ar[0]`
**Cause:** Firebase returned zero articles — likely a network issue or empty database node.
**Fix:** Always guard with a count check before accessing index 0:
```csharp
if (ar == null || ar.Count == 0)
{
    Console.WriteLine("No articles found in Firebase.");
    return;
}
```

### Error: "FormatException: String was not recognized as a valid DateTime"
**Cause:** `PublishedAt` stored in Firebase does not match the expected format `dd-MM-yyyy HH:mm:ss`.
**Fix:** Use `DateTime.TryParseExact` with a fallback in `GetAllNews()`:
```csharp
.Where(c => DateTime.TryParseExact(c.PublishedAt, "dd-MM-yyyy HH:mm:ss",
    CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
.OrderByDescending(c => DateTime.ParseExact(c.PublishedAt, "dd-MM-yyyy HH:mm:ss",
    CultureInfo.InvariantCulture))
```

---

## General

### Build fails with "Could not load file or assembly"
**Fix:** Right-click Solution → Restore NuGet Packages, then rebuild.

### Application hangs on startup
**Cause:** Firebase request is blocking on `.Result` without a timeout.
**Fix:** Ensure network connectivity to Firebase. Add a `CancellationToken` with timeout:
```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
var result = await firebaseNews.Child("articles").OnceAsync<Article>(cts.Token);
```

### OpenAI returns empty string
**Cause:** `max_tokens` too low for the prompt size, or the model refused the prompt.
**Fix:** Increase `max_tokens`, or check the OpenAI response body for a `finish_reason` of
`"length"` (truncated) or `"content_filter"` (refused).
