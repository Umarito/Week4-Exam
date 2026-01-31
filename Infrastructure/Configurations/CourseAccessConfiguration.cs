using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CourseAccessConfiguration : IEntityTypeConfiguration<CourseAccess>
{
    public void Configure(EntityTypeBuilder<CourseAccess> builder)
    {
        builder.ToTable("CourseAccesses");
        builder.HasKey(g => g.Id);
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(a => a.GrantedAt).HasDefaultValueSql("NOW()");
    }
}