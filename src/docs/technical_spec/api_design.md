# Eye Camp â€“ API Design Document

| Property          | Value                   |
| ----------------- | ----------------------- |
| Document ID       | EC-API-001              |
| Version           | 1.0                     |
| Status            | Draft                   |
| Backend           | ASP.NET Core 10 Web API |
| Frontend Consumer | React.js                |
| Authentication    | JWT                     |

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

### Out of Scope

- React frontend implementation.
- Database schema design.
- Detailed security architecture.
- Hosting and deployment configuration.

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

## 4. Base URL and Routing

Proposed routing convention:

```text
/api/v1/{resource}
```

API versioning strategy is pending confirmation.

Routing guidelines:

- Use plural resource names for collections.
- Use resource identifiers for individual records.
- Use nested routes when parent-child relationships are meaningful.
- Avoid unnecessary route nesting.
- Avoid verbs in resource names when standard HTTP methods are sufficient.
- Use explicit action endpoints for business operations that do not map naturally to CRUD.

Illustrative examples:

```http
GET    /api/v1/resources
GET    /api/v1/resources/{id}
POST   /api/v1/resources
PUT    /api/v1/resources/{id}
PATCH  /api/v1/resources/{id}
DELETE /api/v1/resources/{id}
```

These are examples only, not approved Eye Camp endpoints.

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
- Use consistent date/time representations.
- Avoid accepting calculated values that the server should derive.
- Never send passwords, tokens or sensitive values through URL query parameters.
- Apply reasonable request-size limits.

The exact date and timezone conventions will be established based on business requirements.

## 8. Response Structure

API responses must use dedicated response DTOs.

Guidelines:

- Do not return database entities directly.
- Return only fields required by the frontend.
- Avoid exposing internal implementation details.
- Avoid circular object references.
- Maintain consistent property naming.
- Handle nullable fields consistently.
- Avoid unnecessarily large responses.

The exact JSON naming convention and common response envelope remain pending decisions.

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

The API must provide consistent error responses.

Recommended approach: RFC 9457 Problem Details, with optional application-specific error codes and validation details.

Illustrative response:

```json
{
	"type": "about:blank",
	"title": "Validation failed",
	"status": 400,
	"detail": "One or more fields contain invalid values.",
	"instance": "/api/v1/example",
	"traceId": "server-generated-id",
	"errors": {
		"fieldName": ["A validation error message."]
	}
}
```

The final response format must be standardized before implementation.

Error handling principles:

- Return deliberate, user-safe business error messages in the Problem Details `detail` field; use typed business exceptions for expected failures.
- Do not expose stack traces or raw infrastructure exception messages to clients.
- Do not expose SQL errors or connection strings.
- Do not expose sensitive information.
- Log unexpected exceptions on the server.
- Include a correlation or trace identifier.
- Use appropriate HTTP status codes.

## 11. Authentication

JWT bearer authentication will be used for protected API endpoints.

Requirements:

- Protected endpoints require valid authentication.
- Public endpoints must be explicitly identified.
- Token validation must happen on the server.
- Expired or invalid tokens must be rejected.
- Sensitive endpoints must require appropriate authorization.
- Authentication failures must return consistent responses.

Detailed JWT configuration will be defined in the Security Design Document.

## 12. Authorization and Team Scope

Authorization must be enforced by the backend.

For team-scoped resources:

- The server determines the authenticated user's authorized scope.
- Client-supplied TeamId or CampId must not independently establish access.
- Global Query Filters will provide default data filtering.
- Application services must perform additional authorization checks.
- Cross-team access must be denied unless an explicitly approved administrative use case permits it.

The API must not expose a generic mechanism for bypassing team-level data isolation.

## 13. Pagination

Collection endpoints that may return large datasets should support pagination.

Proposed convention:

```http
GET /api/v1/resources?page=1&pageSize=20
```

Guidelines:

- Define a default page size.
- Enforce a maximum page size.
- Use stable sorting.
- Return consistent pagination metadata.
- Validate page and pageSize values.
- Avoid retrieving unnecessarily large datasets.

Exact defaults remain pending.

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
- Idempotency keys for selected state-changing operations.

These mechanisms should be introduced where business requirements justify them, not applied indiscriminately to every endpoint.

## 16. File Upload and Download

If file handling is required by the approved requirements:

- Validate file extensions and actual content.
- Enforce file-size limits.
- Restrict permitted file types.
- Store files outside the public web root or in approved storage.
- Authorize every download.
- Avoid exposing physical storage paths.
- Apply malware scanning where appropriate.

File storage requirements and provider remain pending.

## 17. CORS

CORS must be configured for approved React frontend origins.

Requirements:

- Do not allow unrestricted origins in production.
- Allow only necessary HTTP methods.
- Allow only required request headers.
- Maintain environment-specific origin configuration.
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

## 19. Pending API Decisions

- API versioning strategy.
- Final endpoint inventory.
- Base URL conventions.
- JSON naming conventions.
- Standard response format.
- Final Problem Details structure.
- Pagination defaults and limits.
- Date/time serialization conventions.
- Rate-limiting policies.
- File upload/download requirements.
- Idempotency requirements for specific operations.
- CORS origins.
- API documentation exposure policy.

These decisions must be finalized before the corresponding API contracts are considered approved.

## 20. Related Documents

| Document                        | Responsibility                |
| ------------------------------- | ----------------------------- |
| Requirements Specification      | Functional behavior           |
| Technical Architecture & Design | Application structure         |
| API Design                      | HTTP contracts                |
| Security Design                 | Access control and protection |
| Infrastructure & Deployment     | Runtime and hosting           |
| Database Design                 | Persistence structure         |

---

End of Document



