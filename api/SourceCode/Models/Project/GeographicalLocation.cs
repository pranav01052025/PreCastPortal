namespace SourceCode.Models.Project
{
    public class GeographicalLocation
    {
        public Guid Id { get; set; }
        public string Location { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
