# Eye Camp - Infrastructure & Deployment Design Document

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
- Logging.
- Backup and recovery.
- Deployment and rollback.

The hosting provider has not yet been selected. Provider-specific configurations will be documented after that decision.

## 2. Scope

- Backend application hosting.
- SQL Server hosting.
- Environment configuration.
- Secret management.
- Database deployment.
- CI/CD pipeline.
- Logging.
- Backup and recovery.
- Operational procedures.

## 3. Technology and Architecture References

The confirmed application technology stack and architectural decisions are maintained in the Technical Architecture & Design Document. This document describes how that application is hosted, configured and operated.

## 4. Deployment Architecture

The initial deployment will use a single backend deployment unit. The application architecture and module communication model are defined in the Technical Architecture & Design Document.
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
- Authentication-related configuration references, as defined in the Security Design Document.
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

Infrastructure owns the concrete `EyeCampDbContext`, EF Core provider configuration, entity configurations and migrations. Application owns `IEyeCampDbContext`, which Infrastructure implements and registers in dependency injection. These boundaries are defined in the Technical Architecture & Design Document. This document governs how migrations are applied as part of deployment.

## 7. Logging

The application should implement structured logging.

Logs should contain relevant information such as:

- Timestamp.
- Log severity.
- Environment.
- Application version.
- Module or operation context.
- Correlation/trace identifier.

Security-specific logging exclusions and patient-data redaction requirements are defined in the Security Design Document. Infrastructure logging must follow those requirements.

## 8. Network and Runtime Security

Deployment infrastructure must provide:

- HTTPS for API communication.
- Restricted inbound access.
- Restricted database connectivity.
- Encrypted database connections.
- Secure access to deployment configuration and secrets.
- Approved frontend origins.
- Restricted administrative access.
- Regular security updates.
- The database should not be publicly accessible unless a specific protected access design requires it.

The security objectives and application-level controls associated with these measures are defined in the Security Design Document.

End of Document
