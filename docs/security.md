# Security Considerations

## Critical Issues — Hardcoded Secrets

All API keys and tokens are currently hardcoded directly in `Program.cs` source files.
This is a **high-severity security risk** because:

- Anyone with access to the Git repository can read the keys
- Keys pushed to GitHub are immediately visible to bots that scan for exposed secrets
- Rotating a key requires a code change and redeployment

### Secrets Currently Hardcoded

| Secret | Files | Risk |
|---|---|---|
| OpenAI API Key (`sk-...`) | MediumPostContentAPI, CryptoNewsBlogWriterBOT | Billing fraud, quota exhaustion |
| Medium Integration Token | MediumPostContentAPI | Unauthorised publishing to your Medium account |
| Medium User ID | MediumPostContentAPI | Low risk (public info) |
| Facebook Page Access Token | FacebookCryptoNewsBOT, variants | Unauthorised posts, page takeover |
| Facebook Page ID | All Facebook bots | Low risk (public info) |
| Blogger Client ID + Secret | CryptoNewsBlogWriterBOT | OAuth impersonation |
| Telegram Bot Token | TelegramNewsBOT, variants | Unauthorised messages to your channels |
| CryptoNews API Token | CryptoNewsDigestBlogBot | API quota exhaustion |
| Google OAuth credentials | Multiple | Account access |

---

## Recommended Secret Management

### Option 1 — App.config (Minimum Viable Fix)
Move all keys to `App.config` and exclude the file from Git:

```xml
<!-- App.config -->
<appSettings>
  <add key="OpenAI_ApiKey" value="sk-..." />
  <add key="Medium_Token" value="..." />
</appSettings>
```

```csharp
// Program.cs
var apiKey = System.Configuration.ConfigurationManager.AppSettings["OpenAI_ApiKey"];
```

Add `App.config` to `.gitignore`:
```
**/App.config
```

Provide a `App.config.example` with placeholder values in the repository.

### Option 2 — Environment Variables (Recommended for CI/CD)
```csharp
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY not set");
```

Set in Windows:
```
setx OPENAI_API_KEY "sk-..."
```

### Option 3 — Windows Credential Manager (Most Secure for Desktop)
```csharp
// Use the CredentialManagement NuGet package
var cred = new Credential { Target = "CryptoTalkies_OpenAI", Type = CredentialType.Generic };
cred.Load();
var apiKey = cred.Password;
```

### Option 4 — Azure Key Vault (Best for Cloud/Production)
Store all secrets in Azure Key Vault and retrieve at runtime using Managed Identity.
This is the recommended approach if migrating to Firebase Cloud Functions or Azure Functions.

---

## Firebase Security Rules

Current Firebase clients use no authentication token, meaning Firebase security rules must
allow unauthenticated read/write access. This should be locked down:

```json
// Recommended rules — authenticated writes only
{
  "rules": {
    "articles": { ".read": true, ".write": "auth != null" },
    "Events": { ".read": true, ".write": "auth != null" }
  }
}
```

Use a **Service Account** with a Firebase Admin SDK token for write operations from these bots.

---

## API Token Expiry Schedule

| Token | Expires | Action Required |
|---|---|---|
| OpenAI API Key | Never (until revoked) | Rotate quarterly |
| Medium Token | Never | Rotate if compromised |
| Facebook Page Token | 60 days | Automate refresh |
| Google OAuth Refresh Token | Never (until revoked) | Re-auth if scope changes |
| Telegram Bot Token | Never | Revoke via BotFather if compromised |
| CryptoNews API Token | Per plan | Check plan expiry |

---

## Input Validation

- All OpenAI prompts include raw Firebase article content. If the Firebase data is ever
  compromised (prompt injection via article content), the AI could generate harmful output.
- Mitigation: validate/sanitize content before injection into prompts.
- The `ValidateImageUrlAsync` method correctly enforces HTTPS-only image URLs.

---

## Dependency Security

Run NuGet vulnerability audits regularly:
```bash
dotnet list package --vulnerable
```

Key packages to monitor:
- `Newtonsoft.Json` — historically had deserialization vulnerabilities
- `Firebase.Database` — ensure using latest version
- `Google.Apis.*` — keep updated for OAuth security patches
