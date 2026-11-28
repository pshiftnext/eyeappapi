# Mobile Screening Workflow

## 1. Purpose

The mobile screening workflow guides the screening team through one continuous student screening visit, with sequential handoffs between the responsible roles.

## 2. Four-Stage Workflow

A screening visit follows exactly four sequential stages:

1. Registration and History.
2. Vision and Optometry.
3. Doctor Examination.
4. Prescription, Referral and Completion.

The stages are not four independent records. They form one continuous visit, and information captured earlier must be available to the people working later in the process.

## 3. Stage Responsibilities

- **Registration operator:** identifies the student, registers the visit and records the initial history.
- **Vision technician / optometrist:** performs and records vision and optometry assessments.
- **Doctor / senior eye specialist:** reviews screening information, performs the clinical examination and records the clinical impression.
- **Prescription specialist:** records the final spectacle prescription and relevant advice or referral information, then completes the visit.

One person may hold more than one responsibility, depending on team staffing.

## 4. Handoffs and Work Queues

Each stage has a work queue.

- Work may be saved before submission.
- Submitting a stage makes the visit available to the next responsible role.
- If information needs correction, the visit can be returned to an earlier stage with a reason.
- The previous information and activity history remain traceable.

The fourth stage completes the visit. There is no additional closure stage or separate sign-off stage.

## 5. Completion

Completing the visit is performed within the fourth stage.

Once completed, the clinical record is not silently editable. Later changes follow a controlled amendment process that preserves the original values and amendment history.

## 6. Workflow Configuration

The initial release uses a fixed medical workflow. Configurable workflow steps are outside the scope of the initial release. Future releases may consider configurable workflows.

## 7. Current Product Decisions

- The clinical workflow remains four stages.
- Lens recommendations, management-plan fields, follow-up date/interval fields, a separate closure checklist and a separate final sign-off stage are out of scope.
- A separate closure stage must not be introduced after the fourth stage.

## 8. Related Requirements

- Clinical field interpretation and assessment rules: [Clinical Information Rules](../shared/clinical-information-rules.md).
- Queue status, returns, amendments and history: [Visit Lifecycle and Work Management](../shared/visit-lifecycle-and-work-management.md).
- Offline use during camp operations: [Offline Operation and Synchronization](../shared/offline-operation-and-synchronization.md).
