using System.ComponentModel.DataAnnotations;

namespace TrainWise.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        // 12M  one Department has many Courses
        [Display(Name = "Courses")]
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}