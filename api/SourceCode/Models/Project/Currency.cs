namespace SourceCode.Models.Project
{
    public class Currency
    {
        public Guid Id { get; set; }
        public string CurrencyType { get; set; }
        public double ConversionRate { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
        public string? CurrencySymbol { get; set; }
    }
}
