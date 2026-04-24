namespace SourceCode.Models.Project
{
    public class ProjectStage
    {
        public Guid Id { get; set; }
        public string Stage { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
