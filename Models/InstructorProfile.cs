using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainWise.Models
{
    public class InstructorProfile
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Specialization")]
        public string? Specialization { get; set; }

        // One-to-One: each InstructorProfile is linked to exactly one ApplicationUser
        [Required]
        [Display(Name = "User Account")]
        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? ApplicationUser { get; set; }

        // M2M (SHADOW) instructor teaches many courses
        [Display(Name = "Assigned Courses")]
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}