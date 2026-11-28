using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainWise.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        // 121 each StudentProfile is linked to exactly one ApplicationUser
        [Required]
        [Display(Name = "User Account")]
        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? ApplicationUser { get; set; }

        // M2M (BRIDGE) student enrolled in many courses via Enrollment
        [Display(Name = "Enrollments")]
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
