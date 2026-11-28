# Eye Camp System

# School Management Requirements

## 1. Objective

School Management defines how schools are represented within the Eye Camp system, how schools are associated with camps, and how school records are created, edited and archived.

## 2. School and Camp Relationship

### SCH-001: One School Per Camp

A single camp can accommodate only one school.

The relationship is:

One Camp = One School

### SCH-002: Multiple Schools Per Camp Not Allowed

A camp cannot be associated with multiple schools.

If multiple schools require eye-screening activities, separate camps must be created.

### SCH-003: Multiple Camps Per School

A school can be associated with multiple camps over time.

Each camp belongs to exactly one school.

## 3. Organizational Relationship

Schools belong to the single organization supported by the system.

Relationship:

Organization → School → Camp

Each camp is associated with exactly one school.

## 4. Student and Team Context

Students and operational teams work within the school context associated with the camp.

The school association is inherited through the camp.

Relationship:

School → Camp → Team → Users

Student records are managed in the context of the relevant school and camp.

Detailed student record behaviour is covered in the Patient Registration requirements, not in this document.

## 5. School Management

### SCH-004: School Creation Permission

Only Organization Administrators can create school records.

### SCH-005: School Editing Permission

Only Organization Administrators can edit school information.

### SCH-006: Editing After Camp Starts

School details can be edited after a camp has started.

Changes must not alter historical camp or student operational records.

## 6. School Profile

### SCH-007: School Profile Fields

The following school profile fields are maintained:

| Field          | Required |
| -------------- | -------- |
| School name    | Yes      |
| School code    | Yes      |
| Address        | Yes      |
| Contact person | Yes      |
| Contact number | Yes      |
| Email          | Optional |

## 7. School Deletion and Archiving

### SCH-008: Deletion Restriction

A school with associated camps cannot be deleted.

### SCH-009: Archiving

A school that is no longer active can be archived.

## 8. Historical Record Preservation

### SCH-010: Preserve Historical Records

Historical camp and student records must be preserved.

School profile updates and archiving must not remove or modify historical operational data.

## 9. Permission Summary

| Operation      | Organization Administrator | Other Central Roles | Mobile Roles |
| -------------- | -------------------------- | ------------------- | ------------ |
| Create school  | Yes                        | No                  | No           |
| Edit school    | Yes                        | No                  | No           |
| Archive school | Yes                        | No                  | No           |
| Delete school  | Only if it has no camps    | No                  | No           |

## 10. Implementation Notes

- A camp must be associated with exactly one school.
- The system must prevent associating multiple schools with the same camp.
- A school can have multiple camps.
- School association should be maintained at the camp level.
- School profile details should be designed independently of camp-specific operational data.
- Prevent deletion of schools that have associated camps.
- Support archiving of schools that are no longer active.
- Ensure school profile edits do not change historical camp or student operational records.

## 11. Status

Core requirements confirmed.
