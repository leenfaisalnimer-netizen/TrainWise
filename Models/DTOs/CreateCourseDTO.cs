using System.ComponentModel.DataAnnotations;

namespace TrainWise.Models.DTOs
{
    public class CreateCourseDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(1, 10)]
        public int Credits { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}