# Student Roster Management

## 1. Purpose

Student Roster Management covers preparing student roster information for camps and reviewing imported roster information in central administration.

The source product context identifies roster preparation as part of camp readiness. It does not define a detailed import format, field schema, matching algorithm or roster-editing permission matrix.

## 2. Product Requirements

Central administration supports:

- Preparing student rosters for camps.
- Reviewing imported roster information.
- Making the student roster available as part of camp preparation.

## 3. Relationship to Screening Visits

Each student screening visit is associated with its organization, team, school and camp/session.

A student may have more than one screening visit over time. Previous visits must remain distinguishable from the current visit.

Student records are managed in the context of the relevant school and camp. The school association is inherited through the camp.

## 4. Data and Clinical Context

Student identity and visit information must remain clear and consistent throughout the screening journey.

Clinical and visit-specific rules are documented in:

- [Screening Workflow](../mobile/screening-workflow.md).
- [Clinical Information Rules](../shared/clinical-information-rules.md).
- [Visit Lifecycle and Work Management](../shared/visit-lifecycle-and-work-management.md).

## 5. Scope Not Defined Here

The source product context does not specify:

- Roster file formats or import templates.
- Required roster columns or field-level validation.
- Duplicate detection and student matching rules.
- Import correction and rejection workflows.
- Student profile editing permissions.
- Detailed roster-to-camp assignment behaviour.

These should be confirmed in a dedicated detailed specification before implementation.
