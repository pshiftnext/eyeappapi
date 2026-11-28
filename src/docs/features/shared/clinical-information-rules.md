# Clinical Information Rules

## 1. Purpose

This document captures clinical information and product rules that apply across the student screening journey.

The product records screening observations and clinical decisions made by responsible staff. It must not independently invent a diagnosis, treatment, advice or referral outcome.

## 2. Identity and Later-Stage Visibility

- Student identity and visit information must be clear and consistent throughout the visit.
- Clinical entries from earlier stages must remain available to later specialists.
- A specialist must not silently change information owned by an earlier stage.
- Copying information into a later clinical section requires explicit user confirmation.

## 3. Eye and Assessment Distinctions

- Right eye and left eye findings must remain distinguishable.
- Distance and near assessments must remain distinguishable.
- Clinical reports must preserve the distinction between right and left eye.

## 4. Missing and Distinct Values

A missing or blank result must not be interpreted as normal, negative or not applicable.

Where relevant, the following are distinct states:

- Normal.
- No abnormality detected.
- Unable to test.
- Not performed.

Where a required assessment was not performed, the product should capture a reason when the clinical rules require one.

The chief complaint includes an explicit **NAD — No Abnormality Detected** choice. A blank complaint is not NAD.

## 5. Current Product Decisions

The following decisions supersede older prototype descriptions or earlier requirements:

- Age is entered directly and is required. Date of birth is not collected.
- Guardian details and consent fields or consent workflow are not part of the current product scope.
- Initial history is captured in one optional free-form **History Notes** field rather than separate structured medical, ocular, surgical and family-history sections.
- The optometry stage keeps its current agreed assessment order and distinct distance and near cover tests.
- Plano is a supported clinical value and represents numeric zero.
- Fundus examination and fundus annotation remain in scope.
- Anterior-segment annotation is removed.
- A fourth IOP method/option must be defined by the clinical lead; the product must not invent a clinical label for it.
- A spectacle prescription includes a prescription type when a prescription is issued.
- PD is expressed in millimetres.

## 6. Corrections and Amendments

Corrections, returns and amendments must preserve the history of what changed and why.

Once completed, a clinical record is read-only during normal use. Later corrections use a controlled amendment process that preserves original values and amendment history.

## 7. Related Requirements

- The four sequential stages and role handoffs: [Screening Workflow](../mobile/screening-workflow.md).
- Visit queues, returns and amendment lifecycle: [Visit Lifecycle and Work Management](visit-lifecycle-and-work-management.md).
