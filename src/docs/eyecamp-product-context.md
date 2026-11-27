# Eye Camp — Product Context

## 1. Product overview

Eye Camp is a school-based eye-screening and follow-up system. It helps organizations plan screening camps, coordinate mobile teams, record student screening visits, and manage the outcomes that follow a camp.

The product has two connected work areas:

- **Mobile camp workspace:** used by screening teams at schools to manage the camp and complete student screening visits.
- **Central administration workspace:** used by the organization to coordinate teams, schools and camps, monitor activity, review records, and manage referrals and spectacle distribution.

The product is designed for organized school screening programmes with multiple teams and many students. It is not intended to be a general-purpose hospital or eye-clinic management system.

## 2. Product goals

The product should help an organization:

- Prepare and run multiple school screening camps.
- Screen students through a consistent clinical process.
- Coordinate the work of different specialists without losing continuity of a student's visit.
- Continue camp operations when internet access is unavailable.
- Synchronize camp activity with central administration when connectivity is available.
- Identify students who need further care, referral or spectacles.
- Track what happened after screening, rather than treating the screening record as the end of the process.
- Review programme activity through reliable operational and clinical reports.

## 3. Operating model

An organization may operate multiple mobile screening teams. A team is assigned to a school and a camp or camp session. Different teams may work at different schools at the same time.

A camp is prepared before the team begins screening. Preparation may include confirming the school and camp details, assigning team members, making the student roster available, and ensuring that the team has the information and resources needed to work.

Each student screening visit is associated with its organization, team, school and camp/session. A student may have more than one screening visit over time; previous visits must remain distinguishable from the current visit.

The mobile team works locally during the camp. Internet access is not a prerequisite for screening. Camp information is synchronized with the central system when connectivity is available.

## 4. Users and responsibilities

### Mobile screening team

- **Registration operator:** identifies the student, registers the visit and records the initial history.
- **Vision technician / optometrist:** performs and records vision and optometry assessments.
- **Doctor / senior eye specialist:** reviews the screening information, performs the clinical examination and records the clinical impression.
- **Prescription specialist:** records the final spectacle prescription and relevant advice or referral information, then completes the visit.
- **Team administrator:** prepares the camp and oversees the team's operational work.

One person may hold more than one responsibility, depending on the team's staffing.

### Central administration

The central workspace supports responsibilities such as:

- Organization administration
- Camp coordination
- Clinical supervision
- Reporting and programme review
- Audit and compliance review
- Referral coordination
- Spectacle distribution coordination

Users should only access information and actions appropriate to their responsibilities. Important actions must be attributable to the user who performed them.

## 5. Student screening journey

A screening visit follows **exactly four sequential stages**:

1. Registration and History
2. Vision and Optometry
3. Doctor Examination
4. Prescription, Referral and Completion

The stages represent a handoff between the people responsible for different parts of the screening. They are not four independent records. They form one continuous visit, and information captured earlier must be available to the people working later in the process.

Each stage has a work queue. Submitting a stage makes the visit available to the next responsible role. Work may be saved before submission. If information needs correction, the visit can be returned to an earlier stage with a reason. Once completed, the clinical record is not silently editable; later changes follow a controlled amendment process.

The fourth stage completes the visit. There is no additional closure stage or separate sign-off stage.

## 6. Clinical information and product rules

The product records screening observations and clinical decisions made by the responsible staff. It must not independently invent a diagnosis, treatment, advice or referral outcome.

The following principles apply across the clinical journey:

- Student identity and visit information must be clear and consistent throughout the visit.
- Right eye and left eye findings must remain distinguishable.
- Distance and near assessments must remain distinguishable.
- A missing or blank result must not be interpreted as normal, negative or not applicable.
- Normal, no abnormality detected, unable to test and not performed are distinct states where relevant.
- Where a required assessment was not performed, the product should capture a reason when the clinical rules require one.
- Clinical entries from earlier stages must remain available to later specialists.
- A specialist must not silently change information owned by an earlier stage.
- Copying information into a later clinical section requires an explicit user confirmation.
- Corrections, returns and amendments must preserve the history of what changed and why.

### Current product decisions

These decisions supersede older prototype descriptions or earlier requirements:

- Age is entered directly and is required. Date of birth is not collected.
- Guardian details and consent fields or consent workflow are not part of the current product scope.
- The initial history is captured in one optional free-form **History Notes** field rather than separate structured medical, ocular, surgical and family-history sections.
- The chief complaint includes an explicit **NAD — No Abnormality Detected** choice. A blank complaint is not NAD.
- The clinical workflow remains four stages.
- The optometry stage keeps its current agreed assessment order and distinct distance and near cover tests.
- Plano is a supported clinical value and represents numeric zero.
- Fundus examination and fundus annotation remain in scope. Anterior-segment annotation is removed.
- A fourth IOP method/option must be defined by the clinical lead; the product must not invent a clinical label for it.
- A spectacle prescription includes a prescription type when a prescription is issued. PD is expressed in millimetres.
- Lens recommendations, management-plan fields, follow-up date/interval fields, a separate closure checklist and a separate final sign-off stage are out of scope.
- Completing the visit is performed within the fourth stage.

These decisions describe product behaviour and scope. They do not prescribe a particular screen layout or technical implementation.

## 7. Work management and record lifecycle

The product must make it clear which visits are waiting, in progress, returned for correction, urgent or completed.

Queues should help staff identify the student and understand the current work status. They should provide relevant operational context such as the camp, class, assigned specialist, waiting time and return reason where applicable.

A return for correction must identify the stage being returned to, the reason, the requested correction, and the person and time responsible. After correction, the visit is submitted again through the normal workflow. The previous information and activity history remain traceable.

A completed visit is read-only during normal use. An authorized amendment process is used for later corrections, preserving the original values and amendment history.

## 8. Offline operation and synchronization

Offline operation is a core product requirement, not an optional convenience. A team must be able to continue its screening work when internet access is unavailable.

The product must distinguish between:

- Connectivity within the local camp environment.
- Internet connectivity.
- The synchronization state of camp records with the central system.

Loss of internet access alone must not stop local screening. Staff should be able to understand whether their local work is available and whether it has synchronized centrally.

Synchronization management should make pending, successful, failed and conflicting items understandable. Users with the appropriate responsibility should be able to review issues and retry synchronization. Conflicting or finalized clinical information must not be silently overwritten.

Before a camp is considered finalized, its records and outstanding exceptions should be reviewed. The camp overview should make incomplete work, referrals, duplicate warnings, synchronization issues and backup status visible.

## 9. Central administration capabilities

The central administration workspace provides programme-wide oversight. Its product capabilities include:

- Managing organizations and their teams.
- Managing team members and their responsibilities.
- Managing schools and school information.
- Creating camps, scheduling them and assigning teams.
- Preparing student rosters for camps and reviewing imported roster information.
- Reviewing camp readiness and operational progress.
- Finding students and their screening visits.
- Reviewing clinical records according to user permissions.
- Monitoring synchronization and camp completion.
- Coordinating referrals and spectacle distribution.
- Managing users, roles and permissions.
- Reviewing important activity and audit history.
- Producing operational, clinical and programme reports.

The central workspace should make team and camp status understandable, including preparation, active camp work, offline operation, synchronization, attention required and inactivity.

## 10. Referral and spectacle follow-up

Screening may identify students who need further assessment or care. Referral information should remain connected to the student's screening visit and include the clinical reason, urgency and intended destination.

The product should support follow-up of the referral journey, such as guardian notification where applicable, appointment arrangements, attendance, ongoing treatment and closure. A referral outcome must be recorded from an actual update; it must not be assumed.

When spectacles are prescribed, the product should support follow-up from prescription through approval, ordering, production, receipt and distribution. It should be possible to identify students still awaiting spectacles and record whether distribution was successful or could not be completed.

Referral and spectacle follow-up should be usable at both individual-student and school/camp level.

## 11. Reports and programme oversight

The product should support reporting at student, camp, school, team and organization levels.

Reports should help users understand:

- Screening volume and school coverage.
- Visit progress and incomplete work.
- Clinical screening and prescription outcomes.
- Referrals, including urgent referrals and follow-up status.
- Spectacle requirements and distribution progress.
- Team activity and specialist workload.
- Camp completion and synchronization status.
- Duplicate warnings and important audit activity.

Reports and exports must respect user permissions and avoid exposing personal or clinical information unnecessarily. Clinical reports must preserve the distinction between right and left eye and include enough school and camp context to identify the screening activity.

The product also supports clear printable documents for relevant screening summaries, prescriptions, referrals, camp and school summaries, spectacle distribution and advice to families.

## 12. Privacy, safety and accountability

The product handles identifiable student information and sensitive clinical information. Access should be limited according to a user's responsibilities.

Important actions—including stage submission, return for correction, visit completion, amendment, camp finalization and data export—must be attributable and traceable.

The product should avoid exposing clinical details in general operational or synchronization messages. Demonstrations and sample records should use fictional student information.

## 13. Product boundaries

This document describes the product and its expected behaviour. It intentionally does not define:

- Programming languages, frameworks or infrastructure.
- Application architecture or deployment topology.
- Database design or storage technology.
- API endpoints, request/response contracts or API models.
- Detailed screen-by-screen layouts or visual styling.
- Individual field specifications, validation schemas or implementation tasks.

Those decisions belong in the relevant technical design, feature specifications and implementation plans. Product behaviour should be agreed from this document before those lower-level specifications are written.

## 14. Guidance for feature specifications

When creating a feature specification from this product context:

- Explain the user problem and intended outcome.
- Identify the users and their responsibilities.
- Describe the relevant business workflow and record lifecycle.
- State the business rules, permissions and important exceptions.
- Describe the expected behaviour when offline or when synchronization fails, if relevant.
- Define what the user should be able to observe or accomplish.
- Include acceptance criteria that can be verified.
- Keep technical design and implementation choices separate unless a technical decision has been explicitly approved.

If a new feature conflicts with a current product decision in this document, resolve the product decision before implementation. Do not reintroduce removed scope based on an older prototype description.
