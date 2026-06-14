# Developer Guide & Contributing

## Project Structure

```
TwitterAPI/
├── TwitterAPI.sln               ← Visual Studio solution (open this)
├── docs/                        ← All documentation (this folder)
├── MediumPostContentAPI/        ← Medium article publisher
├── CryptoNewsBlogWriterBOT/     ← Blogger article publisher
├── CryptoNewsDigestBlogBot/     ← Crypto digest → Firebase
├── FacebookCryptoNewsBOT/       ← Facebook poster
├── InstagramPost/               ← Instagram poster
├── TelegramNewsBOT/             ← Telegram channel bot
├── TwitterAPI/                  ← Twitter/X poster
├── [30+ other sub-projects]/
└── packages/                    ← NuGet package cache
```

Each sub-project is a standalone .NET console application with its own:
- `Program.cs` — entry point and all logic
- `FirebaseHelper.cs` — shared data models (copied per project, not referenced)
- `App.config` — NuGet binding redirects
- `packages.config` — NuGet dependencies

---

## Adding a New Bot

1. Right-click Solution → Add → New Project → Console App (.NET Framework)
2. Name it descriptively (e.g., `LinkedInCryptoPostBOT`)
3. Add NuGet packages: at minimum `FirebaseDatabase.net`, `Newtonsoft.Json`
4. Copy `FirebaseHelper.cs` from an existing project (or reference a shared library)
5. Implement the standard three-step pattern:
   ```csharp
   // 1. Fetch
   var articles = await firebaseHelper.GetAllNews();

   // 2. Format
   string message = FormatForPlatform(articles[0]);

   // 3. Post
   await PostToPlatform(message);
   ```
6. Add documentation to `docs/` describing the new bot

---

## Shared Code Duplication

`FirebaseHelper.cs` is currently duplicated across ~10 projects. The data models (`Article`,
`CoinNewsData`, `AllArticle`, etc.) and Firebase query methods are identical.

**Recommended improvement:** Extract into a shared class library project:
1. Add New Project → Class Library → `CryptoTalkies.Common`
2. Move `FirebaseHelper.cs` into it
3. Add a project reference from each bot project
4. Remove the per-project copies

---

## Code Style

- Follow existing patterns — all projects use consistent naming and structure
- Use `async/await` throughout; avoid `.Result` and `.Wait()` in new code
- All API calls must be wrapped in try/catch
- Use `Console.WriteLine` for logging (until a proper logging framework is adopted)
- No inline comments unless explaining a non-obvious workaround

---

## Git Workflow

```bash
# Create a feature branch
git checkout -b feature/add-linkedin-bot

# Make changes, commit
git add MediumPostContentAPI/Program.cs
git commit -m "fix: migrate EnhanceTweetContent to chat/completions endpoint"

# Push and create PR
git push origin feature/add-linkedin-bot
# Open PR on GitHub targeting main
```

### Commit Message Format
```
<type>: <short description>

Types: feat, fix, docs, refactor, chore
```

Examples:
- `fix: remove duplicate EnhanceMediumContentImage method`
- `feat: add LinkedIn posting bot`
- `docs: add Firebase migration assessment`
- `refactor: extract FirebaseHelper into shared library`

---

## Testing

There are currently no automated tests. Before submitting changes:

1. Build the project (`Ctrl+Shift+B`) — zero warnings/errors
2. Run once manually and verify console output
3. Check the target platform (Medium/Blogger/etc.) that the post was created
4. For Firebase changes, verify the data in Firebase console

**Recommended future additions:**
- Unit tests for `GenerateSlug()`, `GetFallbackImageUrl()`, and message formatting logic
- Integration tests that mock Firebase and OpenAI responses
- A `--dry-run` flag that prints the post content without publishing
