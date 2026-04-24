using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Checklist
{
    public class ChecklistCategory
    {
        [Key]
        public Guid categoryId { get; set; } =  Guid.NewGuid();
        public string categoryName { get; set; }
        public DateTime RecStartDate { get; set; } = DateTime.UtcNow;
        public DateTime? RecEndDate { get; set; }
    }
}
