# Eye Camp System

# User Management & Roles Requirements

## 1. Objective

User Management defines how users are created, assigned roles, granted application access, associated with teams, and deactivated.

## 2. Role Architecture

The system has two separate role categories:

1. Mobile Roles
2. Central Administration Roles

Roles are predefined for the initial release and cannot be dynamically created or deleted.

## 3. Mobile Roles

| Role ID                 | Display Name                       |
| ----------------------- | ---------------------------------- |
| registration-operator   | Registration Operator              |
| vision-technician       | Vision Technician / Optometrist    |
| doctor                  | Doctor / Senior Eye Specialist     |
| prescription-specialist | Prescription & Referral Specialist |
| team-admin              | Team Administrator                 |

These roles are intended for users operating at the eye camp.

## 4. Central Administration Roles

| Role ID                  | Display Name                       |
| ------------------------ | ---------------------------------- |
| org-admin                | Organization Administrator         |
| camp-coordinator         | Camp Coordinator                   |
| clinical-supervisor      | Clinical Supervisor                |
| reporting-user           | Reporting User                     |
| auditor                  | Auditor                            |
| referral-coordinator     | Referral Coordinator               |
| distribution-coordinator | Spectacle Distribution Coordinator |

These roles are intended for central administration and operational management.

## 5. Role Assignment Rules

### USR-001: Single Role Per User

Every user must have exactly one role.

Multiple roles cannot be assigned to the same account.

### USR-002: Strict Application Separation

Mobile and Central roles have separate application access.

- Mobile roles can access only the Mobile App.
- Central roles can access only the Central Administration portal.
- Mobile users cannot access the Central Administration portal.
- Central users cannot access the Mobile App.

Application access must be enforced through authorization controls.

## 6. User Creation

### USR-003: User Creation Permission

Only Organization Administrators can create users.

Organization Administrators can create:

- Mobile users
- Central users

Camp Coordinators and Team Administrators cannot create user accounts.

## 7. Team Association

### USR-004: Team-Based Camp Assignment

Users are associated with camps through their team membership.

Relationship:

User → Team → Camp

Direct user-to-camp assignment is not supported.

### USR-005: Single Team Membership

A user can belong to only one team at a time.

Multiple simultaneous team memberships are not allowed.

## 8. User Deactivation

### USR-006: Deactivation Permission

Only Organization Administrators can deactivate users.

### USR-007: No Reactivation

Deactivated accounts cannot be reactivated.

If a staff member leaves and later rejoins the organization, a new account must be created.

### USR-008: Deactivation Behaviour

When a user is deactivated:

- Access is disabled immediately.
- Existing team assignment records are retained.
- Previous operational records are preserved.
- The user is not automatically reassigned.
- The administrator must manually arrange a replacement if necessary.

Account status and team membership must be managed independently.

## 9. User Editing

### USR-009: Edit User Details

Organization Administrators can edit existing user information.

This includes:

- Personal information
- Contact information
- Assigned role

A user's role can be changed without requiring account deactivation or creation of a new account.

## 10. User Change History

### USR-010: No Dedicated Change History

The system does not need to maintain a history of changes to user profile details or roles.

Only the latest user information needs to be maintained for this requirement.

Other operational or security logs, if required, are separate concerns.

## 11. User Profile

### USR-011: User Profile Fields

The following user profile fields are maintained:

| Field             | Required               |
| ----------------- | ---------------------- |
| First name        | Yes                    |
| Last name         | Yes                    |
| Username          | Yes                    |
| Mobile number     | Yes                    |
| Email             | Optional               |
| Assigned role     | Yes                    |
| Account status    | Yes                    |
| Created timestamp | Yes (system-generated) |
| Updated timestamp | Yes (system-generated) |

Team membership is managed separately from the user profile.

## 12. Authentication and Password Management

### USR-012: Authentication Method

- Users authenticate with a username and password.
- Passwords must be at least 12 characters long.
- Passwords must be stored using secure password hashing.
- Token settings (issuer, audience, signing, lifetime and claims) follow the Security Design Document.

## 13. Role Permissions

### USR-013: Permission Principles

- Permissions are predefined for each role and enforced by backend authorization policies.
- Permissions follow the principle of least privilege.
- Permissions are defined separately for each role.
- Access to patient records must be explicitly granted based on role, team, camp and operational requirements.
- No role automatically grants unrestricted patient-record access.
- Cross-team access is denied by default.
- Any permission not explicitly granted is denied.

### 13.1 Role Permission Summary

| Role                               | Permissions                                                                                       |
| ---------------------------------- | ------------------------------------------------------------------------------------------------- |
| Registration Operator              | Register patients, search permitted patient records, and update registration details.             |
| Vision Technician / Optometrist    | Access assigned patients and record vision screening and examination results.                     |
| Doctor / Senior Eye Specialist     | Access assigned patients, review clinical information, record diagnoses, and recommend treatment. |
| Prescription & Referral Specialist | Access assigned patients, record prescriptions, and manage referrals.                             |
| Team Administrator                 | Manage permitted operations and team membership within the assigned team.                         |
| Organization Administrator         | Manage organization-level configuration and user accounts.                                        |
| Camp Coordinator                   | Manage camp setup, scheduling, operational coordination, and camp-level progress.                 |
| Clinical Supervisor                | Review clinical operations and supervise clinical activities within the authorized scope.         |
| Reporting User                     | Access authorized operational reports and aggregated reporting data.                              |
| Auditor                            | Read-only access to authorized audit records and relevant operational information.                |
| Referral Coordinator               | Manage referral workflows and referral follow-ups within the authorized scope.                    |
| Spectacle Distribution Coordinator | Manage spectacle allocation, distribution, and delivery records.                                  |

### 13.2 Mobile Role Permission Matrix

Legend:

- **Yes**: Permitted within the user's assigned team.
- **Assigned**: Permitted only for patients assigned to the user.
- **Permitted**: Permitted only for patient records the user is authorized to access.
- **No**: Not permitted.

| Permission                               | Registration Operator | Vision Technician | Doctor   | Prescription Specialist | Team Administrator |
| ---------------------------------------- | --------------------- | ----------------- | -------- | ----------------------- | ------------------ |
| Register patients                        | Yes                   | No                | No       | No                      | No                 |
| Search patient records                   | Permitted             | No                | No       | No                      | No                 |
| Update patient registration details      | Yes                   | No                | No       | No                      | No                 |
| Access patient records                   | Permitted             | Assigned          | Assigned | Assigned                | No                 |
| Record vision screening and exam results | No                    | Assigned          | No       | No                      | No                 |
| Review clinical information              | No                    | No                | Assigned | No                      | No                 |
| Record diagnoses                         | No                    | No                | Assigned | No                      | No                 |
| Recommend treatment                      | No                    | No                | Assigned | No                      | No                 |
| Record prescriptions                     | No                    | No                | No       | Assigned                | No                 |
| Manage referrals                         | No                    | No                | No       | Assigned                | No                 |
| Manage team membership                   | No                    | No                | No       | No                      | Yes                |
| Manage permitted team operations         | No                    | No                | No       | No                      | Yes                |
| Unrestricted patient-record access       | No                    | No                | No       | No                      | No                 |
| Cross-team patient access                | No                    | No                | No       | No                      | No                 |

### 13.3 Central Role Permission Matrix

Legend:

- **Yes**: Permitted.
- **Scoped**: Permitted within the user's authorized scope.
- **Read-only**: View access only; no modification.
- **No**: Not permitted.

| Permission                                         | Org Admin           | Camp Coordinator | Clinical Supervisor | Reporting User | Auditor   | Referral Coordinator | Distribution Coordinator |
| -------------------------------------------------- | ------------------- | ---------------- | ------------------- | -------------- | --------- | -------------------- | ------------------------ |
| Manage organization-level configuration            | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Create, edit and deactivate user accounts          | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Change user roles                                  | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Create school records                              | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Edit school information                            | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Archive schools                                    | Yes                 | No               | No                  | No             | No        | No                   | No                       |
| Delete schools                                     | Yes (no camps only) | No               | No                  | No             | No        | No                   | No                       |
| Manage camp setup and scheduling                   | No                  | Yes              | No                  | No             | No        | No                   | No                       |
| Coordinate camp operations and camp-level progress | No                  | Yes              | No                  | No             | No        | No                   | No                       |
| Review clinical operations                         | No                  | No               | Scoped              | No             | No        | No                   | No                       |
| Supervise clinical activities                      | No                  | No               | Scoped              | No             | No        | No                   | No                       |
| Access operational reports                         | No                  | No               | No                  | Scoped         | No        | No                   | No                       |
| Access aggregated reporting data                   | No                  | No               | No                  | Scoped         | No        | No                   | No                       |
| View audit records                                 | No                  | No               | No                  | No             | Read-only | No                   | No                       |
| Manage referral workflows                          | No                  | No               | No                  | No             | No        | Scoped               | No                       |
| Manage referral follow-ups                         | No                  | No               | No                  | No             | No        | Scoped               | No                       |
| Manage spectacle allocation                        | No                  | No               | No                  | No             | No        | No                   | Yes                      |
| Manage spectacle distribution and delivery records | No                  | No               | No                  | No             | No        | No                   | Yes                      |
| Unrestricted patient-record access                 | No                  | No               | No                  | No             | No        | No                   | No                       |
| Cross-team patient access                          | No                  | No               | No                  | No             | No        | No                   | No                       |

Notes:

- Patient-record access for central roles is not automatic. It must be explicitly granted based on role, team, camp and operational requirements.
- The matrices are derived from the role permission summary above. Detailed endpoint-level permissions are defined in the module requirements and API design.

## 14. User Management Permission Summary

| Operation                   | Organization Administrator | Other Central Roles | Mobile Roles |
| --------------------------- | -------------------------- | ------------------- | ------------ |
| Create users                | Yes                        | No                  | No           |
| Deactivate users            | Yes                        | No                  | No           |
| Reactivate users            | No                         | No                  | No           |
| Edit user details           | Yes                        | No                  | No           |
| Change user role            | Yes                        | No                  | No           |
| Create another organization | No                         | No                  | No           |

Team Administrators can manage team membership within their assigned team. They cannot create, edit, deactivate or change the role of user accounts.

## 15. Implementation Notes

- Maintain a predefined role catalog.
- Each user has one role.
- Maintain strict application access separation.
- Keep user account status separate from team membership.
- Preserve existing assignments when a user is deactivated.
- Do not implement account reactivation.
- Do not implement a dedicated user profile/role change history.
- Enforce permissions through backend policy-based authorization.
- Deny any permission that is not explicitly granted.
