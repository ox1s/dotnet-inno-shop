using InnoShop.UserManagement.Domain.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnoShop.UserManagement.Infrastructure.Persistence.Configurations;

public class UserConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .ValueGeneratedNever();

        builder.Property(u => u.Email)
            .HasMaxLength(400)
            .IsRequired()
            .HasColumnName("email")
            .HasConversion(
                email => email.Value,
                value => new Email(value));
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.IsActive);
        builder.Property(u => u.IsEmailVerified);
        builder.Property(u => u.EmailVerificationToken);
        builder.Property(u => u.EmailVerificationTokenExpiration);
        builder.Property(u => u.PasswordResetToken)
            .IsRequired(false);
        builder.Property(u => u.PasswordResetTokenExpiration)
            .IsRequired(false);

        builder.Property("_passwordHash")
            .HasColumnName("password_hash");

        builder.HasMany(u => u.Roles)
               .WithMany()
               .UsingEntity("user_roles");

    }
}
