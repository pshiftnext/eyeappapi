# Eye Camp â€“ Security Design Document

| Property    | Value      |
| ----------- | ---------- |
| Document ID | EC-SEC-001 |
| Version     | 1.0        |

## 1. Purpose

This document defines the security architecture and security controls for the Eye Camp backend.

The primary objective is to protect application access and sensitive patient data.

Particular attention is given to:

- Authentication.
- Authorization.
- Role and permission management.
- Camp-level and team-level access.
- Patient record isolation.
- Sensitive data protection.
- Security auditing.

The detailed permission model must be derived from the approved Phase 1 Requirements Specification.

## 2. Security Objectives

The application must ensure:

1. Only authenticated users can access protected resources.
2. Users can perform only authorized operations.
3. Patient records remain isolated at the team level.
4. Camp and team access is determined using trusted server-side context.
5. Sensitive information is not exposed through API responses or logs.
6. Administrative access is controlled.
7. Security-sensitive operations can be audited where required.
8. Security controls are enforced by the backend independently of frontend behavior.

## 3. Confirmed Security Decisions

| Area                       | Decision                              |
| -------------------------- | ------------------------------------- |
| Authentication             | JWT                                   |
| Backend                    | ASP.NET Core 10 Web API               |
| Database                   | SQL Server                            |
| ORM                        | Entity Framework Core                 |
| Team data filtering        | EF Core Global Query Filters          |
| Application authorization  | Required in addition to query filters |
| Patient record isolation   | Team-level isolation                  |
| Cross-team patient sharing | Not permitted                         |

JWT is confirmed, but its detailed configuration remains pending.

## 4. Authentication Architecture

### 4.1 JWT Authentication

The backend will use JWT bearer authentication.

Protected endpoints must validate incoming tokens.

Token validation must include:

- Signature validation.
- Issuer validation, when configured.
- Audience validation, when configured.
- Expiration validation.
- Not-before validation.
- Allowed signing algorithm validation.
- Required claim validation.

The backend must never accept unsigned tokens or trust arbitrary token issuers.

### 4.2 Token Claims

The token should contain only the information necessary for authentication and authorization.

Potential claims:

- User identifier.
- Role or permission identifiers, if required.
- Active camp/team context, if adopted.
- Token issuer.
- Token audience.
- Issued-at timestamp.
- Expiration timestamp.

The final claims structure must be decided after the user, role and team requirements are mapped.

Sensitive patient or clinical information must not be stored in JWT claims.

### 4.3 Token Expiration and Renewal

The following decisions remain pending:

- Access-token lifetime.
- Refresh-token requirement.
- Refresh-token rotation.
- Refresh-token revocation.
- Logout behavior.
- Signing-key rotation.
- Behavior when user permissions or team membership change.

These must be finalized before production deployment.

## 5. Authorization Architecture

Authentication identifies the user.

Authorization determines what the user is permitted to do.

Authorization must be enforced on the backend.

Principles:

- Do not rely on frontend route guards.
- Do not rely on hidden or disabled UI controls.
- Do not trust client-supplied role or permission values.
- Check permissions at the application use-case boundary.
- Validate access to individual resources.
- Protect administrative operations separately.
- Avoid exposing records the user is not permitted to access.

The final role and permission matrix must come from the approved requirements specification.

## 6. Team-Level Patient Data Isolation

Team-level isolation is a critical security requirement.

EF Core Global Query Filters will be used as the default filtering mechanism for applicable team-scoped entities.

Application use cases query and persist through `EyeCampDbContext` directly, as defined in the Technical Architecture & Design Document. Infrastructure owns the EF Core provider setup and entity configuration, including the global query filters. A query filter limits the default query scope; application use cases must still authorize each requested operation and validate resource ownership.

### 6.1 Trusted Scope Resolution

The current user's camp/team scope must be established using trusted server-side context.

Requirements:

- TeamId must not be trusted solely because it comes from the frontend.
- CampId must not independently grant access.
- The authenticated user must be authorized for the selected camp/team.
- Scope must be validated before it is used in database queries.
- Missing or invalid scope must fail closed.

### 6.2 Global Query Filters

Global Query Filters must be configured for applicable team-scoped entities.

Requirements:

- Filters must use trusted current-user context.
- Applicable entities and related data must be reviewed.
- Queries must not become unrestricted when scope is unavailable.
- Administrative exceptions must be explicit.
- Background jobs must receive an intentional data scope.

### 6.3 Additional Authorization

Global Query Filters are not a replacement for authorization.

Application services must additionally verify:

- Whether the user can perform the requested operation.
- Whether the target record belongs to the authorized scope.
- Whether the user can update or delete the resource.
- Whether related records belong to the same authorized scope.
- Whether reassignment between teams is permitted.

### 6.4 Bypassing Global Query Filters

IgnoreQueryFilters() must be treated as a privileged operation.

Requirements:

- Avoid unrestricted use.
- Require explicit authorization.
- Restrict use to approved administrative or system workflows.
- Do not allow the frontend to request unrestricted access.
- Audit sensitive cross-team access where required.

## 7. Sensitive Data Protection

Eye Camp may handle sensitive patient and clinical information.

The exact data classification, retention and regulatory requirements must be confirmed.

Baseline security requirements:

- Collect only required information.
- Expose only necessary information through APIs.
- Avoid patient information in URLs.
- Do not log unnecessary patient or clinical information.
- Use HTTPS for network communication.
- Protect database and backup storage.
- Restrict access to production data.
- Store secrets outside source control.
- Define data retention and deletion procedures.

Encryption-at-rest and field-level encryption requirements remain pending.

## 8. Credential Security

If the application stores user passwords:

- Passwords must never be stored in plaintext.
- Use a secure, salted password-hashing implementation.
- Apply appropriate password policies.
- Implement secure password recovery.
- Rate-limit authentication attempts.
- Avoid revealing whether an account exists through authentication error messages.

Whether authentication is locally managed or delegated to an external identity provider remains pending.

## 9. API Security

The backend must implement:

- HTTPS enforcement.
- JWT validation.
- Endpoint-level authorization.
- Input validation.
- Centralized exception handling.
- CORS restrictions.
- Rate limiting where required.
- Request-size limits.
- Secure error responses.
- Dependency security updates.

CORS must not be considered a substitute for authorization.

If cookie-based authentication is introduced, appropriate CSRF protection must also be designed.

## 10. Logging and Auditing

Logging and auditing have different purposes.

### 10.1 Operational Logging

Operational logs should record:

- Application errors.
- Unexpected exceptions.
- Application lifecycle events.
- Relevant operational information.
- Request correlation identifiers.

Sensitive information must be excluded or redacted.

Never log:

- Passwords.
- JWTs.
- Refresh tokens.
- Database credentials.
- Connection strings.
- Unnecessary patient clinical information.

### 10.2 Security Auditing

The following events should be evaluated for audit logging:

- Authentication successes and failures.
- Authorization failures.
- Patient record access or modification, where required.
- User account changes.
- Role and permission changes.
- Team membership changes.
- Camp management changes.
- Administrative cross-team access.
- Security configuration changes.

The final audit event catalogue and retention period remain pending.

## 11. Database Security

SQL Server security requirements:

- Use least-privilege database credentials.
- Avoid using database administrator credentials for normal application operations.
- Restrict database network access.
- Encrypt database connections.
- Protect connection strings.
- Review migration permissions.
- Use parameterized queries.
- Protect database backups.
- Restrict production database access.

## 12. Security Threats and Mitigations

| Threat                              | Mitigation                           |
| ----------------------------------- | ------------------------------------ |
| Forged JWT                          | Signature validation                 |
| Expired JWT                         | Token expiration validation          |
| Unauthorized operation              | Backend authorization                |
| Cross-team patient access           | Global Query Filters + authorization |
| IDOR / guessed record ID            | Resource-level access checks         |
| Client-supplied TeamId manipulation | Trusted server-side scope            |
| Query filter bypass                 | Restricted IgnoreQueryFilters()      |
| SQL injection                       | Parameterized EF Core queries        |
| Brute-force login                   | Rate limiting and monitoring         |
| Sensitive data leakage              | Logging and response controls        |
| Excessive CORS permissions          | Explicit origin allowlist            |
| Signing-key compromise              | Secure secret storage and rotation   |

## 14. Pending Security Decisions

- User provisioning and account lifecycle.
- JWT issuer and audience.
- Signing algorithm and key storage.
- Access-token lifetime.
- Refresh-token strategy.
- Token revocation.
- Final claims structure.
- Role and permission matrix.
- Active camp/team context resolution.
- Administrative access rules.
- Password and account recovery policies, if applicable.
- Audit event catalogue.
- Audit retention period.
- Data retention and deletion rules.
- Encryption-at-rest requirements.
- Field-level encryption requirements.
- Rate-limiting thresholds.
- Security monitoring and incident response.

## 15. Related Documents

| Document                        | Responsibility                            |
| ------------------------------- | ----------------------------------------- |
| Requirements Specification      | Business permissions and visibility rules |
| Technical Architecture & Design | Application and module architecture       |
| API Design                      | Endpoint security expectations            |
| Security Design                 | Security controls                         |
| Infrastructure & Deployment     | Infrastructure security                   |
| Database Design                 | Database constraints and data protection  |

---

End of Document

