using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Project
{
    public class ProjectHierarchyMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string ParentId { get; set; }
        public string ChildId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
