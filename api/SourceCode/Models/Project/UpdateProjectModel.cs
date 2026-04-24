namespace SourceCode.Models.Project
{
    public class UpdateProjectModel
    {
        public string? CustomerReferenceNumber { get; set; }
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ConstructionProject { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectStage { get; set; }
        public string? ProjectStatus { get; set; }
        public string? GeographicalLocation { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? BuildingType { get; set; }
        public bool IsArchived { get; set; }
        public string? Currency { get; set; }
        public bool IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Message { get; set; }
        public string? AssignedUsers { get; set; }
        public string? MappingUsers { get; set; }
        public string? UploadAccessUsers { get; set; }
        public string? LastUpdatedBy { get; set; }
        public string? RecBy { get; set; }
        public bool RetailFlag { get; set; }
    }

    public class UpdateRetailProjectModel
    {
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ConstructionProject { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectStatus { get; set; }
        public string? GeographicalLocation { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public bool IsArchived { get; set; }
        public string? Currency { get; set; }
        public bool IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Message { get; set; }
        public string? AssignedUsers { get; set; }
        public string? MappingUsers { get; set; }
        public string? UploadAccessUsers { get; set; }
        public string? LastUpdatedBy { get; set; }
        public string? RecBy { get; set; }
        public bool RetailFlag { get; set; }
    }

}
