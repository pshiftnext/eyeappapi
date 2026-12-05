using EyeCamp.Application.Modules.Students.Import.Contracts;
using FluentValidation;

namespace EyeCamp.Application.Modules.Students.Import.Validators;

internal sealed class ConfirmStudentImportRequestValidator
    : AbstractValidator<ConfirmStudentImportRequest>
{
    public ConfirmStudentImportRequestValidator() =>
        RuleForEach(request => request.ExcludeRowNumbers).GreaterThan(1);
}
