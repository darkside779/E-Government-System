using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EGovernmentSystem.Core.Entities;

namespace EGovernmentSystem.Infrastructure.Data.Configurations
{
    public class ApplicationDocumentConfiguration : BaseEntityConfiguration<ApplicationDocument>
    {
        public override void Configure(EntityTypeBuilder<ApplicationDocument> builder)
        {
            base.Configure(builder);

            builder.HasKey(ad => ad.Id);
            
            builder.Property(ad => ad.DocumentType)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(ad => ad.FileName)
                .IsRequired()
                .HasMaxLength(255);
                
            builder.Property(ad => ad.FileType)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.Property(ad => ad.FilePath)
                .IsRequired();
                
            builder.Property(ad => ad.VerificationNotes)
                .HasMaxLength(500);
                
            builder.Property(ad => ad.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending")
                .IsRequired();
                
            // Relationships
            builder.HasOne(ad => ad.Application)
                .WithMany(a => a.Documents)
                .HasForeignKey(ad => ad.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
                
            // Indexes
            builder.HasIndex(ad => ad.ApplicationId);
            builder.HasIndex(ad => ad.DocumentType);
            builder.HasIndex(ad => ad.Status);
        }
    }
}
