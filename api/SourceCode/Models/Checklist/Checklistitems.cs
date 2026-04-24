using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Checklist
{
    public class CheckListItems
    {
        [Key]
        public Guid ChecklistItemId { get; set; } = Guid.NewGuid();  

        //[Required]
        //public Guid ChecklistId { get; set; }  

        [Required]
        public string Question { get; set; }
        public Guid categoryId { get; set; }

        public string? SpecificationType { get; set; }

        public string? Value { get; set; }
        public bool? YesNo { get; set; }
        public decimal? FromValue { get; set; }   
        public decimal? ToValue { get; set; }      

        public string? EvaluationMethod { get; set; }
        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime RecStartDate { get; set; } = DateTime.UtcNow;

        public DateTime? RecEndDate { get; set; }
    }
}

