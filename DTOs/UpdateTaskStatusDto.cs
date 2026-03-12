using System.ComponentModel.DataAnnotations;

namespace DevSimple.DTOs
{
    public class UpdateTaskStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}