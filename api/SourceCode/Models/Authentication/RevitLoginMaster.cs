using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Authentication
{
    public class RevitLoginMaster

        // changed complete table for Revit add in

    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? FilePath { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
