namespace SourceCode.Models.Authentication
{
    public class UpdateUserModel
    {
        public string UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MobileNumber { get; set; }
        public string? RecBy { get; set; }
    }
}
