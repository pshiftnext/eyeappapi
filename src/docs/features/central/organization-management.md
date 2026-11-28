# Eye Camp System

# Organization Management Requirements

## 1. Objective

Organization Management defines the top-level organization that operates the Eye Camp system.

The organization is the root entity to which users, schools, teams, and camps belong.

## 2. Organization Structure

### ORG-001: Single Organization

The system must support only one organization.

- Multiple independent organizations are not supported.
- Multi-tenant organization management is not required.
- Organization switching is not required.

### ORG-002: Organizational Ownership

All users, teams, schools, and camps belong to the single organization.

## 3. Organization Administration

### ORG-003: Administrator Permissions

All users assigned the Administrator role can manage organization details.

Organization management is not restricted to a single administrator.

### ORG-004: Multiple Administrators

- Multiple administrators are allowed.
- All administrators have equal permissions.
- There is no primary or secondary administrator distinction.

## 4. Organization Profile

### ORG-005: Initial Profile

The organization profile will initially support basic information.

Proposed fields:

- Organization Name

The exact mandatory and optional field definitions can be finalized during implementation.

### ORG-006: Extensible Profile

The organization profile should accommodate additional fields in the future.

### ORG-007: Editable Information

Administrators can edit organization details at any time.

This includes:

- Organization Name
- Other supported profile fields

No special authorization is required for changing the organization name.

## 5. Organization Lifecycle

### ORG-008: Organization Deactivation

Organization deactivation is not supported.

The organization must always remain active.

### ORG-009: Organization Deletion

Permanent organization deletion is not allowed.

The organization record must always exist.

## 6. Authorization Summary

| Operation                   | Permission                         |
| --------------------------- | ---------------------------------- |
| View organization details   | As permitted by application access |
| Edit organization details   | All Administrators                 |
| Deactivate organization     | Not allowed                        |
| Delete organization         | Not allowed                        |
| Create another organization | Not allowed                        |

## 7. Implementation Notes

- No organization creation workflow is required.
- No organization switching functionality is required.
- No organization status management is required.
- No organization deletion workflow is required.
- Organization details should be editable.
- The organization profile should be extensible.

## 8. Status

Requirements confirmed for the current Phase 1 scope.
