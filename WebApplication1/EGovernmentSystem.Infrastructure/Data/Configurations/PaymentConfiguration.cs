using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EGovernmentSystem.Core.Entities;

namespace EGovernmentSystem.Infrastructure.Data.Configurations
{
    public class PaymentConfiguration : BaseEntityConfiguration<Payment>
    {
        public override void Configure(EntityTypeBuilder<Payment> builder)
        {
            base.Configure(builder);

            builder.HasKey(p => p.Id);
            
            builder.Property(p => p.TransactionId)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.Property(p => p.PaymentMethod)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.Property(p => p.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
                
            builder.Property(p => p.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("USD")
                .IsRequired();
                
            builder.Property(p => p.Status)
                .HasMaxLength(50)
                .IsRequired();
                
            builder.Property(p => p.Description)
                .HasMaxLength(500);
                
            builder.Property(p => p.ReceiptUrl)
                .HasMaxLength(500);
                
            builder.Property(p => p.PaymentProvider)
                .HasMaxLength(100);
                
            // Relationships
            builder.HasOne(p => p.Application)
                .WithMany(a => a.Payments)
                .HasForeignKey(p => p.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Indexes
            builder.HasIndex(p => p.TransactionId)
                .IsUnique();
                
            builder.HasIndex(p => p.ApplicationId);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.PaidAt);
        }
    }
}
