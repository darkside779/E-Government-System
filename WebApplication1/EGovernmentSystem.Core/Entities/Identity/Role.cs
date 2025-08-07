using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EGovernmentSystem.Core.Entities.Identity
{
    public class Role : IdentityRole
    {
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
