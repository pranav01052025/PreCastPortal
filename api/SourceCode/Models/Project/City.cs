namespace SourceCode.Models.Project
{
    public class City
    {
        public Guid Id { get; set; }
        public string CityName { get; set; }
        public string? Country { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
    }
}
