using EyeCamp.Application.Modules.Users;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Modules.Users.Persistence;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);
        builder.Property(user => user.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(user => user.LastName).IsRequired().HasMaxLength(100);
        builder.Property(user => user.Username).IsRequired().HasMaxLength(100);
        builder
            .HasIndex(user => user.Username)
            .IsUnique()
            .HasDatabaseName(UserConstraintNames.UsernameUniqueIndex);
        builder.Property(user => user.Email).IsRequired().HasMaxLength(320);
        builder
            .HasIndex(user => user.Email)
            .IsUnique()
            .HasDatabaseName(UserConstraintNames.EmailUniqueIndex);
        builder.Property(user => user.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(user => user.CreatedAt).IsRequired();
        builder
            .HasOne(user => user.Organization)
            .WithMany(organization => organization.Users)
            .HasForeignKey(user => user.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder
            .HasMany(user => user.Roles)
            .WithOne()
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder
            .Navigation(user => user.Roles)
            .HasField("_roles")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
