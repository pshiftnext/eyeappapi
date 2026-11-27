# Eye Camp System

# School Management Requirements

## 1. Objective

School Management defines how schools are represented within the Eye Camp system and how schools are associated with camps.

## 2. School and Camp Relationship

### SCH-001: One School Per Camp

A single camp can accommodate only one school.

The relationship is:

One Camp = One School

### SCH-002: Multiple Schools Per Camp Not Allowed

A camp cannot be associated with multiple schools.

If multiple schools require eye-screening activities, separate camps must be created.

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

## 5. Pending Decisions

The following details have not yet been confirmed:

1. Who can create school records?
2. Who can edit school information?
3. Which school profile fields are required?
4. Can a school have multiple camps over time?
5. Can school details be edited after a camp has started?
6. Can a school record be deleted or archived?
7. What happens to historical camp and student records if school information changes?

## 6. Implementation Notes

- A camp must be associated with exactly one school.
- The system must prevent associating multiple schools with the same camp.
- School association should be maintained at the camp level.
- School profile details should be designed independently of camp-specific operational data.

## 7. Status

The critical School–Camp relationship is confirmed.

Detailed school administration requirements remain pending.
