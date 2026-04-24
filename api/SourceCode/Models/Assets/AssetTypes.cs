namespace SourceCode.Models.Assets
{
    public class AssetTypes
    {
        public Guid Id { get; set; }
        public string? OrganizationId { get; set; }
        public string AssetTypeId { get; set; }
        public string? AssetTypeName { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string RecBy { get; set; }
    }
}
