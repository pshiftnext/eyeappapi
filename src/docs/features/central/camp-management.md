# Camp Management

## 1. Purpose

Camp Management covers the central-administration capabilities for creating and scheduling school screening camps, assigning teams, preparing camps, and monitoring camp readiness and operational progress.

This document captures the camp-related requirements stated in the EyeCamp product context. Detailed camp fields, state transitions, scheduling rules and permissions require their own confirmed specification where not stated here.

## 2. Business Relationships

The product follows this hierarchy:

**Organization → School → Camp → Team → Users**

- A camp is associated with exactly one school.
- A school can have multiple camps over time.
- A camp can have multiple teams.
- Each team is created for a specific camp.
- Teams cannot be transferred between camps.

See [School Management](school-management.md) and [Team Management](team-management.md) for the confirmed school/camp and team/camp rules.

## 3. Camp Preparation

A camp is prepared before the team begins screening. Preparation may include:

- Confirming the school and camp details.
- Assigning team members.
- Making the student roster available.
- Ensuring the team has the information and resources needed to work.

The central administration workspace supports creating camps, scheduling them and assigning teams.

## 4. Readiness and Operational Progress

Central administration should support reviewing camp readiness and operational progress.

The central workspace should make team and camp status understandable, including:

- Preparation.
- Active camp work.
- Offline operation.
- Synchronization.
- Attention required.
- Inactivity.

The camp overview should make incomplete work, referrals, duplicate warnings, synchronization issues and backup status visible.

## 5. Camp Completion and Finalization

Before a camp is considered finalized, its records and outstanding exceptions should be reviewed.

The product context identifies incomplete work, referrals, duplicate warnings, synchronization issues and backup status as information that should be visible during this review.

Detailed finalization permissions, validation rules and state transitions are not defined in the source product-context document and should be specified separately.

## 6. Related Requirements

- School association and school lifecycle: [School Management](school-management.md).
- Camp-specific teams and assignment restrictions: [Team Management](team-management.md).
- Student roster preparation: [Student Roster Management](student-roster-management.md).
- Offline operation and synchronization: [Offline Operation and Synchronization](../shared/offline-operation-and-synchronization.md).
- Visit completion and work lifecycle: [Visit Lifecycle and Work Management](../shared/visit-lifecycle-and-work-management.md).
