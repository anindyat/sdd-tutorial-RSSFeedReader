# Research: MVP RSS Subscriptions

## Decision: Use the documented two-project web architecture

- **Decision**: Keep subscription ownership in an ASP.NET Core Web API and provide the user
  journey through a Blazor WebAssembly frontend.
- **Rationale**: This matches the stakeholder technology selection and preserves a clear
  boundary between data operations and presentation while keeping the MVP small.
- **Alternatives considered**: A single client-only application was rejected because the
  project goals explicitly establish a backend API and frontend split for future growth.

## Decision: Store subscriptions in memory for one session

- **Decision**: Use an ordered in-memory collection owned by the backend service.
- **Rationale**: The MVP is a local proof of concept and explicitly defers persistence. This
  avoids database setup while satisfying add-and-list behavior.
- **Alternatives considered**: File or database persistence was rejected as out of scope and
  would add lifecycle and migration concerns before the core journey is proven.

## Decision: Expose only add and list operations

- **Decision**: Define a minimal subscription contract with a list operation and an add
  operation. The add operation accepts a non-empty URL and does not fetch or parse its feed.
- **Rationale**: These operations map directly to the MVP requirements and prevent accidental
  expansion into fetching, validation, removal, or polling.
- **Alternatives considered**: Feed validation and parsing were rejected because the product
  documents explicitly defer them to the Extended-MVP.

## Decision: Validate behavior at three levels

- **Decision**: Cover the subscription service with unit tests, the HTTP contract with
  integration tests, and the end-to-end journey with browser acceptance checks.
- **Rationale**: The constitution requires verifiable quality, and each layer catches a
  different failure: state rules, API wiring, or user-visible behavior.
- **Alternatives considered**: Browser-only testing was rejected because it gives weaker
  diagnosis for state and contract failures.
