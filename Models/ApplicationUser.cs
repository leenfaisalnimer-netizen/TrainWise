using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TrainWise.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
}