using System.ComponentModel.DataAnnotations;

namespace TaskManager.API.DTOs
{
    public class CreateTaskDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string? Title { get; set; }

        [Required]
        public Guid UserId { get; set; }

    }
}
