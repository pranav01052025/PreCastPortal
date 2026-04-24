namespace SourceCode.Models.Authentication
{
    public class ApproveUserModel
    {
        public string UserId { get; set; }
        public string? UserType { get; set; }
        public string? UserRole { get; set; }
        public string? Company { get; set; }
        public Boolean IsApproved { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Message { get; set; }
        public string? RecBy { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Password { get; set; }
    }
}
