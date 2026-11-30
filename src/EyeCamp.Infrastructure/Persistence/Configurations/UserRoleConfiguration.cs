using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

public sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(userRole => new { userRole.UserId, userRole.Role });
        builder
            .Property(userRole => userRole.Role)
            .HasConversion(role => RoleCodes.Get(role), code => RoleCodes.ParsePersisted(code))
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(userRole => userRole.AssignedAt).IsRequired();
        builder
            .HasOne<User>()
            .WithMany(user => user.Roles)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
