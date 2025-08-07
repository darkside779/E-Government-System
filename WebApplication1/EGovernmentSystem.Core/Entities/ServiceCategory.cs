using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EGovernmentSystem.Core.Entities
{
    public class ServiceCategory : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public int? ParentCategoryId { get; set; }
        public virtual ServiceCategory? ParentCategory { get; set; }
        
        public virtual ICollection<ServiceCategory> SubCategories { get; set; } = new List<ServiceCategory>();
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
        
        public bool IsActive { get; set; } = true;
    }
}
