using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.ContactHub
{
    public class CompanyContact
    {
        [Key]
        public Guid Id { get; set; }
        public string CompanyContactID { get; set; }
        public string CompanyID { get; set; }
        public string JobTitleID { get; set; }
        public string ContactName { get; set; }
        public string? Address { get; set; }
        public string? CountryID { get; set; }
        public string? CityID { get; set; }
        public string? ZipCode { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? EmailID { get; set; }
        public string? UserId { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime? RecEndDate { get; set; }
    }
}
