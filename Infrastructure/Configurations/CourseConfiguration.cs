using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.HasKey(g => g.Id);
        builder.Property(a => a.Title).IsRequired().HasMaxLength(150);
        builder.Property(a => a.Description).HasMaxLength(200);
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(a => a.IsPublished).HasDefaultValueSql("true");
    }
}