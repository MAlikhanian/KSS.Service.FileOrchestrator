using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using KSS.Entity;

namespace KSS.Data.Configuration
{
    public class StorageInstanceConfiguration : IEntityTypeConfiguration<StorageInstance>
    {
        public void Configure(EntityTypeBuilder<StorageInstance> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => new { e.InstanceCode, e.Category }).IsUnique();
            builder.Property(e => e.InstanceCode).IsRequired().HasMaxLength(5).IsUnicode(false);
            builder.Property(e => e.BaseUrl).IsRequired().HasMaxLength(200).IsUnicode(false);
            builder.Property(e => e.MaxPersonCount).HasDefaultValue(5000);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.Category).IsRequired().HasMaxLength(50).IsUnicode(false);
        }
    }
}
