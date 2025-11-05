# GitHub Search Demo

Full-stack sample that demonstrates a GitHub repositories search experience built with an Angular 17 front-end and a .NET 6 Web API back-end. It proxies GitHub search requests, secures access with JWT authentication, and stores user bookmarks in a custom in-memory session store.

## Features

- Angular 17 standalone application styled with Angular Material
- Authentication flow with JWT tokens and guarded routes
- Repository search results proxied through the API to avoid exposing GitHub tokens
- Bookmark management persisted per user session on the server
- Material responsive layout with dedicated pages for search and saved bookmarks

## Prerequisites

- Node.js 18+
- npm 9+
- .NET 6 SDK

## Installation

```bash
npm install --prefix client
```

```bash
dotnet restore
```

## Running the project

### Start the API

```bash
dotnet run --project server/GitHubSearch.Api.csproj
```

The API listens on `https://localhost:7251` (and `http://localhost:5273`).

### Start the Angular client

```bash
npm start --prefix client
```

Angular dev server runs on `http://localhost:4200` and proxies requests to the API.

### Default credentials

```
Email: demo@fintek.co.il
Password: Fintek123!
```

## Testing & builds

```bash
npm run test --prefix client   # Angular unit tests
npm run build --prefix client  # Production build
```

```bash
dotnet test                   # Backend tests (none yet, runs build)
```

## Configuration

- API JWT and CORS settings are stored in `server/appsettings*.json`.
- Client API base URL is configured in `client/src/environments/*`.

## API Endpoints

- `POST /api/auth/login` – authenticate user and receive JWT token
- `GET /api/repositories/search?query=...` – search GitHub repositories
- `GET /api/bookmarks` – list bookmarked repositories for the current user
- `POST /api/bookmarks` – add a bookmark (send repository payload)
- `DELETE /api/bookmarks/{id}` – remove a bookmark

## Notes

- The session store is in-memory for demo purposes and resets on API restart.
- Angular build may show a bundle size warning until budgets are adjusted.
