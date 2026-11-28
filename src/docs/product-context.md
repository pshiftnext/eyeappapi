# EyeCamp — Product Context

## 1. Product Overview

EyeCamp is a school-based eye-screening and follow-up system. It helps organizations plan screening camps, coordinate mobile teams, record student screening visits, and manage the outcomes that follow a camp.

The product has two connected work areas:

- **Mobile camp workspace:** used by screening teams at schools to manage the camp and complete student screening visits.
- **Central administration workspace:** used by the organization to coordinate teams, schools and camps, monitor activity, review records, and manage referrals and spectacle distribution.

EyeCamp is designed for organized school screening programmes with multiple teams and many students. It is not intended to be a general-purpose hospital or eye-clinic management system.

## 2. Product Goals

The product should help an organization:

- Prepare and run multiple school screening camps.
- Screen students through a consistent clinical process.
- Coordinate specialists while maintaining continuity of a student's visit.
- Continue camp operations when internet access is unavailable.
- Synchronize camp activity with central administration when connectivity is available.
- Identify students who need further care, referral or spectacles.
- Track outcomes after screening.
- Review programme activity through operational and clinical reports.

## 3. Operating Model

An organization may operate multiple mobile screening teams. A team is assigned to a school and a camp or camp session. Different teams may work at different schools at the same time.

A camp is prepared before screening begins. Preparation may include confirming school and camp details, assigning team members, making the student roster available, and ensuring that the team has the information and resources needed.

Each student screening visit is associated with its organization, team, school and camp/session. A student may have more than one screening visit over time; previous visits must remain distinguishable from the current visit.

The mobile team works locally during the camp. Internet access is not a prerequisite for screening. Camp information is synchronized with the central system when connectivity is available.

## 4. Users and Responsibilities

### Mobile screening team

- **Registration operator:** identifies the student, registers the visit and records the initial history.
- **Vision technician / optometrist:** performs and records vision and optometry assessments.
- **Doctor / senior eye specialist:** reviews screening information, performs the clinical examination and records the clinical impression.
- **Prescription specialist:** records the final spectacle prescription and relevant advice or referral information, then completes the visit.
- **Team administrator:** prepares the camp and oversees the team's operational work.

One person may hold more than one responsibility, depending on team staffing.

### Central administration

The central workspace supports organization administration, camp coordination, clinical supervision, reporting and programme review, audit and compliance review, referral coordination, and spectacle distribution coordination.

Users should only access information and actions appropriate to their responsibilities. Important actions must be attributable to the user who performed them.

Detailed role definitions and permissions are in [User Management](features/central/user-management.md).

## 5. Product Areas

### Central administration

Central administration provides programme-wide oversight. Its feature areas include:

- Organization, school, team and user management.
- Camp creation, scheduling, team assignment and readiness.
- Student roster preparation and import review.
- Camp progress and synchronization monitoring.
- Student and screening-visit lookup.
- Permission-controlled clinical-record review.
- Referral coordination and spectacle distribution.
- Operational, clinical and programme reporting.
- Activity and audit review.

See the individual documents under `features/central/`.

### Mobile camp operations

The mobile workspace supports camp preparation and the four-stage student screening journey. See [Screening Workflow](features/mobile/screening-workflow.md).

### Shared product rules

Some requirements apply across the mobile and central workspaces, including clinical information rules, visit lifecycle, offline operation, synchronization, privacy and accountability. These are documented under `features/shared/`.

## 6. Product Boundaries

This document describes the product and its expected behaviour. It intentionally does not define:

- Programming languages, frameworks or infrastructure.
- Application architecture or deployment topology.
- Database design or storage technology.
- API endpoints, request/response contracts or API models.
- Detailed screen-by-screen layouts or visual styling.
- Individual field specifications, validation schemas or implementation tasks.

Those decisions belong in the relevant technical design, feature specifications and implementation plans. Product behaviour should be agreed before lower-level specifications are written.

## 7. Guidance for Feature Specifications

When creating a feature specification:

- Explain the user problem and intended outcome.
- Identify users and their responsibilities.
- Describe the relevant business workflow and record lifecycle.
- State business rules, permissions and important exceptions.
- Describe expected behaviour offline or when synchronization fails, if relevant.
- Define what the user should be able to observe or accomplish.
- Include verifiable acceptance criteria.
- Keep technical design and implementation choices separate unless a technical decision has been explicitly approved.

If a new feature conflicts with a current product decision, resolve the product decision before implementation. Do not reintroduce removed scope based on an older prototype description.
