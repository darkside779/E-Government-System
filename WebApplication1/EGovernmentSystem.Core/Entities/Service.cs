using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EGovernmentSystem.Core.Entities
{
    public class Service : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public required string Name { get; set; }
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        [Required]
        public virtual required ServiceCategory Category { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fee { get; set; }
        
        public int ProcessingTimeDays { get; set; } = 5;
        
        [MaxLength(500)]
        public string? RequiredDocuments { get; set; } // Comma-separated list of required document types
        
        public bool IsActive { get; set; } = true;
        
        public virtual ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
