using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Assets
{
    public class AssetCategory
    {
        [Key]
        public Guid Id { get; set; }
        public string? OrganizationId { get; set; }
        public string AssetCategoryId { get; set; }
        public string AssetCategoryName { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string RecBy { get; set; }
    }

}
