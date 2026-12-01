# Eye Camp – API Design Document

| Property    | Value      |
| ----------- | ---------- |
| Document ID | EC-API-001 |
| Version     | 1.1        |

## 1. Purpose

This document defines the standards and conventions for designing and implementing the Eye Camp backend APIs.

It establishes:

- API routing conventions.
- HTTP methods and status codes.
- Request and response structures.
- Validation standards.
- Error handling.
- Authentication and authorization expectations.
- Pagination, filtering and sorting.
- API documentation standards.

Detailed endpoint definitions will be derived from the approved Phase 1 Requirements Specification.

## 2. Scope

### In Scope

- REST API conventions.
- Request and response DTOs.
- HTTP status codes.
- Validation.
- Error responses.
- Authentication requirements.
- Pagination and filtering.
- OpenAPI documentation.
- React integration contracts.

## 3. API Design Principles

1. APIs should follow REST principles where appropriate.
2. Endpoints should represent business resources and operations.
3. API contracts must not expose EF Core entities directly.
4. Use dedicated request and response DTOs.
5. Controllers must remain thin.
6. Application services handle use-case orchestration.
7. All client input must be validated on the server.
8. Authorization must be enforced by the backend.
9. Team-level data isolation must be enforced independently of frontend behavior.
10. API responses and errors must follow consistent conventions.

## 4. Base URL, Versioning and Routing

Routing convention:

```text
/api/v1/{resource}
```

Versioning:

- URL-based versioning is used (`/api/v1/`).
- A new version is introduced only when breaking changes are required.

Endpoint organization:

- Endpoints are organized by module.
- The endpoint inventory for each module is derived from the approved Requirements Specification.

Routing guidelines:

- Use plural, lowercase resource names for collections.
- Use resource identifiers for individual records.
- Use nested routes when parent-child relationships are meaningful.
- Avoid unnecessary route nesting.
- Avoid verbs in resource names when standard HTTP methods are sufficient.
- Use explicit action endpoints for business operations that do not map naturally to CRUD.

Code follows `/api/v1/{resource}` for Organizations, Users, and Teams. Login is currently `POST /api/auth/login`, outside that versioned resource route. Keep this distinction explicit when documenting or adding clients; changing the login route requires a deliberate API contract change.

## 5. HTTP Methods

| Method | Purpose                                         |
| ------ | ----------------------------------------------- |
| GET    | Retrieve data                                   |
| POST   | Create a resource or execute an operation       |
| PUT    | Replace or fully update a resource              |
| PATCH  | Partially update a resource                     |
| DELETE | Delete or deactivate a resource where permitted |

GET requests must not modify application state.

## 6. HTTP Status Codes

| Status Code               | Usage                                        |
| ------------------------- | -------------------------------------------- |
| 200 OK                    | Successful request                           |
| 201 Created               | Resource successfully created                |
| 202 Accepted              | Request accepted for asynchronous processing |
| 204 No Content            | Successful operation without response body   |
| 400 Bad Request           | Invalid request or validation failure        |
| 401 Unauthorized          | Missing, invalid or expired authentication   |
| 403 Forbidden             | Authenticated user lacks permission          |
| 404 Not Found             | Requested resource unavailable               |
| 409 Conflict              | State or concurrency conflict                |
| 422 Unprocessable Entity  | Semantically invalid request, if adopted     |
| 429 Too Many Requests     | Rate limit exceeded                          |
| 500 Internal Server Error | Unexpected server error                      |

Status codes must be used consistently across modules.

## 7. Request Structure

Standard API requests should use JSON.

Guidelines:

- Use appropriate data types.
- Validate required fields.
- Define maximum lengths and allowed values.
- Use camelCase for JSON property names.
- Use ISO 8601 for dates and times. Timestamps in requests must be expressed in UTC.
- Avoid accepting calculated values that the server should derive.
- Never send passwords, tokens or sensitive values through URL query parameters.
- Apply reasonable request-size limits.

## 8. Response Structure

API responses must use dedicated response DTOs.

Successful requests return the response DTO directly, without a common response envelope. Collection endpoints return consistent pagination metadata.

Guidelines:

- Do not return database entities directly.
- Return only fields required by the frontend.
- Avoid exposing internal implementation details.
- Avoid circular object references.
- Use camelCase for JSON properties and PascalCase for C# properties.
- Handle nullable fields consistently.
- Avoid unnecessarily large responses.

Date and time conventions:

- Use ISO 8601 date/time formats.
- Timestamps are stored in UTC.
- The API always communicates in UTC.
- The frontend is responsible for converting to the user's local time zone.

## 9. Request Validation

FluentValidation is the confirmed validation framework.

Validation requirements:

- Create separate validators for applicable request DTOs.
- Organize validators by feature/module.
- Execute validation consistently before application services process requests.
- Return field-level validation errors where appropriate.
- Keep business invariants in the domain/application layer.
- Do not rely on frontend validation for data integrity.

Validation must not be implemented exclusively inside controllers.

## 10. Error Handling

The API must provide consistent error responses using RFC 9457 Problem Details.

Each error response must include `title`, `status`, `detail`, and `traceId`. Application-specific error codes and field-level validation errors must be included where applicable.

Illustrative validation error response:

\```json
{
"title": "Validation failed",
"status": 400,
"detail": "One or more fields contain invalid values.",
"instance": "/api/v1/example",
"traceId": "server-generated-id",
"errors": {
"fieldName": ["A validation error message."]
}
}
\```

Error handling principles:

- Return deliberate, user-safe business error messages in the Problem Details `detail` field; use typed business exceptions for expected failures.
- Do not expose stack traces or raw infrastructure exception messages to clients.
- Do not expose SQL errors or connection strings.
- Do not expose sensitive information.
- Log unexpected exceptions on the server.
- Include a correlation or trace identifier.
- Use appropriate HTTP status codes.

## 11. Authentication

JWT bearer authentication is used for protected API endpoints.

- Protected endpoints require valid authentication.
- Public endpoints must be explicitly identified.
- Authentication failures must return consistent API responses.

Token format, claims, validation parameters, lifetime, signing and account-status enforcement are defined in the Security Design Document.

## 12. Authorization and Team Scope

The API must enforce authorization on the backend and must not rely on frontend behavior.

For team-scoped resources, the server must determine the authenticated user's authorized scope. Client-supplied TeamId or CampId must not independently establish access. The API must not expose a generic mechanism for bypassing team-level data isolation.

The detailed authorization model, scope resolution, Global Query Filter requirements and permitted exceptions are defined in the Security Design Document.

## 13. Pagination

Collection endpoints that may return large datasets should support pagination.

Convention:

```http
GET /api/v1/resources?page=1&pageSize=20
```

Response metadata:

```json
{
    "items": [ ... ],
    "page": 1,
    "pageSize": 20,
    "totalCount": 100,
}
```

Guidelines:

- Default page size is 20.
- Maximum page size is 100.
- Use stable sorting.
- Return consistent pagination metadata.
- Validate page and pageSize values.
- Avoid retrieving unnecessarily large datasets.

## 14. Filtering and Sorting

Filtering and sorting should be supported where required by the relevant business use case.

Guidelines:

- Whitelist supported filter fields.
- Whitelist supported sort fields.
- Validate filter values.
- Do not concatenate arbitrary user input into SQL.
- Ensure filtering does not bypass authorization or team isolation.

The supported filters will be documented with individual endpoints.

## 15. Concurrency and Duplicate Requests

Some business operations may involve simultaneous updates or repeated submissions.

The endpoint design must identify such operations and define appropriate safeguards.

Possible mechanisms include:

- Optimistic concurrency.
- Database transactions.
- Idempotency keys.

Idempotency keys are introduced for selected operations where duplicate submissions could cause incorrect business transactions.

These mechanisms should be introduced where business requirements justify them, not applied indiscriminately to every endpoint.

## 16. File Upload and Download

File handling is supported only where required by the approved requirements.

Where file handling is required:

- Validate file extensions and actual content.
- Enforce file-size limits.
- Restrict permitted file types.
- Store files outside the public web root or in approved storage.
- Authorize every download.
- Avoid exposing physical storage paths.

## 17. CORS

CORS must be configured for explicitly configured React frontend origins only.

Requirements:

- Do not allow unrestricted origins in production.
- Maintain separate origin configuration for development and production.
- Allow only necessary HTTP methods.
- Allow only required request headers.
- Revisit CSRF protections if cookie-based authentication is introduced.

CORS must not be treated as an authentication or authorization mechanism.

## 18. OpenAPI Documentation

OpenAPI documentation must be generated for the backend API.

It should document:

- Endpoint paths.
- HTTP methods.
- Request DTOs.
- Response DTOs.
- Validation requirements.
- Status codes.
- Authentication requirements.
- Error responses.
- Relevant examples.

The OpenAPI specification will serve as an integration reference for the React frontend.

Exposure policy:

- Swagger/OpenAPI is enabled in development.
- In production, documentation access is restricted to authorized users or public exposure is disabled.

---

End of Document
