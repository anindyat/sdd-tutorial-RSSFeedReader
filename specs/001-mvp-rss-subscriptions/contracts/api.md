# API Contract: MVP RSS Subscriptions

The backend exposes a minimal HTTP contract for the frontend. The contract manages the current
in-memory subscription list only. It MUST NOT fetch or parse feed content.

## List Subscriptions

`GET /api/subscriptions`

Returns all subscriptions in insertion order.

### Success response

- Status: `200 OK`
- Content type: `application/json`
- Body:

```json
[
  { "url": "https://example.com/feed.xml" },
  { "url": "https://example.org/atom.xml" }
]
```

An empty list is returned as `[]`.

## Add Subscription

`POST /api/subscriptions`

Adds one subscription to the current session.

### Request

- Content type: `application/json`
- Body:

```json
{ "url": "https://example.com/feed.xml" }
```

### Success response

- Status: `201 Created`
- Content type: `application/json`
- Body:

```json
{ "url": "https://example.com/feed.xml" }
```

The response identifies the newly added entry. The frontend then displays the updated list.

### Empty submission response

- Status: `400 Bad Request`
- The subscription list remains unchanged.
- The response MUST NOT expose server internals.

### MVP behavior

- The service MUST accept syntactically unvalidated, non-empty URL text.
- Duplicate URL submissions MUST create distinct entries.
- The request MUST NOT initiate feed retrieval or parsing.
- Authentication is outside MVP scope.
