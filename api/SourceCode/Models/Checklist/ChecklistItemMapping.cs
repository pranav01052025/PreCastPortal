using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Checklist
{
    public class ChecklistItemMapping
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ChecklistId { get; set; }
        public Guid ChecklistItemId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime RecStartDate { get; set; } = DateTime.UtcNow;
        public DateTime? RecEndDate { get; set; }
    }
}
