using EducationPlatform.Modules.Courses.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationPlatform.Modules.Courses.Persistence.DataBase.Configurations;

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");

        builder.HasKey(course => course.Id);

        builder.Property(course => course.Id)
            .ValueGeneratedNever();

        builder.Property(course => course.Name)
            .IsRequired()
            .HasMaxLength(Course.MAX_NAME_LENGTH);

        builder.Property(course => course.Description)
            .IsRequired()
            .HasMaxLength(Course.MAX_DESCRIPTION_LENGTH);

        builder.Property(course => course.Content)
            .IsRequired()
            .HasMaxLength(Course.MAX_CONTENT_LENGTH);

        builder.Property(course => course.CreatedAt)
            .IsRequired();

        builder.Property(course => course.UpdatedAt)
            .IsRequired();
    }
}
