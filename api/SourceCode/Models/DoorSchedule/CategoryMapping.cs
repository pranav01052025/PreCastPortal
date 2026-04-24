namespace SourceCode.Models.DoorSchedule
{
    public class CategoryMapping
    {
        public Guid Id { get; set; }
        public string? CompanyId { get; set; }
        public string ProjectId { get; set; }
        public string? Category { get; set; }
        public string? CategoryName { get; set; }
        public string? MappingParameter { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
