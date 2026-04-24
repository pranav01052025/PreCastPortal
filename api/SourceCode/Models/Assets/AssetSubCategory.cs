namespace SourceCode.Models.Assets
{
    public class AssetSubCategory
    {
        public Guid Id { get; set; }
        public string? OrganizationId { get; set; }
        public string AssetSubCategoryId { get; set; }
        public string AssetCategoryId { get; set; }
        public string AssetSubCategoryName { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string RecBy { get; set; }
        public string? MaintainanceInterval { get; set; }
    }
}
