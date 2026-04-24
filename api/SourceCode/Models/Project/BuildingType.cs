namespace SourceCode.Models.Project
{
    public class BuildingType
    {
        public Guid Id { get; set; }
        public string Type { get; set; }
        public string? FilePath { get; set; }   // 2209
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
