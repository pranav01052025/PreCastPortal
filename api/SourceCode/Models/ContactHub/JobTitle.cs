using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.ContactHub
{
    public class JobTitle
    {
        [Key]
        public Guid Id { get; set; }
        public string JobTitleID { get; set; }
        public string JobTitleName { get; set; }
        public string JobTitleDetails { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime? RecEndDate { get; set; }
    }
}
