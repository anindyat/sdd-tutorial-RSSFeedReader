# Data Model: MVP RSS Subscriptions

## Subscription

Represents one feed URL submitted by the local user.

### Fields

- `url`: The submitted RSS or Atom feed URL as entered by the user.
- `position`: The subscription's order in the current session list.

### Rules

- A non-empty URL MUST be added as one distinct subscription.
- An empty submission MUST NOT create a subscription.
- Duplicate URLs remain distinct entries for MVP.
- URL validity is not checked in MVP.
- No feed content, title, metadata, or fetched state is stored.

## Subscription List

Represents the ordered collection of subscriptions available during the current application
session.

### Relationships

- Contains zero or more `Subscription` entries.
- Each entry is independently displayed.

### Lifecycle

1. Starts empty when the application session begins.
2. A non-empty submission appends one `Subscription`.
3. The list is returned in insertion order.
4. The list MAY be discarded when the application session ends.

## State Transitions

```text
Empty list --add non-empty URL--> List with one or more subscriptions
List with subscriptions --add non-empty URL--> List with one additional subscription
Any list --add empty value--> unchanged list
```
