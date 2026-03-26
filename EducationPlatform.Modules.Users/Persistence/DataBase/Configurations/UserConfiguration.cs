using EducationPlatform.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationPlatform.Modules.Users.Persistence.DataBase.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .ValueGeneratedNever();

        builder.Property(user => user.Name)
            .IsRequired()
            .HasMaxLength(User.MAX_NAME_LENGTH);

        builder.Property(user => user.UserName)
            .IsRequired()
            .HasMaxLength(User.MAX_USERNAME_LENGTH);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(User.MAX_EMAIL_LENGTH);

        builder.Property(user => user.HashedPassword)
            .IsRequired()
            .HasMaxLength(User.MAX_PASSWORD_LENGTH);

        builder.Property(user => user.CreatedAt)
            .IsRequired();

        builder.Property(user => user.UpdatedAt)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.HasIndex(user => user.UserName)
            .IsUnique();
    }
}
