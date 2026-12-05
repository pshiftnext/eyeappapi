using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Modules.Students.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Students.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(StudentService studentService) : ControllerBase
{
    [HttpGet]
    [HasPermission(StudentPermissions.View)]
    public async Task<ActionResult<PagedResult<StudentSummaryResponse>>> List(
        [FromQuery] PaginationRequest pagination,
        [FromQuery] Guid? schoolId,
        [FromQuery] string? @class,
        [FromQuery] string? section,
        [FromQuery] bool isActive = true,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            await studentService.ListAsync(
                pagination.Page,
                pagination.PageSize,
                schoolId,
                @class,
                section,
                isActive,
                search,
                cancellationToken
            )
        );

    [HttpGet("{id:guid}")]
    [HasPermission(StudentPermissions.View)]
    public async Task<ActionResult<StudentResponse>> Get(
        Guid id,
        CancellationToken cancellationToken
    ) => Ok(await studentService.GetAsync(id, cancellationToken));

    [HttpPost]
    [HasPermission(StudentPermissions.Create)]
    public async Task<ActionResult<StudentSaveResponse>> Create(
        CreateStudentRequest request,
        CancellationToken cancellationToken
    )
    {
        var result = await studentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Student.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(StudentPermissions.Edit)]
    public async Task<ActionResult<StudentSaveResponse>> Update(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken
    ) => Ok(await studentService.UpdateAsync(id, request, cancellationToken));

    [HttpPost("{id:guid}/archive")]
    [HasPermission(StudentPermissions.Archive)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken)
    {
        await studentService.ArchiveAsync(id, cancellationToken);
        return NoContent();
    }
}
