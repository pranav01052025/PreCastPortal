namespace SourceCode.Models.Project
{
    public class UpdateProjectByUserModel
    {
        public string? CustomerReferenceNumber { get; set; }
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectStage { get; set; }
        public string? GeographicalLocation { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? BuildingType { get; set; }
        public string? RecBy { get; set; }
    }
}
