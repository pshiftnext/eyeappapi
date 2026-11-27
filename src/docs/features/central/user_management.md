# Eye Camp System

# User Management & Roles Requirements

## 1. Objective

User Management defines how users are created, assigned roles, granted application access, associated with teams, and deactivated.

## 2. Role Architecture

The system has two separate role categories:

1. Mobile Roles
2. Central Administration Roles

Roles are predefined for the initial release.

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

## 11. Permission Summary

| Operation                   | Organization Administrator | Other Central Roles | Mobile Roles |
| --------------------------- | -------------------------- | ------------------- | ------------ |
| Create users                | Yes                        | No                  | No           |
| Deactivate users            | Yes                        | No                  | No           |
| Reactivate users            | No                         | No                  | No           |
| Edit user details           | Yes                        | No                  | No           |
| Change user role            | Yes                        | No                  | No           |
| Create another organization | No                         | No                  | No           |

## 12. Implementation Notes

- Maintain a predefined role catalog.
- Each user has one role.
- Maintain strict application access separation.
- Keep user account status separate from team membership.
- Preserve existing assignments when a user is deactivated.
- Do not implement account reactivation.
- Do not implement a dedicated user profile/role change history.

## 13. Pending Decisions

- Detailed permissions for each role.
- Whether any additional user profile fields are required.
- Authentication and password management rules.

## 14. Status

Core requirements confirmed.
