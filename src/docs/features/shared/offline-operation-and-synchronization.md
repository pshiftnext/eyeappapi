# Offline Operation and Synchronization

## 1. Purpose

Offline operation is a core product requirement, not an optional convenience. A team must be able to continue screening work when internet access is unavailable.

## 2. Connectivity and Synchronization States

The product must distinguish between:

- Connectivity within the local camp environment.
- Internet connectivity.
- The synchronization state of camp records with the central system.

Loss of internet access alone must not stop local screening.

Staff should be able to understand whether their local work is available and whether it has synchronized centrally.

## 3. Synchronization Management

Synchronization management should make the following understandable:

- Pending items.
- Successful items.
- Failed items.
- Conflicting items.

Users with the appropriate responsibility should be able to review issues and retry synchronization.

Conflicting or finalized clinical information must not be silently overwritten.

## 4. Camp Review

Before a camp is considered finalized, its records and outstanding exceptions should be reviewed.

The camp overview should make the following visible:

- Incomplete work.
- Referrals.
- Duplicate warnings.
- Synchronization issues.
- Backup status.

## 5. Central Oversight

Central administration supports monitoring synchronization and camp completion.

The central workspace should make camp and team status understandable, including preparation, active camp work, offline operation, synchronization, attention required and inactivity.

## 6. Related Requirements

- Mobile screening journey: [Screening Workflow](../mobile/screening-workflow.md).
- Visit work and completion: [Visit Lifecycle and Work Management](visit-lifecycle-and-work-management.md).
- Camp readiness and finalization context: [Camp Management](../central/camp-management.md).
- Accountability: [Privacy and Accountability](privacy-and-accountability.md).
