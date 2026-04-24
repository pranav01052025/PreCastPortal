using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Project
{
    public class ProjectStatusMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string ProjectStatus { get; set; }
        public bool RetailFlag { get; set; } = true;
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
