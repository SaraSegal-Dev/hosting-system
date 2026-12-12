# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Full-stack hosting-listing and booking app: ASP.NET Core 8 Web API (`Backend/`) + Angular 21 standalone client (`Frontend/`).

## Working style

אני לומדת. לפני כל שינוי, הסבר בעברית מה אתה מתכנן ולמה. אחרי השינוי, עבור איתי על הקוד חלק אחרי חלק. בשכבת הבינה המלאכותית, הצג קודם תוכנית, ושנה קבצים רק אחרי שאישרתי.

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

- **`IAiSearchService`** — `Core/Services/IAiSearchService.cs`. Two methods:
  - `AskAsync(string prompt, CancellationToken)` → `AiSearchResult(Reply, InputTokens, OutputTokens)` — simple text ping.
  - `ExtractSearchParamsAsync(string sentence, CancellationToken)` → `SearchExtractResult(Params, ClarifyingQuestion)` — tool-use extraction.
- **Records** in `Core/Services/IAiSearchService.cs`:
  - `AiSearchParameters(City, Date, Type, Sector, GuestType, NumOfGuests, DistanceInKm)` — all nullable.
  - `SearchExtractResult(AiSearchParameters? Params, string? ClarifyingQuestion)` — one field is non-null; both null only on unexpected SDK responses.
- **`AiSearchService`** — `Service/Services/AiSearchService.cs`. Uses **`Google.GenAI` 1.4.0**. System instruction is built per-call via `BuildSystemInstruction()` and includes `DateTime.Today` so Gemini resolves "מחר"/"בשבוע הבא". Static `SearchListingsTool` defines the `search_listings` function with 7 fields (city, date, NumOfGuests, type, sector, guestType, distanceInKm), each with a Hebrew description. Mode is `AUTO` — Gemini either calls the tool (→ Params) or returns a clarifying question (→ ClarifyingQuestion). `MaxOutputTokens = 200`. CancelAfter 15 s.
- **`AiSearchController`** — `Api/Controllers/AiSearchController.cs`. Two routes:
  - `POST /api/AiSearch/ping` — simple text exchange.
  - `POST /api/AiSearch/extract` — returns `SearchExtractResult` as JSON.
- **DI**: `builder.Services.AddScoped<IAiSearchService, AiSearchService>()` in `Program.cs`.

### Configuration (user-secrets of `Hosting_System.Api`)

```
Gemini:ApiKey   — the Google AI Studio API key (never in appsettings.json or git)
Gemini:Model    — model id, e.g. gemini-2.5-flash (default if absent: gemini-2.5-flash)
```

Set with: `dotnet user-secrets set "Gemini:Model" "gemini-2.5-flash" --project Hosting_System.Api`

**Tested and working as of 2026-12-09.** `gemini-2.0-flash-lite` is deprecated; use `gemini-2.5-flash` or newer.

### Google.GenAI SDK notes

- `Client` is in namespace `Google.GenAI`; config types (`GenerateContentConfig`, `Content`, `Part`, `Tool`, `FunctionDeclaration`, `Schema`, `ToolConfig`, `FunctionCallingConfig`, `FunctionCallingConfigMode`) are in `Google.GenAI.Types`.
- `SystemInstruction` is a `Content` object (not a plain string).
- Token counts are on `response.UsageMetadata.PromptTokenCount` / `.CandidatesTokenCount`.
- `response.Text` is a convenience property that returns `Candidates[0].Content.Parts[0].Text`.
- Tool calling: set `GenerateContentConfig.Tools`. Check `response.Candidates[0].Content.Parts` for a `Part` with `.FunctionCall != null`. Parse `FunctionCall.Args` via `JsonSerializer.SerializeToElement(call.Args)` — the runtime type is SDK-internal; JSON serialization is safe across versions.
- `FunctionCallingConfigMode.Any` forces a tool call every time; `Auto` (default, no `ToolConfig` needed) lets Gemini choose between calling the tool and returning text.

### Still to build

- **Full tool-use loop**: after extracting `AiSearchParameters`, run `IHostingListingService.SearchAsync`, send results back to Gemini as a `FunctionResponse` part, and return Gemini's final Hebrew reply together with the listings.
- Validate every value the AI returns before searching (positive guest count, valid dates, known enum values).
- Multi-turn conversation: carry previous messages so Gemini remembers what was asked.
- Angular: `SmartSearchComponent` (search box + results) and `AiSearchService` (calls server, keeps conversation in a Signal).
- Out of scope: booking, payments, or editing listings through the AI.
