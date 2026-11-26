# AI Documentation Journal

## Session 1: Environment & Infrastructure Setup
- **What I asked:** Set up the project workspace, local Docker Compose infrastructure (PostgreSQL and single-broker Kafka in KRaft mode).
- **Challenges & fixes:** Resolved `.NET` SDK path/version ordering and Docker/WSL/Virtual Machine Platform issues so local containers and `.NET 11` built reliably.
- **Verification:** Confirmed PostgreSQL and Kafka containers ran via Docker and initial solution/project files built cleanly.

## Session 2: Plan Review & Backend Implementation
- **What I asked:** Proposed a modular monolith plan using .NET 11, EF Core with PostgreSQL, and Apache Kafka (`claims.events`), then had the AI implement domain entities, state transitions, controllers/services, exposure summary, and Kafka producer/consumer.
- **What I accepted:**
  - Modular monolith inside `ClaimsPlatform.Api` instead of microservices or separate projects.
  - String-persisted enums (`LineOfBusiness`, `ClaimStatus`) and explicit status transition rules to block invalid jumps (e.g., `Submitted` straight to `Settled` or re-opening terminal states).
  - Publishing Kafka events only after `SaveChangesAsync()` succeeds, with a background consumer writing audit entries to `ClaimEventLogs`.
- **What I challenged:** Requested explicit EF Core foreign key configuration (`Claim.PolicyNumber` -> `Policy.PolicyNumber`), idempotent seeding, and scoped `ClaimsDbContext` resolution (`IServiceScopeFactory`) inside `KafkaConsumerHostedService`.

## Session 3: End-to-End Verification & Testing Process
- **What I tested:** Ran PowerShell `Invoke-RestMethod` checks against `http://localhost:5178` across the claim lifecycle:
  1. Listed seeded policies (`GET /api/policies`).
  2. Created a claim (`POST /api/claims`) and verified `Submitted` status.
  3. Checked claim details (`GET /api/claims/{id}`) and open liability exposure (`GET /api/exposure/summary`).
  4. Moved through `request-info` (`InfoRequested`), `provide-info` (`UnderReview`), and `decision` (`Settled` / `Rejected`), confirming open exposure excluded closed/settled/rejected claims.
  5. Inspected database tables/event logs via `docker exec` and ran `dotnet test ClaimsPlatform.slnx`.
- **Adjustments during testing:** Hit a file-lock (`MSB3026`) when starting a second `dotnet run` while an existing `ClaimsPlatform.Api` process was already running.
- **Verification:** Re-ran the requests with the matching payload field, confirmed status transitions and exposure updates, and verified `dotnet test` passed.