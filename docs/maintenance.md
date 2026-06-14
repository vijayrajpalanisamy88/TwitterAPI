# Maintenance Guide

## Regular Maintenance Schedule

| Task | Frequency | Owner |
|---|---|---|
| Refresh Facebook Page Access Token | Every 60 days | Manual |
| Verify Medium token is still valid | Monthly | Manual / automated check |
| Check OpenAI API quota usage | Weekly | OpenAI dashboard |
| Review Blogger soft-404 deletions | Weekly | Blogger console |
| Update NuGet packages | Monthly | Developer |
| Review Firebase database size | Monthly | Firebase console |
| Check Windows Task Scheduler job logs | Weekly | Manual |

---

## Facebook Token Refresh Procedure

1. Visit: https://developers.facebook.com/tools/explorer/
2. Select your app → Generate Access Token with `pages_manage_posts` permission
3. Exchange for a long-lived token (valid 60 days):
   ```
   GET https://graph.facebook.com/oauth/access_token
     ?grant_type=fb_exchange_token
     &client_id={APP_ID}
     &client_secret={APP_SECRET}
     &fb_exchange_token={SHORT_LIVED_TOKEN}
   ```
4. Update `FacebookCryptoNewsBOT/Program.cs` with the new token

**Tip:** Set a recurring calendar reminder for day 55 to refresh before expiry.

---

## Medium Token Check

```bash
curl -H "Authorization: Bearer YOUR_TOKEN" https://api.medium.com/v1/me
```
A `200` response with your user data means the token is valid. A `401` means it needs regeneration.

---

## OpenAI Usage Monitoring

- Dashboard: https://platform.openai.com/usage
- Set a usage limit in Settings → Billing → Usage limits to prevent unexpected charges
- Recommended monthly budget alert at 80% of your plan limit

**Estimated monthly cost** (running daily):
- GPT-4o-mini: ~4 calls/day × 30 = 120 calls/month × ~2K tokens avg = ~240K tokens ≈ $0.04/month
- DALL-E 3 standard: ~1 image/day × 30 = 30 images ≈ $1.20/month

---

## Firebase Database Cleanup

Old news articles accumulate in Firebase. To prevent unbounded growth:

1. Open Firebase console → `iecnews-59fbf` → `articles/`
2. Articles older than 7 days can be deleted manually
3. Consider adding a Cloud Function trigger to auto-delete old records:

```javascript
// Firebase Cloud Function (pseudo-code)
exports.cleanOldArticles = functions.pubsub
  .schedule('every 24 hours')
  .onRun(async () => {
    const cutoff = Date.now() - 7 * 24 * 60 * 60 * 1000;
    // delete articles where publishedAt < cutoff
  });
```

---

## Dependency Updates

Check for outdated or vulnerable packages:
```bash
# In Visual Studio Package Manager Console:
Update-Package -Safe       # minor updates only
Update-Package             # all updates (test carefully)

# Or via CLI:
dotnet list package --outdated
dotnet list package --vulnerable
```

Key packages to keep current:
- `FirebaseDatabase.net` — Firebase auth/SSL changes
- `Google.Apis.Blogger.v3` — API deprecation notices
- `Newtonsoft.Json` — security patches
- `SSH.NET` — security patches

---

## Log Files

Console output is currently the only logging mechanism. To persist logs:

1. Install `Serilog.Sinks.File` via NuGet
2. Configure at app startup:
```csharp
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
```
3. Replace `Console.WriteLine(...)` with `Log.Information(...)` / `Log.Error(...)`

Logs should be stored in a `/logs` subfolder and rotated daily, keeping 30 days of history.

---

## Blogger Soft-404 Review

The `ScanAndFixSoft404Posts()` method deletes posts automatically. To review what was deleted:
1. Open Google Search Console → Coverage → Excluded → "Soft 404"
2. Verify the removed URLs are no longer listed within 48 hours of deletion
3. If a post was deleted in error, restore from Blogger's trash within 30 days

---

## Windows Task Scheduler Health Check

After each scheduled run, verify the exit code:
1. Open Task Scheduler → History tab for each task
2. Exit code `0` = success; any other value = check console output
3. Set the task to email you on failure (requires SMTP configured in Task Scheduler)
