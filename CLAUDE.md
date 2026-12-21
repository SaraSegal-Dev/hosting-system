# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Full-stack hosting-listing and booking app: ASP.NET Core 8 Web API (`Backend/`) + Angular 21 standalone client (`Frontend/`).

## Working style

אני לומדת. לפני כל שינוי, הסבר בעברית מה אתה מתכנן ולמה. אחרי השינוי, עבור איתי על הקוד חלק אחרי חלק. בשכבת הבינה המלאכותית, הצג קודם תוכנית, ושנה קבצים רק אחרי שאישרתי.

The project work plan is in `docs/plan.md`. When I mention "session X", I mean the session in that plan. I am currently on session 5. Update the session number at the end of each session.

- Explanations to me in Hebrew; code, identifiers and commit messages in English.
- Never paste, print or log API keys or other secrets, and never ask me to paste them into the chat.

## Commands

### Backend (run from `Backend/`, where `Hosting_System.sln` lives — not `Backend/Hosting_System` as the README says)

```bash
dotnet build Hosting_System.sln
dotnet run --project Hosting_System.Api --launch-profile https   # https://localhost:7162, Swagger at /swagger in Development
dotnet ef database update --project Hosting_System.Data --startup-project Hosting_System.Api
dotnet ef migrations add <Name> --project Hosting_System.Data --startup-project Hosting_System.Api
```

`dotnet-ef` must be installed as a global tool (`dotnet tool install --global dotnet-ef --version 8.0.*`) — it is not in the repo.

`Hosting_System.Api/appsettings.json` is git-ignored; create it from `appsettings.example.json` (`ConnectionStrings:DefaultConnection`, `EmailSettings:*` for Gmail SMTP). There is no backend test project.

Database: currently SQL Server 2022 (no SQL Server 2025 yet, so no native `VECTOR` type or vector functions).

**Current DB state (as of 2026-12-09):** `Hosting` database on `LAPTOP-NHI714PI`. Migrations are up to date (3 migrations applied). There are 26 legacy listings (all past dates, most Closed) and 11 active seed listings (Ids 27–37, dates Jan–Mar 2027, Status=Open) across Jerusalem, Bnei Brak, Beitar Illit, Modi'in Illit, Beit Shemesh, and Elad. Users 1–6 and 15 exist.

### Frontend (run from `Frontend/`)

```bash
npm install
npm start                 # ng serve → http://localhost:4200
npm run build
npm test                  # Vitest via ng test
npx ng test --include src/services/auth_serv/auth-service.spec.ts   # single spec file
```

Prettier config lives in `package.json` (printWidth 100, single quotes, Angular parser for HTML). No linter is configured.

## Architecture

### Backend layering

Four projects; dependencies point inward toward `Core`:

- **Hosting_System.Core** — domain models (EF entities), `Resources` (DTOs sent over HTTP), repository and service *interfaces*, enums, and the AutoMapper `MappingProfile`.
- **Hosting_System.Data** — `Context` (EF Core DbContext) plus repository implementations in the folder `DateRepository/` (sic) and `EmailService` (MailKit). Migrations live here.
- **Hosting_System.Service** — business logic implementing the `I*Service` interfaces.
- **Hosting_System.Api** — controllers, `Program.cs` (all DI registrations are here), `GlobalExceptionHandler`.

Request flow: Controller → `I*Service` (maps Resource ⇄ Model via AutoMapper) → `I*Repository` (EF queries) → `SaveAsync()` called explicitly by the service. Repositories' `Add/Update/Delete` do not save.

Namespaces are inconsistent (`HostingSystem.*` vs `Hosting_System.*`, and `Hosting_System.Core.Resources.HostingSystem.Core.Resources` for `BookingResource`); check the actual namespace of a type before adding a `using`.

Error handling: throw `KeyNotFoundException` → 404, `ApplicationException` → 400, anything else → 500, all as `{ message }` JSON via `GlobalExceptionHandler`.

Route prefixes differ per controller: `/Users`, `/HostingListing`, but `/api/Booking`.

### Domain state machine

`HostingListing.Status`: `Open` → `InProcess` (when a booking is created) → `Closed` (when a booking is approved, or the listing is "deleted"). `DELETE /HostingListing/{id}` is a soft delete that sets `Closed`.
`Booking.Status`: `Pending` → `Approved` / `Declined`. Approving one booking declines the other pending bookings on that listing; declining reopens the listing. Status changes and new bookings send emails via `IEmailService` (failures are caught and logged, not thrown).

Public listing queries (`GetAll`, `cities`, `search` without `userId`) only return non-`Closed` listings with `Date >= today`; passing `userId` to search bypasses that filter (used by the personal area).

### Spatial search

`HostingListing.Location` is a NetTopologySuite `Point` (SRID 4326, X = longitude, Y = latitude). The SQL Server provider is registered with `UseNetTopologySuite()`. `MappingProfile` converts between the resource's `Longitude`/`Latitude` and `Location`. `HostingListingRepository.SearchAsync` filters by `Location.Distance(p) <= distanceInKm / 111` (degrees approximation, default 10 km). Search parameters are built in `HostingListingController.Search` → `HostingListingService.SearchAsync` → repository; adding a filter means touching all three plus `IHostingListingService`/`IHostingListingRepository` and the frontend `ListingFilters`.

### Frontend

- Standalone components under `src/components/<area>/`, services under `src/services/`, plain TS models under `src/classes/`. Routes in `src/app/app.routes.ts`; there are no guards.
- API base URLs are hard-coded per service as `https://localhost:7162/...` (no environment files).
- State uses signals: `AuthService.currentUser` (persisted to `localStorage` under `currentUser`; there are no tokens, the backend has no auth) and `HostingListingService.listings`.
- `HostingListingService.searchListings` turns a `ListingFilters` object into query params, skipping empty values; keys must match the backend `Search` parameter names.
- Enums are sent as numbers and must match the C# values in `Hosting_System.Core/Enums/Enum.cs`.
- Google Maps / Places (`@angular/google-maps`, script loaded in `src/index.html`) is used in create/edit listing for address → coordinates.

UI strings and email texts are in Hebrew.

## AI smart search (branch `feature/smart-search`)

Goal: a free-text search box; the AI turns a Hebrew sentence into the existing search parameters, the server runs the existing search, and the AI returns the results with a short explanation.

### What is already implemented

**`IAiSearchService`** — `Core/Services/IAiSearchService.cs`. Records and methods:

- `ConversationTurn(string Role, string Text)` — one message in history (`"user"` or `"model"`).
- `SmartSearchRequest(string Sentence, IEnumerable<ConversationTurn>? History = null)` — the main search request; History carries previous turns for multi-turn conversation.
- `SmartSearchResult(string Reply, IEnumerable<HostingListingResource> Listings, int InputTokens, int OutputTokens)` — the response returned to the controller.
- `AiSearchParameters`, `SearchExtractResult` — older extraction-only records, kept for the `/extract` endpoint.
- `SmartSearchAsync(SmartSearchRequest, CancellationToken)` — the main method (full loop).
- `AskAsync`, `ExtractSearchParamsAsync` — kept for the `/ping` and `/extract` endpoints.

**`AiSearchService`** — `Service/Services/AiSearchService.cs`. Uses **`Google.GenAI` 1.4.0**.

- `BuildSystemInstruction()` — built per-call; includes today's date in Israel timezone so Gemini resolves "מחר"/"שבת הבאה". Instructs Gemini to reply in 1–2 sentences of plain text (no Markdown), use gender-neutral Hebrew ("נמצאו", "לא נמצאו", "מומלץ"), suggest widening the search when results are empty, and **omit fields with no value entirely — never include null values in FunctionCall args** (critical: null in a numeric field causes the Google.GenAI SDK to throw).
- `SearchListingsTool` — static `Tool` with a `search_listings` FunctionDeclaration (7 fields: city, date, NumOfGuests, type, sector, guestType, distanceInKm).
- `SmartSearchAsync` — full tool-use loop (up to 3 rounds):
  1. Builds a `List<Content>` history from `request.History` + new sentence.
  2. Calls Gemini inside an inner try-catch; logs round number, history size and model id.
  3. If Gemini returns a FunctionCall for `search_listings`: runs `ParseAndValidate` → if errors, adds the error as a plain-text user message (no DB call); if valid, runs `IHostingListingService.SearchAsync` and adds the result count as a plain-text user message.
  4. **Synthetic history pattern**: instead of putting FunctionCall/FunctionResponse objects in the history (unreliable with Gemini 2.5 thinking-mode responses), uses plain text turns — `model: "מחפש לפי הפרמטרים..."` + `user: "תוצאות החיפוש: נמצאו N מקומות..."`.
  5. If Gemini returns text: returns `SmartSearchResult` with the reply and the last set of listings.
  6. After 3 rounds with no text reply, falls back to a fixed Hebrew message.
  7. 30 s timeout via `CancellationTokenSource.CreateLinkedTokenSource`; `OperationCanceledException` caught with `when (!cancellationToken.IsCancellationRequested)` returns a friendly message instead of a 500.
  8. Inner catch around `GenerateContentAsync` for `InvalidOperationException` with "Number/Null" message — if listings already found, returns them; otherwise breaks to fallback.
  9. Outer catch for `InvalidOperationException | HttpRequestException` — distinguishes quota errors ("quota"/"RESOURCE_EXHAUSTED"/"429") from other technical errors, returns a friendly Hebrew message.
- `ParseAndValidate` — validates all 7 fields. Guard at top: if `args.ValueKind != JsonValueKind.Object`, returns empty validation (no errors). Validates: `type` ∈ {1,2}, `sector` ∈ {1,2,3,4}, `guestType` ∈ {1,2,3}, `NumOfGuests > 0`, `distanceInKm > 0`, date format `yyyy-MM-dd`, date ≥ today in Israel timezone. Invalid values are reported as errors (not silently dropped).
- `call.Args` null safety: `call.Args != null ? SerializeToElement(call.Args) : SerializeToElement(new {})` — guards against SDK returning null args.
- `TodayInIsrael()` — tries `"Israel Standard Time"` (Windows), falls back to `"Asia/Jerusalem"`, then UTC+2.
- `MaxOutputTokens = 500`.

**`AiSearchController`** — `Api/Controllers/AiSearchController.cs`. One route:
- `POST /api/AiSearch/search` — receives `SmartSearchRequest`, returns `{ reply, listings, inputTokens, outputTokens }`.

**Bug fixes:**
- `HostingListingRepository.SearchAsync`: changed `GuestCount == NumOfGuests` → `GuestCount >= NumOfGuests` (was exact match; should be "at least N guests").
- System instruction: changed "השאר שדות חסרים כ-null" → "השמט שדות חסרים לחלוטין" — prevents Google.GenAI SDK from throwing `InvalidOperationException` when it encounters null in a numeric FunctionCall arg field.

**DI**: `builder.Services.AddScoped<IAiSearchService, AiSearchService>()` in `Program.cs`.

### Configuration (user-secrets of `Hosting_System.Api`)

```
Gemini:ApiKey   — the Google AI Studio API key (never in appsettings.json or git)
Gemini:Model    — model id, e.g. gemini-2.5-flash (default if absent: gemini-2.5-flash)
```

Set with: `dotnet user-secrets set "Gemini:Model" "gemini-2.5-flash" --project Hosting_System.Api`

**Tested and working as of 2026-12-14.** `gemini-2.0-flash-lite` is deprecated; use `gemini-2.5-flash` or newer.

### Google.GenAI SDK notes

- `Client` is in namespace `Google.GenAI`; config types (`GenerateContentConfig`, `Content`, `Part`, `Tool`, `FunctionDeclaration`, `Schema`) are in `Google.GenAI.Types`.
- `SystemInstruction` is a `Content` object (not a plain string).
- Token counts are on `response.UsageMetadata?.PromptTokenCount` / `.CandidatesTokenCount` — wrap in `try{}catch{}` since the SDK may throw if Gemini returns null in a numeric metadata field.
- Tool calling: set `GenerateContentConfig.Tools`. Check `response.Candidates[0].Content.Parts` for a `Part` with `.FunctionCall != null`. Parse `FunctionCall.Args` via `JsonSerializer.SerializeToElement(call.Args)`.
- **Critical SDK gotcha**: Gemini 2.5 Flash (thinking mode) may include `null` for numeric fields in FunctionCall args. The SDK throws `InvalidOperationException: "element of type 'Number', but target is 'Null'"` when this happens. Fix: instruct Gemini to omit fields rather than null them, add a `ValueKind != Object` guard in ParseAndValidate, and add a null check on `call.Args` before serializing.
- Do **not** put `FunctionCall`/`FunctionResponse` Content objects back into history — the SDK fails to re-serialize them reliably for Gemini 2.5 thinking-mode responses. Use synthetic plain-text turns instead.

### Frontend (completed session 4)

- `AiSearchService` — `Frontend/src/services/ai-search/ai-search.service.ts`. Calls `POST /api/AiSearch/search`, keeps conversation history in a Signal.
- Smart search toggle integrated into `ListingList` (`/listingList`): toggle buttons "חיפוש רגיל / חיפוש חכם", AI search bar, reply card, and **shared results grid** (`listingService.listings()`).

**Out of scope:** booking, payments, or editing listings through the AI.
