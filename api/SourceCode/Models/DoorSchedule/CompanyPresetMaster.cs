using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.DoorSchedule
{
    public class CompanyPresetMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string CompanyId { get; set; }
        public string PresetName { get; set; }
        public string? Category { get; set; }
        public string? CategoryName { get; set; }
        public string? MappingParameter { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
