using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EGovernmentSystem.Core.Entities.Identity;

namespace EGovernmentSystem.Core.Entities
{
    public class Application : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public required string UserId { get; set; }
        
        [ForeignKey(nameof(UserId))]
        public virtual required User User { get; set; }
        
        [Required]
        public int ServiceId { get; set; }
        
        [ForeignKey(nameof(ServiceId))]
        public virtual required Service Service { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string ReferenceNumber { get; set; }
        
        [MaxLength(1000)]
        public string? Notes { get; set; }
        
        [Required]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<ApplicationDocument> Documents { get; set; } = new List<ApplicationDocument>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
    
    public enum ApplicationStatus
    {
        Draft,
        Pending,
        UnderReview,
        AdditionalInfoRequired,
        Approved,
        Rejected,
        Completed,
        Cancelled
    }
}
