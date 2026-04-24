using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.ContactHub
{
    public class Industry
    {
        [Key]
        public Guid Id { get; set; }
        public string IndustryID { get; set; }
        public string IndustryName { get; set; }
        public string IndustryDetails { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime? RecEndDate { get; set; }
    }
}
