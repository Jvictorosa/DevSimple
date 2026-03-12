using System.ComponentModel.DataAnnotations;

namespace DevSimple.DTOs
{
    public class CreateProjectDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}