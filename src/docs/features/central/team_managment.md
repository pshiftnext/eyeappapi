# 03_Team_Management_and_Assignments.md

# Team Management & Assignments

## 1. Purpose

Manage camp-specific teams and assign users to those teams while ensuring that team membership, patient access, and camp scheduling rules are enforced.

## 2. Business Structure

The application follows this hierarchy:

**Organization → School → Camp → Team → Users**

- One camp belongs to exactly one school.
- A camp can have multiple teams.
- Each team is created for a specific camp.
- Teams cannot be transferred between camps.
- A team generally consists of 3–4 members with different roles.
- The organization conducting the eye camp decides the team composition and its members.

## 3. Team Membership Rules

1. A user can belong to only one team within a particular camp.
2. A user cannot serve in multiple teams in the same camp.
3. A team is specific to its camp and cannot be reused or transferred to another camp.
4. The system must prevent scheduling conflicts where the same user is assigned to two camps taking place at the same date and time.
5. Team membership and assignments must follow the user's role and application access restrictions.

## 4. Patient Record Access and Isolation

Patient records must be isolated at the team level.

- Team A cannot view patient records handled by Team B.
- Teams cannot share or access one another's patient records, even when they belong to the same camp.
- Each team can access only the patient records assigned to or handled by that team.
- Patient record access must be enforced by the application, not merely by hiding records in the user interface.

## 5. Team Changes After Camp Starts

Team assignments cannot be changed after a camp has started.

The application must prevent changes to team assignments once the camp is underway. This avoids disruption to patient allocation and team-level record isolation.

## 6. Workflow Configuration

- The initial release will use a fixed medical workflow.
- Configurable workflow steps are outside the scope of the initial release.
- Future releases may consider configurable workflows.

## 7. Team Compositions

The organization conducting the camp decides team composition and membership.

However, the application-level permissions for creating, editing, and managing teams still need confirmation.

## 8. Implementation Notes

- A camp can have multiple teams.
- Each team is camp-specific.
- A team generally has 3–4 members with different roles.
- A user cannot be assigned to multiple teams within the same camp.
- Prevent scheduling conflicts for the same user across overlapping camps.
- Do not implement team transfers between camps.
- Do not allow team assignment changes after a camp has started.
- Enforce patient record isolation at the team level.
- Keep workflow configuration out of the initial release.

## 9. Status

**Business structure, team membership rules, patient record isolation, and mid-camp assignment restrictions are confirmed.**
