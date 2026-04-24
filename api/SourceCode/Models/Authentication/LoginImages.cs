using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class LoginImages
    {
        [Key]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Path { get; set; }
        public string? RecBy { get; set; }
    }
}
