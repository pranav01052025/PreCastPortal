namespace SourceCode.Models.Project
{
    public class ProjectAuthorization
    {
        public Guid Id { get; set; }
        public string ProjectId { get; set; }
        public DateTime? RequestDate { get; set; }
        public string AuthorizationStatus { get; set; }
        public bool ApproveFlag { get; set; }
        public DateTime? AuthorizationDate { get; set; }
        public string? AuthorizationReason { get; set; }
        public string? AuthorizedBy { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
