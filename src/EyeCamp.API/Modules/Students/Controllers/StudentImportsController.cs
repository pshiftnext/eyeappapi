using EyeCamp.API.Security.Authorization;
using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Import;
using EyeCamp.Application.Modules.Students.Import.Contracts;
using EyeCamp.Application.Modules.Students.Import.Services;
using Microsoft.AspNetCore.Mvc;

namespace EyeCamp.API.Modules.Students.Controllers;

public sealed class PreviewStudentImportForm
{
    public Guid SchoolId { get; set; }
    public IFormFile? File { get; set; }
}

[ApiController]
[Route("api/student-imports")]
public sealed class StudentImportsController : ControllerBase
{
    [HttpGet("template"), HasPermission(StudentPermissions.Import)]
    public async Task<IActionResult> Template(
        [FromServices] StudentImportService service,
        CancellationToken ct
    ) =>
        File(
            await service.DownloadTemplateAsync(ct),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "students-template.xlsx"
        );

    [
        HttpPost,
        HasPermission(StudentPermissions.Import),
        RequestSizeLimit(StudentImportLimits.MaximumFileBytes)
    ]
    public async Task<ActionResult<StudentImportDetailResponse>> Preview(
        [FromForm] PreviewStudentImportForm form,
        [FromServices] StudentImportService service,
        CancellationToken ct
    )
    {
        if (
            form.File is null
            || form.File.Length > StudentImportLimits.MaximumFileBytes
            || !string.Equals(
                Path.GetExtension(form.File.FileName),
                ".xlsx",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The roster file is invalid.",
            };
            problem.Extensions["code"] = "student_import.invalid_file";
            return BadRequest(problem);
        }
        await using var stream = form.File.OpenReadStream();
        var result = await service.PreviewAsync(form.SchoolId, form.File.FileName, stream, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Summary.Id }, result);
    }

    [HttpGet, HasPermission(StudentPermissions.Import)]
    public async Task<ActionResult<PagedResult<StudentImportSummaryResponse>>> List(
        [FromServices] StudentImportService service,
        [FromQuery] PaginationRequest paging,
        [FromQuery] Guid? schoolId,
        [FromQuery] string? status,
        CancellationToken ct
    ) => Ok(await service.ListAsync(new(schoolId, status), paging.Page, paging.PageSize, ct));

    [HttpGet("{id:guid}"), HasPermission(StudentPermissions.Import)]
    public async Task<ActionResult<StudentImportDetailResponse>> Get(
        Guid id,
        [FromServices] StudentImportService service,
        [FromQuery] string? outcome,
        [FromQuery] PaginationRequest paging,
        CancellationToken ct
    ) => Ok(await service.GetAsync(id, outcome, paging.Page, paging.PageSize, ct));

    [HttpPost("{id:guid}/confirm"), HasPermission(StudentPermissions.Import)]
    public async Task<ActionResult<StudentImportSummaryResponse>> Confirm(
        Guid id,
        [FromBody] ConfirmStudentImportRequest? request,
        [FromServices] StudentImportService service,
        CancellationToken ct
    ) => Ok(await service.ConfirmAsync(id, request ?? new(), ct));

    [HttpPost("{id:guid}/discard"), HasPermission(StudentPermissions.Import)]
    public async Task<IActionResult> Discard(
        Guid id,
        [FromServices] StudentImportService service,
        CancellationToken ct
    )
    {
        await service.DiscardAsync(id, ct);
        return NoContent();
    }
}
