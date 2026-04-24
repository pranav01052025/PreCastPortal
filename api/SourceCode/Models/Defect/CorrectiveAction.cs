namespace SourceCode.Models.Defect
{
    public class CorrectiveAction
    {
        public Guid Id { get; set; }
        public Guid DefectId { get; set; }
        public string? ActionDescription { get; set; }
        public string? ActionTakenBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionCompletedDate { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime RecEndDate { get; set; }
    }
}
