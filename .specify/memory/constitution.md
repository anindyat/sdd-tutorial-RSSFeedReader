<!--
Sync Impact Report
- Version change: unratified scaffold -> 1.0.0
- Modified principles: scaffold placeholders -> five project principles
- Added sections: Security and Technology Constraints; Development Workflow and Quality Gates
- Removed sections: none
- Follow-up TODOs: Confirm the original ratification date.
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Design
All application behavior MUST treat user-supplied feed URLs and remote feed content as
untrusted input. Network operations MUST use bounded timeouts and explicit error handling.
Any future rich feed content MUST be sanitized before rendering. Secrets MUST NOT be stored
in source control, client-side configuration, or logs. These rules protect users as the
proof of concept grows into a networked application.

### II. Maintainable Separation of Concerns
Backend code MUST own subscription and feed operations, while the Blazor frontend MUST own
user interaction and presentation. New behavior MUST be placed in the smallest component
with clear responsibility, and public contracts MUST remain explicit. This preserves the
planned ASP.NET Core API and Blazor WebAssembly boundary and enables incremental growth.

### III. Verifiable Quality
Every feature MUST have acceptance checks derived from its requirements. Changes to
subscription behavior MUST cover adding a URL and displaying the updated list; changes to
feed operations MUST cover success and failure paths. A change MUST pass the applicable
build, test, and local integration checks before it is considered complete. This keeps the
rapid MVP approach observable rather than dependent on manual optimism.

### IV. Incremental Scope
The MVP MUST remain limited to adding feed subscriptions and displaying the subscription
list. Feed fetching, persistence, removal, polling, and advanced presentation MUST be
introduced only as explicitly approved follow-on scope. Each increment MUST preserve
working existing behavior and document any contract or configuration change. This keeps
delivery fast without allowing accidental complexity to define the product.

### V. Clear, Sustainable Code
Code MUST favor straightforward implementations, meaningful names, and focused changes
over speculative abstractions. Diagnostics MUST make failed API communication and startup
configuration identifiable without exposing sensitive data. Dependencies MUST have a
documented purpose and remain compatible with the ASP.NET Core and Blazor technology
choices. These constraints keep the local proof of concept understandable and ready for
future production-oriented work.

## Security and Technology Constraints

The project MUST use the documented ASP.NET Core Web API and Blazor WebAssembly split unless
an amendment records the reason for changing it. Local development MUST keep backend and
frontend ports, API base URL, and CORS configuration consistent. The frontend MUST NOT
embed credentials or server-only secrets. Remote feed access MUST be treated as an
external dependency and MUST fail in a user-visible, non-sensitive way.

## Development Workflow and Quality Gates

Work MUST proceed from a written requirement to an implementation and a focused validation
check. Before local acceptance, developers MUST verify that the backend starts, the
frontend starts, configuration points to the correct API, CORS permits the frontend origin,
and the browser reports no connection errors. Reviews MUST check scope, security handling,
maintainability, and test evidence. Documentation MUST be updated when behavior,
configuration, or supported scope changes.

## Governance
<!-- Example: Constitution supersedes all other practices; Amendments require documentation, approval, migration plan -->

This constitution is the governing standard for project decisions. Amendments MUST be
proposed with the changed principles or rules, rationale, affected artifacts, and any
migration or follow-up work. The amendment MUST be reviewed before implementation and
committed with the constitution change. Every feature review MUST verify compliance with
the principles and quality gates; any exception MUST be documented with an owner and an
expiry or replacement plan.

Constitution versions use semantic versioning: MAJOR for incompatible governance changes
or removed obligations, MINOR for new principles or materially expanded obligations, and
PATCH for clarifications and non-semantic wording changes. Compliance MUST be reviewed at
each feature review and whenever the technology stack or delivery scope changes.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): confirm original adoption date | **Last Amended**: 2026-08-24
