namespace EyeCamp.Application.Modules.Teams;

public static class TeamConstraintNames
{
    public const string NameUniqueIndex = "IX_Teams_Name";
    public const string CurrentMembershipUniqueIndex = "IX_TeamMemberships_TeamId_UserId_Current";
}
