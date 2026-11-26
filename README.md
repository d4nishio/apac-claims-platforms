# APAC Claims Platform (Backend)

Backend API for managing APAC Motor and Property insurance claims, enforcing claim status transitions, calculating open liability exposure, and publishing domain events to Apache Kafka for audit logging.

## Architecture & Tech Stack
- **Runtime & Framework:** .NET 11.0 (`ClaimsPlatform.Api`)
- **Database & ORM:** PostgreSQL with Entity Framework Core (enums stored as strings, idempotent seeding)
- **Messaging:** Apache Kafka (KRaft mode, single broker) on topic `claims.events` with post-commit producer and background `IHostedService` consumer writing to `ClaimEventLogs`
- **Style:** Modular monolith (`Policies`, `Claims`, `Exposure`, `Messaging`, `Audit`)

## Running Locally

### 1. Start PostgreSQL and Kafka
    docker compose up -d

### 2. Run the API
    dotnet run --project src/ClaimsPlatform.Api/ClaimsPlatform.Api.csproj --launch-profile http

### 3. Run Tests
    dotnet test ClaimsPlatform.slnx

## Smoke Testing the Lifecycle (PowerShell)
With the API running on `http://localhost:5178`:
1. `GET /api/policies` — inspect seeded policies.
2. `POST /api/claims` — submit a new claim (`Submitted`).
3. `GET /api/claims/{id}` and `GET /api/exposure/summary` — inspect claim state and open liability totals (excludes `Settled` and `Rejected`).
4. `POST /api/claims/{id}/request-info` -> `POST /api/claims/{id}/provide-info` -> `POST /api/claims/{id}/decision` — progress review, claimant response, and final settlement or rejection.

## Dropped Scope (Time-Box Trade-Offs)
- **Frontend UI:** Omitted in favor of a verified backend API, test checks, and clear documentation within the time cap.
- **Authentication:** Skipped to focus on core claims workflow, state rules, and Kafka event flow.
- **File / Document Attachments:** Deferred; ran locally only with dummy test data.
