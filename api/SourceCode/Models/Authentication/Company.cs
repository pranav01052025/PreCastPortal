using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class Company
    {
        [Key]
        public Guid Id { get; set; }
        public string CompanyId { get; set; }
        public string IndustryID { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        public string? Owner { get; set; }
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
        public string? URL { get; set; }
        public string? CurrencyID { get; set; }
        public string? GovernmentAgency { get; set; }
        public string? AnnualRevenue { get; set; }
        public string? NoteForCompetitor { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string? RecBy { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? CompanyEmail { get; set; }
    }
}