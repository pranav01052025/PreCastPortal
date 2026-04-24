namespace SourceCode.Models.Project
{
    public class Country
    {
        public Guid Id { get; set; }
        public string CountryName { get; set; }
        public string? CountryCode { get; set; }
        public string? Continent { get; set; }
        public double CurrencyConversionRate { get; set; } = 5;
        public double VAT { get; set; } = 5;
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
        public string? CountryMobileCode { get; set; }
    }
}
