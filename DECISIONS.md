# Vibe Coding Decisions

This file documents the AI-assisted work in this repository. Update it before submission if you make additional changes or have contributions from outside this session.

## 1. What AI generated, and what did I write or modify?

AI generated most of the implementation in this working session: the Domain, Application, Infrastructure, and API code; EF Core mappings and seed data; the initial migration; the Angular list/detail UI; and the starter tests and documentation.

My input in this session was the task scope, the request to review the execution plan, and the choice to use SQL Server LocalDB. The implementation was then produced and adjusted by AI. I should review the code and add any personal changes before submitting; I should not claim to have manually authored code that I did not write.

## 2. What security issues did I find or introduce, and how were they handled?

- The initial template had no authentication, validation, or application data boundary. Write endpoints now require a JWT, while read-only list/detail routes remain public.
- The JWT signing key is loaded from user-secrets or environment configuration, not committed. Startup rejects missing or short keys; validation checks the signature, issuer, audience, and lifetime.
- The development login uses a PBKDF2-SHA256 password hash and constant-time comparisons. The demo password is deliberately public and is for local evaluation only; it must not be reused for a real account.
- EF Core uses parameterized queries, foreign keys, and unique database indexes for ISRC, artist email, and `(TrackId, DspId)`. Request DTOs prevent direct entity binding, and validation rules reject malformed ISRCs and invalid input.
- Unexpected server errors return generic ProblemDetails and are logged without returning exception details. Development CORS is limited to the configured Angular origins.
- Remaining coursework limitations: the shared demo identity is not suitable for production, there is no login rate limiting or role system, and deployment hosts should configure `AllowedHosts`, HTTPS, secrets, and CORS for their own environment.

## 3. AI-generated issues found and fixed

The initial dependency choice added Swashbuckle 11 while retaining the template's `Microsoft.AspNetCore.OpenApi` 10 package. Their `Microsoft.OpenApi` dependency ranges conflicted (`NU1107`), so the generated dependency set could not restore. I removed the unused template OpenAPI package and kept Swashbuckle for Swagger UI and the Bearer authorization button.

During setup I also found that the template included an unused `jest-editor-support` dependency declared as `"*"`. It pulled a prerelease Jest dependency tree that caused npm to fail with `Invalid Version`; the unused package was removed so the Angular install and build could complete.

During browser testing, the API returned all eight tracks, but the Angular list remained on its loading state. The components updated ordinary fields inside RxJS subscriptions without scheduling change detection in this zoneless Angular setup. I added `ChangeDetectorRef.markForCheck()` to the list and detail response handlers and a regression test for asynchronously rendering the track list.

The API now calls EF Core `Database.MigrateAsync()` at startup. The existing `InitialCreate` migration is reused; `EnsureCreated()` was avoided because it bypasses migration history and can conflict with later migrations.
