using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SourceCode.Models.Project
{
    public class Project
    {
        [Key]
        public Guid Id { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string? ConstructionProject { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectStage { get; set; }
        public string ProjectStatus { get; set; }
        public string? GeographicalLocation { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string BuildingType { get; set; }
        public byte[]? ProjectImage { get; set; }
        public string? CustomerReferenceNumber { get; set; }
        public int ProjectRevision { get; set; }
       //public int DoorCount { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public bool IsArchived { get; set; }
        public string? Currency { get; set; }
        public Boolean IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Message { get; set; }
        public string? CompanyId { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
        public bool LogStatus { get; set; }  // 19 sept
        //public int HardwareSetCount { get; set; } = 0;
        public double ProjectValue { get; set; } = 0;
        public string? UserUploads { get; set; }
        public bool RetailFlag { get; set; } = false;
       // public string? LatestQuotationNo { get; set; }
        public Boolean RevitUpload { get; set; }
    }
}
