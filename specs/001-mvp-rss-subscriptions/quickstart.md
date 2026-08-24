# Quickstart: MVP RSS Subscriptions

This guide validates the feature through the user-visible flow and its supporting API contract.

## Prerequisites

- A current .NET SDK compatible with the repository projects.
- A browser supported by the local Blazor WebAssembly application.
- Two terminals opened at the repository root.

## Start the backend

From the first terminal:

```powershell
dotnet run --project backend/RSSFeedReader.Api
```

Confirm the backend starts without errors and note its configured HTTP URL.

## Start the frontend

From the second terminal:

```powershell
dotnet run --project frontend/RSSFeedReader.UI
```

Open the configured frontend URL in a browser. Confirm the frontend configuration points to
 the backend URL and that the backend CORS policy allows the frontend origin.

## Validate the primary journey

1. Open the subscriptions page with an empty list.
2. Enter `https://example.com/feed.xml`.
3. Submit the URL.
4. Confirm the URL appears as one list entry within 10 seconds.
5. Enter `https://example.org/atom.xml` and submit it.
6. Confirm both entries remain visible in insertion order.

## Validate edge cases

1. Submit an empty value and confirm the list is unchanged.
2. Submit `https://example.com/feed.xml` again and confirm it appears as a distinct entry.
3. Confirm that submitting a URL does not display feed items or require a remote feed request.
4. Restart the application and confirm that persistence is not required for MVP acceptance.

## Contract checks

Use the operations in [contracts/api.md](contracts/api.md) to verify that:

- `GET /api/subscriptions` returns `200 OK` and the current ordered list.
- `POST /api/subscriptions` with a non-empty URL creates one entry.
- An empty submission returns `400 Bad Request` and leaves the list unchanged.

The entity rules are documented in [data-model.md](data-model.md).
