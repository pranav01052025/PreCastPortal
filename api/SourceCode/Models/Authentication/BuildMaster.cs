using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class BuildMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string RevitBuildVersion { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
    }
}
