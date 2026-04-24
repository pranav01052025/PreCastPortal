using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Checklist
{
    public class Checklist
    {
        [Key]
        public Guid ChecklistId { get; set; } = Guid.NewGuid();  

        [Required]
        public string ChecklistName { get; set; }

        [Required]
        public string UserId { get; set; }
        [Required]
        public string ProjectId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime RecStartDate { get; set; }= DateTime.UtcNow;
        public DateTime? RecEndDate { get; set; }
    }
}
