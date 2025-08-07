using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EGovernmentSystem.Core.Entities.Identity;

namespace EGovernmentSystem.Core.Entities
{
    public class ApplicationDocument : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        public int ApplicationId { get; set; }
        
        [ForeignKey(nameof(ApplicationId))]
        public virtual required Application Application { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string DocumentType { get; set; }
        
        [Required]
        [MaxLength(255)]
        public required string FileName { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string FileType { get; set; }
        
        [Required]
        [MaxLength(500)]
        public required string FilePath { get; set; }
        
        [MaxLength(1000)]
        public string? VerificationNotes { get; set; }
        
        [Required]
        public DocumentVerificationStatus Status { get; set; } = DocumentVerificationStatus.Pending;
        
        public string? VerifiedById { get; set; }
        
        [ForeignKey(nameof(VerifiedById))]
        public virtual User? VerifiedBy { get; set; }
        
        public DateTime? VerifiedAt { get; set; }
    }
    
    public enum DocumentVerificationStatus
    {
        Pending,
        Verified,
        Rejected,
        AdditionalInfoRequired
    }
}
