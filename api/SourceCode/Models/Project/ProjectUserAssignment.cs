namespace SourceCode.Models.Project
{
    public class ProjectUserAssignment
    {
        public Guid Id { get; set; }
        public string ProjectId { get; set; }
        public string InternalUserId { get; set; }
        public DateTime? AssignDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
