# Eye Camp â€“ Infrastructure & Deployment Design Document

| Property    | Value        |
| ----------- | ------------ |
| Document ID | EC-INFRA-001 |
| Version     | 1.0          |

## 1. Purpose

This document defines the infrastructure and deployment architecture for the Eye Camp backend.

It establishes the requirements and guidelines for:

- Application hosting.
- Database hosting.
- Environment management.
- Configuration and secrets.
- Database migrations.
- CI/CD.
- Logging and monitoring.
- Backup and recovery.
- Deployment and rollback.

The hosting provider has not yet been selected. Provider-specific configurations will be documented after that decision.

## 2. Scope

### In Scope

- Backend application hosting.
- SQL Server hosting.
- Environment configuration.
- Secret management.
- Database deployment.
- CI/CD pipeline.
- Logging and monitoring.
- Backup and recovery.
- Operational procedures.

### Out of Scope

- React frontend implementation.
- Detailed database schema.
- API endpoint implementation.
- Vendor-specific infrastructure provisioning.

## 3. Confirmed Technology Stack

| Component            | Technology                            |
| -------------------- | ------------------------------------- |
| Backend runtime      | ASP.NET Core 10                       |
| Backend architecture | Clean Architecture + Modular Monolith |
| Database             | Microsoft SQL Server                  |
| ORM                  | Entity Framework Core                 |
| Authentication       | JWT                                   |
| Frontend             | React.js                              |

The backend will initially be deployed as a single application.

## 4. Deployment Architecture

The initial deployment will follow the Modular Monolith architecture.

Characteristics:

- Single backend deployment unit.
- Single SQL Server database.
- Shared database schema.
- Internal business modules.
- In-process module communication.
- No independently deployed microservices.

Conceptual architecture:

```text
             React Frontend
                   |
                   | HTTPS
                   |
                   v
          ASP.NET Core 10 API
                   |
          ---------------------
          |        |          |
          v        v          v
       Module A Module B   Module C
          |        |          |
          ---------------------
                   |
                   v
             EF Core
                   |
                   v
              SQL Server
```

Module names are illustrative and will be finalized from the requirements.

## 5. Configuration Management

Application configuration must be externalized.

Configuration categories may include:

- Database connection strings.
- JWT issuer and audience.
- JWT signing-key references.
- CORS allowed origins.
- Logging configuration.
- External service endpoints.
- File storage configuration, if applicable.

Requirements:

- Do not hardcode production configuration.
- Do not commit secrets to source control.
- Use environment variables or an approved secret manager.
- Restrict access to secrets.
- Rotate sensitive credentials.
- Never expose secret values through logs.

## 6. Database Migrations

Entity Framework Core migrations will manage database schema changes.

The `EyeCampDbContext` type is defined in Application for direct use by application use cases. Infrastructure configures its SQL Server provider, registers it with dependency injection, supplies EF Core entity configurations, and owns the migrations. Application must not reference Infrastructure; the API composition root wires the Infrastructure registration into the application.

Recommended process:

1. Generate the migration.
2. Review the generated migration.
3. Apply migration to the development database.
4. Verify application functionality.
5. Apply migration to the QA/staging environment.
6. Apply approved migration to production.
7. Deploy the compatible application version.
8. Verify production health.

Production migration requirements:

- Migrations must be reviewed.
- Destructive changes require special attention.
- Migration execution must be controlled.
- Migration permissions should be separated from normal runtime permissions where practical.
- A recovery strategy must be defined.
- Application rollback must not assume database rollback is automatically safe.

Automatically applying migrations at every application startup is not assumed as the production deployment strategy.

The final migration execution mechanism remains pending.

## 7. Logging and Monitoring

The application should implement structured logging.

Logs should contain relevant information such as:

- Timestamp.
- Log severity.
- Environment.
- Application version.
- Module or operation context.
- Correlation/trace identifier.

Logs must not contain:

- Passwords.
- JWTs.
- Refresh tokens.
- Database credentials.
- Connection strings.
- Unnecessary patient or clinical information.

Monitoring should cover:

- API availability.
- Response latency.
- Error rates.
- Application crashes.
- Database connectivity.
- Database performance.
- CPU and memory utilization.
- Storage utilization.
- Authentication and authorization anomalies, where supported.

The monitoring provider remains pending.

## 8. Network Security

Deployment infrastructure must provide:

- HTTPS for API communication.
- Restricted inbound access.
- Restricted database connectivity.
- Encrypted database connections.
- Secure secret access.
- Approved frontend origins.
- Restricted administrative access.
- Regular security updates.

## The database should not be publicly accessible unless a specific protected access design requires it.

End of Document

