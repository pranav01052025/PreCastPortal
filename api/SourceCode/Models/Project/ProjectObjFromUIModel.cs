namespace SourceCode.Models.Project
{
    public class ProjectObjFromUIModel
    {
        public string? CustomerReferenceNumber { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectStage { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? BuildingType { get; set; }
        public string? LastUpdatedBy { get; set; }
        public string? RecBy { get; set; }
        public Boolean RetailFlag { get; set; }
        public Boolean RevitUpload { get; set; } = true;
        public string? CompanyName { get; set; }
        public string? ProjectOwner { get; set; }
    }

    public class ProjectObjFromUIModelForRetail
    {
        //public string? ConstructionProject { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectName { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? LastUpdatedBy { get; set; }
        public string? RecBy { get; set; }
        public Boolean RetailFlag { get; set; }
        public Boolean RevitUpload { get; set; } = true;
    }
}
