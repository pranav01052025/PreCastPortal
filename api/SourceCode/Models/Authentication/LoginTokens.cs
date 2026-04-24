using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class LoginTokens
    {
        [Key]
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string Token { get; set; }
        public string Email { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
    }

    public class LoginTokenModel
    {
        public string UserId { get; set; }
        public string Token { get; set; }
       
    }
}

