
using System.ComponentModel.DataAnnotations;
 
namespace SourceCode.Models.HardwareSet
{
    public class ProductFinishMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string ProductFinishName { get; set; }
        public string ProductFinishCode { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }

    }
}