namespace SourceCode.Models.Authentication
{
    public class UserObjFromUIModel
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? UserType { get; set; }
        public string? Company { get; set; }
        public string? JobTitle { get; set; }
        public string? MobileNumber { get; set; }
        public string? Password { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? CountryCode { get; set; }
        public Boolean RegistrationFromPortal { get; set; } = false;
        public string? RecBy { get; set; }
        public string? UserRole { get; set; }
        public bool DocReadFlag { get; set; } = false;

    }
}
