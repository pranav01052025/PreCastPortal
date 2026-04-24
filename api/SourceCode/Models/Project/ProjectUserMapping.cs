namespace SourceCode.Models.Project
{
    public class ProjectUserMapping
    {
        public Guid Id { get; set; }
        public string ProjectId { get; set; }
        public string ExternalUserId { get; set; }
        public bool IsProjectOwner { get; set; }
        public DateTime? AssignDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
