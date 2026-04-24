using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SourceCode.Models
{
    public class Users
    {
        [Key]
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
        public string JobTitle { get; set; }
        public string? UserType { get; set; }
        public string? UserRole { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string MobileNumber { get; set; }
        public byte[]? UserPhoto { get; set; }
        public byte[]? UserSignature { get; set; }
        public Boolean IsActive { get; set; }
        public Boolean IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string RecBy { get; set; }
        public string? CountryCode { get; set; }
        public bool IsReject {  get; set; } = false;
        public bool DocReadFlag { get; set; } = false;
    }
}
