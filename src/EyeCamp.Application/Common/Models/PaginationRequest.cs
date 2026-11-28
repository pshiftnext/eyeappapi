namespace EyeCamp.Application.Common.Models;

public sealed record PaginationRequest(int Page = 1, int PageSize = 20);
