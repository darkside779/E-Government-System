using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EGovernmentSystem.Core.Entities;

namespace EGovernmentSystem.Infrastructure.Data.Configurations
{
    public class ApplicationConfiguration : BaseEntityConfiguration<Application>
    {
        public override void Configure(EntityTypeBuilder<Application> builder)
        {
            base.Configure(builder);

            builder.HasKey(a => a.Id);
            
            builder.Property(a => a.ReferenceNumber)
                .HasMaxLength(50)
                .IsRequired();
                
            builder.Property(a => a.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Submitted")
                .IsRequired();
                
            builder.Property(a => a.Notes)
                .HasMaxLength(1000);
                
            builder.Property(a => a.SubmittedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");
                
            // Relationships
            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
                
            builder.HasOne(a => a.Service)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Indexes
            builder.HasIndex(a => a.ReferenceNumber)
                .IsUnique();
                
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => a.ServiceId);
            builder.HasIndex(a => a.Status);
builder.HasIndex(a => a.SubmittedAt);
        }
    }
}
