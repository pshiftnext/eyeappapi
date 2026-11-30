namespace EyeCamp.Domain.Modules.Users;

public sealed class UserRole
{
    private UserRole() { }

    public UserRole(Guid userId, RoleName role, DateTime assignedAt)
    {
        UserId = userId;
        Role = role;
        AssignedAt = assignedAt;
    }

    public Guid UserId { get; private set; }

    public RoleName Role { get; private set; }

    public DateTime AssignedAt { get; private set; }
}
