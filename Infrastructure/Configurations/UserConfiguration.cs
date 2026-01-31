using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(g => g.Id);
        builder.Property(a => a.FullName).HasMaxLength(100).IsRequired();
        builder.HasIndex(a => a.Email).IsUnique();
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");
    }
}