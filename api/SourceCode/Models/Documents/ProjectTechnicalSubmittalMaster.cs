using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Documents
{
    public class ProjectTechnicalSubmittalMaster
    {
        [Key]
        public Guid Id { get; set; }
     //   public int? DocId { get; set; }
        public string ProjectId { get; set; }
        public string FileName { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
