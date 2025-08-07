using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EGovernmentSystem.Core.Entities;

namespace EGovernmentSystem.Infrastructure.Data.Configurations
{
    public class ServiceConfiguration : BaseEntityConfiguration<Service>
    {
        public override void Configure(EntityTypeBuilder<Service> builder)
        {
            base.Configure(builder);

            builder.HasKey(s => s.Id);
            
            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(s => s.Description)
                .HasMaxLength(1000);
                
            builder.Property(s => s.Fee)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
                
            builder.Property(s => s.ProcessingTimeDays)
                .IsRequired()
                .HasDefaultValue(5);
                
            builder.Property(s => s.RequiredDocuments)
                .HasMaxLength(500);
                
            builder.Property(s => s.IsActive)
                .HasDefaultValue(true);
                
            // Relationships
            builder.HasOne(s => s.Category)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Indexes
            builder.HasIndex(s => s.Name);
            builder.HasIndex(s => s.CategoryId);
            builder.HasIndex(s => s.IsActive);
        }
    }
}
