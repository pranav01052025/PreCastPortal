using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class UserPassword
    {
        [Key]
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
        public string? OTP { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string RecBy { get; set; }
    }
}
