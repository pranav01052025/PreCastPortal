namespace SourceCode.Models.Defect
{
    public class Defect
    {
        public Guid Id { get; set; }

        public string? DefectId { get; set; }
        public string? ProjectId { get; set; }
        public string? AssetId { get; set; }
     
        public string? DefectTitle { get; set; }
        public string? DefectDescription { get; set; }
        public string? Severity { get; set; }
        public string? Status { get; set; }
       
        public string? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime? RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }

        public List<CorrectiveAction> CorrectiveActions { get; set; }

        public ICollection<DefectAttachment> DefectAttachments { get; set; }

    }
}
