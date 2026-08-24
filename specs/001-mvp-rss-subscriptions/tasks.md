---

description: "Task list for MVP RSS subscription implementation"
---

# Tasks: MVP RSS Subscriptions

**Input**: Design documents from `/specs/001-mvp-rss-subscriptions/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/api.md](contracts/api.md), and
[quickstart.md](quickstart.md)

**Tests**: Included because the constitution requires verifiable quality and the plan defines
unit, integration, and browser acceptance checks.

**Organization**: Tasks are grouped by user story to enable independent implementation and
validation.

## Phase 1: Setup

- [X] T001 Create the backend and frontend project structure from the plan in `backend/` and `frontend/`
- [X] T002 [P] Create the solution and project configuration files in `RSSFeedReader.slnx`, `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`, `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`, and `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [X] T003 [P] Add local launch and API configuration in `backend/RSSFeedReader.Api/Properties/launchSettings.json`, `frontend/RSSFeedReader.UI/Properties/launchSettings.json`, and `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`

## Phase 2: Foundational

- [X] T004 Configure the backend service registration, JSON behavior, CORS policy, and startup pipeline in `backend/RSSFeedReader.Api/Program.cs`
- [X] T005 [P] Configure the frontend HTTP client and application startup in `frontend/RSSFeedReader.UI/Program.cs`
- [X] T006 [P] Remove template demo pages and navigation entries from `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, leaving one root subscriptions route
- [X] T007 Verify the clean backend and frontend builds after foundational setup using the commands in `specs/001-mvp-rss-subscriptions/quickstart.md` and the project files in `backend/` and `frontend/`

## Phase 3: User Story 1 - Add and View Subscriptions (Priority: P1)

**Goal**: A local user can submit a non-empty RSS or Atom feed URL and immediately see every
current subscription as a distinct ordered list entry.

**Independent Test**: Start both projects, open the subscriptions page, add two URLs, confirm
both remain visible in insertion order, submit an empty value and confirm the list is unchanged,
and submit a duplicate URL and confirm it is displayed as a separate entry.

### Tests for User Story 1

- [X] T008 [P] [US1] Add unit tests for append, insertion order, duplicate entries, and empty-value behavior in `backend/RSSFeedReader.Api.Tests/SubscriptionServiceTests.cs`
- [X] T009 [P] [US1] Add API contract tests for list, successful add, and empty submission responses in `backend/RSSFeedReader.Api.Tests/SubscriptionApiTests.cs`
- [X] T010 [P] [US1] Add browser acceptance coverage for add-and-list, empty submission, duplicate submission, and no-feed-fetch behavior in `frontend/RSSFeedReader.UI/Tests/` and validate it through the browser flow in `specs/001-mvp-rss-subscriptions/quickstart.md`

### Implementation for User Story 1

- [X] T011 [US1] Define the subscription and request/response models in `backend/RSSFeedReader.Api/Models/Subscription.cs` and `backend/RSSFeedReader.Api/Models/SubscriptionRequest.cs`
- [X] T012 [US1] Implement the session-scoped ordered subscription service in `backend/RSSFeedReader.Api/Services/SubscriptionService.cs`
- [X] T013 [US1] Expose `GET /api/subscriptions` and `POST /api/subscriptions` with empty-input handling in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [X] T014 [US1] Implement the subscription API client in `frontend/RSSFeedReader.UI/Services/SubscriptionClient.cs`
- [X] T015 [US1] Implement the subscriptions page input, submit interaction, and ordered list display in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T016 [US1] Update frontend navigation and root routing to expose the subscriptions page in `frontend/RSSFeedReader.UI/Layout/NavMenu.razor` and `frontend/RSSFeedReader.UI/App.razor`
- [X] T017 [US1] Run the unit, API contract, and browser acceptance checks and resolve failures in `backend/RSSFeedReader.Api.Tests/` and `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

## Phase 4: Polish and Cross-Cutting Concerns

- [X] T018 [P] Review diagnostics and error responses in `backend/RSSFeedReader.Api/` to ensure empty submissions and failures expose no server internals
- [X] T019 [P] Verify API base URL, frontend origin, ports, and CORS settings across `backend/RSSFeedReader.Api/Properties/launchSettings.json`, `frontend/RSSFeedReader.UI/Properties/launchSettings.json`, and `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [X] T020 Run the complete validation flow in `specs/001-mvp-rss-subscriptions/quickstart.md` and record MVP acceptance results in `specs/001-mvp-rss-subscriptions/quickstart.md`

## Dependencies and Execution Order

### Dependency Graph

```text
T001 -> T002, T003
T002 -> T004, T005, T006
T004, T005, T006 -> T007
T007 -> T008, T009, T010, T011
T011 -> T012 -> T013 -> T014 -> T015 -> T016 -> T017
T008, T009, T010 -> T017
T017 -> T018, T019, T020
```

### User Story Completion Order

- **US1**: Depends on the setup and foundational phases; it is the only user story and is the complete MVP.

## Parallel Execution Examples

### Setup

- T002 and T003 can run in parallel after T001 because they modify separate configuration files.
- T004, T005, and T006 can run in parallel after T002 because they modify separate backend/frontend startup surfaces.

### User Story 1

- T008, T009, and T010 can run in parallel after foundational setup because they are independent validation files.
- T011 can proceed with the test tasks; after the models exist, T012 and the controller/client/page work follow the dependency chain.

### Polish

- T018 and T019 can run in parallel after US1 implementation; T020 follows their configuration and diagnostics checks.

## Implementation Strategy

1. Complete setup and foundational configuration, then verify both projects build.
2. Deliver US1 as the sole MVP increment: session-only add and list behavior.
3. Validate service rules, API responses, and the browser journey independently.
4. Finish with configuration, diagnostics, and quickstart validation.
5. Defer feed fetching, parsing, persistence, removal, authentication, polling, and rich content
   rendering to separately approved features.
