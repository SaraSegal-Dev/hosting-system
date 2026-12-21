# Hosting Management & Booking System

A full-stack web application for managing hosting listings, location-based search, and booking workflows.

The system was developed using **ASP.NET Core Web API and Angular**, with a layered backend architecture, **Entity Framework Core**, **SQL Server**, the **Repository Pattern**, **Dependency Injection**, and **Angular Standalone Components with Signals**.

## Overview

The application provides a platform for users to create and manage hosting listings, search for suitable accommodations based on multiple criteria, and manage booking requests through a complete booking workflow.

The system also supports geographical data and distance-based listing search using **SQL Server spatial capabilities and NetTopologySuite**.

## Key Features

* User registration and sign-in
* User profile management
* Create, update and close hosting listings
* Browse available hosting listings
* Search and filter listings by:

  * Location
  * City
  * Date
  * Listing type
  * Hosting sector
  * Guest type
  * Number of guests
  * Geographic coordinates
  * Distance
* Location-based search using spatial data
* Booking request creation
* Booking status management
* Separate booking views for:

  * Booking initiators
  * Listing owners
* Personal area for managing listings and booking activity
* Email notifications for user registration and booking events
* RESTful API communication between the Angular client and ASP.NET Core backend
* Centralized exception handling
* Swagger / OpenAPI API documentation

## Technology Stack

### Backend

* C#
* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* NetTopologySuite
* AutoMapper
* MailKit
* Swagger / OpenAPI
* Dependency Injection
* Repository Pattern
* Layered Architecture

### Frontend

* Angular
* TypeScript
* Standalone Components
* Angular Signals
* Angular Router
* Angular HttpClient
* RxJS
* Reactive client-side state management
* Google Maps / Places integration

## Architecture

The backend follows a layered architecture that separates API concerns, business logic, data access, and shared domain contracts.

```text
┌───────────────────────────────┐
│       Angular Frontend        │
│                               │
│ Standalone Components         │
│ Angular Services              │
│ Signals / Reactive State      │
│ Angular Router                │
└───────────────┬───────────────┘
                │
                │ HTTP / REST API
                ▼
┌───────────────────────────────┐
│       ASP.NET Core API        │
│                               │
│ Controllers                  │
│ Exception Handling            │
│ Swagger / OpenAPI             │
└───────────────┬───────────────┘
                │
                ▼
┌───────────────────────────────┐
│        Service Layer          │
│                               │
│ Business Logic                │
│ Validation / Workflows        │
│ DTO / Resource Mapping        │
└───────────────┬───────────────┘
                │
                ▼
┌───────────────────────────────┐
│       Repository Layer        │
│                               │
│ Repository Interfaces         │
│ Entity Framework Core         │
│ Data Access                   │
└───────────────┬───────────────┘
                │
                ▼
┌───────────────────────────────┐
│          SQL Server           │
│                               │
│ Relational Data               │
│ Spatial Data                  │
└───────────────────────────────┘
```

## Backend Project Structure

```text
Backend/
└── Hosting_System/
    ├── Hosting_System.Api/
    │   ├── Controllers/
    │   ├── Program.cs
    │   └── GlobalExceptionHandler.cs
    │
    ├── Hosting_System.Core/
    │   ├── Models/
    │   ├── Resources/
    │   ├── Repositories/
    │   ├── Services/
    │   ├── Mapping/
    │   └── Enums/
    │
    ├── Hosting_System.Data/
    │   ├── DateRepository/
    │   ├── Migrations/
    │   └── Context.cs
    │
    └── Hosting_System.Service/
        └── Services/
```

### API Layer

The API layer exposes HTTP endpoints for users, hosting listings and bookings.

Main controllers include:

* `UsersController`
* `HostingListingController`
* `BookingController`

### Service Layer

The service layer contains the application's business logic and coordinates between repositories and API resources.

Main services include:

* `UserService`
* `HostingListingService`
* `BookingService`

### Data Access Layer

The data layer uses **Entity Framework Core** with SQL Server.

Repository abstractions separate data access from business logic and include repositories for:

* Users
* Hosting listings
* Bookings
* Email services

### Database

The application uses **SQL Server** with **Entity Framework Core migrations**.

Spatial functionality is implemented using:

* NetTopologySuite
* SQL Server spatial support
* Geographic coordinates
* Distance-based filtering

## Frontend Structure

```text
Frontend/
├── public/
├── src/
│   ├── app/
│   ├── classes/
│   ├── components/
│   └── services/
│
├── angular.json
├── package.json
├── package-lock.json
└── tsconfig.json
```

The Angular application uses **Standalone Components** and organizes functionality into reusable components and services.

### Main Angular Areas

* Authentication
* Hosting listings
* Listing details
* Listing creation and editing
* Booking creation
* Personal area
* Navigation
* User management

## State Management

The application uses **Angular Signals** for reactive client-side state.

For example, the authentication service maintains the current user as a Signal, while the hosting listing service maintains the current listing collection using a Signal.

This allows components to reactively consume application state without relying on a centralized external state-management library.

## Location-Based Search

Hosting listings contain geographic information including latitude, longitude, city and address.

The backend converts geographic coordinates into spatial `Point` objects using **NetTopologySuite** and performs distance-based filtering when geographic search parameters are supplied.

The Angular client also integrates with **Google Maps / Places** functionality for address selection and geographic coordinates.

## Booking Workflow

The booking functionality supports a request-based workflow between guests and hosting-listing owners.

A typical flow is:

```text
User
  │
  ▼
Browse Listings
  │
  ▼
View Listing Details
  │
  ▼
Create Booking Request
  │
  ▼
Pending
  │
  ├───────────────┐
  ▼               ▼
Approved       Declined
  │
  ▼
Booking Management
```

Users can view bookings they initiated, while listing owners can manage booking requests associated with their listings.

## API Endpoints

### Users

```text
GET    /Users/{id}
POST   /Users/signup
POST   /Users/signin
PUT    /Users
```

### Hosting Listings

```text
GET    /HostingListing
GET    /HostingListing/{id}
POST   /HostingListing
PUT    /HostingListing
DELETE /HostingListing/{id}

GET    /HostingListing/user/{id}
GET    /HostingListing/cities
GET    /HostingListing/search
```

### Bookings

```text
POST   /api/Booking
PUT    /api/Booking/status
GET    /api/Booking/initiator/{userId}
GET    /api/Booking/owner/{userId}
DELETE /api/Booking/{id}
```

## AI Smart Search

The system includes an AI-powered smart search built on **Google Gemini** (via the `Google.GenAI` SDK).

A user types a free-text sentence in Hebrew — for example "דירה לזוג בירושלים לשבת הקרובה" — and the AI extracts the search parameters, runs the existing search, and returns a short explanatory reply alongside the results.

### How it works

1. The Angular client sends the sentence and the conversation history to `POST /api/AiSearch/search`.
2. `AiSearchService` (backend) calls Gemini with a `search_listings` tool definition.
3. Gemini returns a `FunctionCall` with extracted parameters (city, date, guests, type, sector, guest type, distance).
4. The backend validates every value and runs the existing `HostingListingService.SearchAsync`.
5. Results are fed back to Gemini, which writes a 1–2 sentence Hebrew reply.
6. The controller returns `{ reply, listings, inputTokens, outputTokens }` to the client.

Multi-turn conversation is supported: each request carries the previous turns so the AI can answer follow-up questions in context.

### Key design decisions

- **The AI never touches the database.** It only requests that the search tool be called; all data access goes through the existing service and repository layers.
- **Every value the AI returns is validated in code** before the search runs (positive guest count, valid date ≥ today, known enum values).
- **The API key is stored only in user-secrets** of `Hosting_System.Api` and never reaches the browser or git.
- **Synthetic history** is used instead of `FunctionCall`/`FunctionResponse` objects in the conversation history, to work around a known issue with Gemini 2.5 thinking-mode responses.

### New components

| Layer | Component | Role |
|-------|-----------|------|
| Core | `IAiSearchService` | Interface defining `SmartSearchAsync` and supporting records |
| Service | `AiSearchService` | Gemini tool-use loop, parameter extraction, validation |
| Api | `AiSearchController` | `POST /api/AiSearch/search` endpoint |
| Angular service | `AiSearchService` | Calls the server endpoint, keeps conversation history in a Signal |
| Angular UI | Search mode toggle in `ListingList` | Toggle between regular filters and free-text AI search; shared results grid |

### Configuration

```
Gemini:ApiKey   — Google AI Studio API key (user-secrets only, never in git)
Gemini:Model    — model id, e.g. gemini-2.5-flash
```



### Prerequisites

Make sure the following are installed:

* .NET 8 SDK
* SQL Server
* Node.js
* Angular CLI
* Git

### Clone the Repository

```bash
git clone <repository-url>
cd hosting-system
```

## Backend Setup

Navigate to the backend project:

```bash
cd Backend/Hosting_System
```

Create a local `appsettings.json` file based on:

```text
Hosting_System.Api/appsettings.example.json
```

Configure:

* SQL Server connection string
* SMTP server
* Email address
* SMTP application password

Sensitive credentials should never be committed to source control.

Apply the Entity Framework Core migrations and run the API.

Swagger is available when the application is running in the Development environment.

## Frontend Setup

Navigate to the Angular application:

```bash
cd Frontend
```

Install dependencies:

```bash
npm install
```

Run the development server:

```bash
ng serve
```

The Angular client communicates with the ASP.NET Core Web API running locally.

## Configuration

The project intentionally excludes sensitive and machine-specific files from source control.

The following files should remain local:

```text
appsettings.json
appsettings.Development.json
.env
node_modules/
bin/
obj/
.vs/
.angular/
```

An example configuration file is provided as:

```text
appsettings.example.json
```

## Design Patterns & Practices

The project demonstrates several common software engineering practices:

* Layered Architecture
* Repository Pattern
* Dependency Injection
* Separation of Concerns
* Service Layer
* DTO / Resource-based API contracts
* Entity Framework Core
* RESTful API design
* Reactive state management
* Angular Standalone Components
* Spatial data processing

## Project Goals

The project was developed as a full-stack academic final project with an emphasis on:

* Full-stack web development
* Client-server architecture
* REST API design
* Database-driven application development
* Separation of responsibilities
* Reusable services and components
* Location-aware search
* Booking workflow management

## Author

**Sara Segal**

Final Project — Full-Stack Web Application
