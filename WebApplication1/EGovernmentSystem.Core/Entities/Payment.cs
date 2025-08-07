using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EGovernmentSystem.Core.Entities
{
    public class Payment : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public Guid ApplicationId { get; set; }
        
        [ForeignKey(nameof(ApplicationId))]
        public virtual required Application Application { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string TransactionId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } // CreditCard, BankTransfer, etc.
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        
        [MaxLength(50)]
        public string? Currency { get; set; } = "USD";
        
        [MaxLength(100)]
        public string? PaymentProvider { get; set; }
        
        [MaxLength(2000)]
        public string? PaymentProviderData { get; set; } // Raw response from payment provider
        
        public string? Description { get; set; }
        public string? ReceiptUrl { get; set; }
        
        public DateTime? PaidAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
    
    public enum PaymentStatus
    {
        Pending,
        Processing,
        Completed,
        Failed,
        Refunded,
        PartiallyRefunded,
        Cancelled
    }
}
