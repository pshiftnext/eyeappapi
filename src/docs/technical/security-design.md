# Eye Camp – Security Design Document

| Property    | Value      |
| ----------- | ---------- |
| Document ID | EC-SEC-001 |
| Version     | 1.1        |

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

The detailed permission model is defined in the User Management & Roles Requirements and the approved Phase 1 Requirements Specification.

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
9. Mobile and Central application access is strictly separated.
10. Deactivated users lose access immediately.

## 3. Confirmed Security Decisions

| Area                       | Decision                                                                                             |
| -------------------------- | ---------------------------------------------------------------------------------------------------- |
| Authentication             | JWT with username/password login                                                                     |
| JWT signing algorithm      | HS256                                                                                                |
| Access-token lifetime      | 1440 minutes (24 hours)                                                                              |
| Refresh tokens             | Not used                                                                                             |
| User registration          | No public registration; Organization Administrator-managed                                           |
| Roles                      | 12 predefined roles (5 mobile, 7 central); one role per user                                         |
| Application separation     | Mobile roles access the Mobile App only; central roles access the Central Administration portal only |
| Authorization model        | Predefined roles; backend policy-based authorization; least privilege                                |
| Team membership            | One team per user; camp derived via User → Team → Camp                                               |
| Account deactivation       | Permanent; no reactivation                                                                           |
| Team data filtering        | EF Core Global Query Filters                                                                         |
| Application authorization  | Required in addition to query filters                                                                |
| Patient record isolation   | Team-level isolation                                                                                 |
| Cross-team patient sharing | Not permitted                                                                                        |
| Field-level encryption     | Not required initially                                                                               |
| Rate limiting              | Enabled, with configurable limits                                                                    |

## 4. Authentication Architecture

### 4.1 JWT Authentication

The backend will use JWT bearer authentication.

Protected endpoints must validate incoming tokens.

Token validation must include:

- Signature validation.
- Issuer validation (configured Eye Camp issuer).
- Audience validation (Eye Camp API audience).
- Expiration validation.
- Not-before validation.
- Allowed signing algorithm validation (HS256).
- Required claim validation.

Issuer and audience must be validated on every authenticated request.

The backend must never accept unsigned tokens or trust arbitrary token issuers.

### 4.2 Token Claims

The token contains only the information necessary for authentication and authorization.

Claims:

- User ID.
- Role.
- Token ID.
- Token issuer.
- Token audience.
- Issued-at timestamp.
- Expiration timestamp.
- Team ID / Camp ID, added only when the user belongs to a team or camp.

Central users have no team membership, so their tokens do not contain Team ID or Camp ID.

Sensitive patient or clinical information must not be stored in JWT claims.

### 4.3 Token Lifetime and Signing

- Access tokens are valid for 1440 minutes (24 hours).
- Refresh tokens are not used. Users must authenticate again after the access token expires.
- Tokens are signed using HS256 with a strong, randomly generated secret stored in `appsettings.json`.
- The production signing secret must not be committed to source control. Provide it through environment-specific configuration or an environment variable that overrides the value in `appsettings.json`.

### 4.4 Account Status Enforcement

Deactivation must disable access immediately, but access tokens remain valid for up to 24 hours and are not revoked.

Therefore, the backend must verify on every authenticated request that:

- The user account exists and is active.
- The user's current role matches the authorized operation.

A valid token for a deactivated user must be rejected. Role changes take effect on the next request, not when the token expires.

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
- Deny any permission that is not explicitly granted.

### 5.1 Roles

The application supports twelve predefined roles. Every user has exactly one role.

Mobile team roles:

- Registration Operator
- Vision Technician / Optometrist
- Doctor / Senior Eye Specialist
- Prescription & Referral Specialist
- Team Administrator

Central roles:

- Organization Administrator
- Camp Coordinator
- Clinical Supervisor
- Reporting User
- Auditor
- Referral Coordinator
- Spectacle Distribution Coordinator

Rules:

- Roles are predefined and cannot be dynamically created or deleted.
- Only Organization Administrators can change a user's assigned role.
- Permissions are predefined and enforced through backend policy-based authorization.
- Mobile roles are team-scoped.
- Central roles have explicitly defined organization-level permissions.
- Central roles do not automatically grant unrestricted patient-record access.

The detailed permission-to-role mapping is defined in the User Management & Roles Requirements.

### 5.2 Application Access Separation

- Mobile roles can access only the Mobile App.
- Central roles can access only the Central Administration portal.
- Mobile users cannot access Central Administration endpoints.
- Central users cannot access Mobile App endpoints.
- Separation is enforced through backend authorization policies based on the role claim, not by the frontend.

### 5.3 Administrative Access

- Team Administrators can manage their assigned team's permitted operations and team membership.
- Team Administrators cannot create, edit, deactivate or change the role of user accounts.
- Organization Administrators can manage organization-level configuration and user accounts.
- Neither role automatically grants unrestricted patient-record access.
- Cross-team patient access is denied by default.

### 5.4 User Provisioning and Account Lifecycle

- There is no public registration.
- Only Organization Administrators can create, edit and deactivate users.
- Deactivated users cannot access the application.
- Deactivated accounts cannot be reactivated. A returning staff member requires a new account.
- User accounts are deactivated rather than permanently deleted.
- Team assignment records and previous operational records are retained when a user is deactivated.
- Account status and team membership are managed independently.

## 6. Team-Level Patient Data Isolation

Team-level isolation is a critical security requirement. Infrastructure's concrete `EyeCampDbContext` configures EF Core Global Query Filters; Application accesses persistence through `IEyeCampDbContext` and must still authorize each requested operation and validate resource ownership. The filters provide default query scoping, not authorization.

### 6.1 Trusted Scope Resolution

The current user's camp/team scope must be established using trusted server-side context.

A user belongs to one team at a time, and the camp is derived from the team (User → Team → Camp). Direct user-to-camp assignment is not supported.

Resolution:

- If Team ID / Camp ID is present in the token, it is used.
- Otherwise, the team/camp information is queried from the database.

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
- Whether the user has been explicitly granted access to the patient record (for example, patients assigned to the user).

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

Baseline security requirements:

- Collect only required information.
- Expose only necessary information through APIs.
- Avoid patient information in URLs.
- Do not log unnecessary patient or clinical information.
- Restrict access to production patient data.

Data retention:

- Patient records are retained according to applicable legal and operational requirements.
- User accounts are deactivated instead of permanently deleted.

Encryption:

- Field-level encryption is not required initially.
- This decision must be reconsidered if required by regulatory obligations or a security assessment.

## 8. Credential Security

- Users authenticate with a username and password.
- Passwords must never be stored in plaintext.
- Use a secure, salted password-hashing implementation.
- Passwords must be at least 12 characters long.
- Rate-limit authentication attempts.
- Avoid revealing whether an account exists through authentication error messages.
- Deactivated accounts must not be able to authenticate.

## 9. API Security

The backend must enforce authentication and authorization independently of frontend behavior.

Security controls include:

- JWT validation.
- Endpoint-level and resource-level authorization.
- Configurable rate limiting, including authentication attempts.
- Dependency security updates.
- Appropriate CSRF protection if cookie-based authentication is introduced.

API request validation, error responses, CORS configuration and request-size conventions are defined in the API Design Document. Deployment-level HTTPS and network controls are defined in the Infrastructure & Deployment Design Document.

## 10. Logging and Auditing

Operational logging and security auditing serve different purposes. Operational logging, including log fields and deployment-level handling, is defined in the Infrastructure & Deployment Design Document. Operational logs must not expose sensitive information; the exclusions and redaction expectations in this document apply.

### 10.1 Security Auditing

The following events must be audited:

- Patient record operations.
- User management (creation, editing and deactivation).
- Role changes.
- Team membership changes.
- Administrative actions.

The User Management requirements do not require a dedicated user profile or role change history. Audit logs are a separate security concern and are still required for the events listed above.

## 11. Database Security

SQL Server security requirements:

- Use least-privilege database credentials.
- Avoid using database administrator credentials for normal application operations.
- Use parameterized queries.
- Restrict production database access to authorized operators and application identities.

Database network exposure, connection encryption, connection-string handling, migration deployment and backup protection are covered by the Infrastructure & Deployment Design Document.

## 12. Security Threats and Mitigations

| Threat                                    | Mitigation                             |
| ----------------------------------------- | -------------------------------------- |
| Forged JWT                                | Signature validation                   |
| Expired JWT                               | Token expiration validation            |
| Unauthorized operation                    | Backend authorization                  |
| Cross-team patient access                 | Global Query Filters + authorization   |
| IDOR / guessed record ID                  | Resource-level access checks           |
| Client-supplied TeamId manipulation       | Trusted server-side scope              |
| Query filter bypass                       | Restricted IgnoreQueryFilters()        |
| SQL injection                             | Parameterized EF Core queries          |
| Sensitive data leakage                    | Logging and response controls          |
| Excessive CORS permissions                | Explicit origin allowlist              |
| Signing-key compromise                    | Secure secret storage                  |
| Brute-force authentication attempts       | Configurable rate limiting             |
| Use of token after user deactivation      | Per-request account status check       |
| Use of stale role after role change       | Per-request role verification          |
| Cross-application access (Mobile/Central) | Role-based application access policies |

---

End of Document
