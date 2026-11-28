namespace EyeCamp.Domain.Common;

public interface IHasUpdatedAt
{
    DateTime? UpdatedAt { get; set; }
}
