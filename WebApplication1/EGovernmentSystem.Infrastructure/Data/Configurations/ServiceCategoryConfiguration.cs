using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EGovernmentSystem.Core.Entities;

namespace EGovernmentSystem.Infrastructure.Data.Configurations
{
    public class ServiceCategoryConfiguration : BaseEntityConfiguration<ServiceCategory>
    {
        public override void Configure(EntityTypeBuilder<ServiceCategory> builder)
        {
            base.Configure(builder);

            builder.HasKey(sc => sc.Id);
            
            builder.Property(sc => sc.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(sc => sc.Description)
                .HasMaxLength(500);
                
            builder.Property(sc => sc.IsActive)
                .HasDefaultValue(true);
                
            // Self-referential relationship for subcategories
            builder.HasOne(sc => sc.ParentCategory)
                .WithMany(sc => sc.SubCategories)
                .HasForeignKey(sc => sc.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Indexes
            builder.HasIndex(sc => sc.Name);
            builder.HasIndex(sc => sc.ParentCategoryId);
            builder.HasIndex(sc => sc.IsActive);
        }
    }
}
