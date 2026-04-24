using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Checklist
{
    public class ChecklistItemOptions
    {
        [Key]
        public Guid ChecklistItemOptionId { get; set; } = Guid.NewGuid(); 

        [Required]
        public Guid ChecklistItemId { get; set; } 

        [Required]
        public string OptionText { get; set; }  

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime RecStartDate { get; set; }

        public DateTime? RecEndDate { get; set; }

    }
}
