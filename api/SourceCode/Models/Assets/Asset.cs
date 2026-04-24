    using System.ComponentModel.DataAnnotations;

    namespace SourceCode.Models.Assets
    {
        public class Asset
        {
            [Key]
            public Guid Id { get; set; }

            public string AssetId { get; set; }   
            public string AssetName { get; set; }

            public string AssetCategory { get; set; }
            public string? AssetSubCategory { get; set; }
            public string? AssetType { get; set; }
            public string? AssetDescription { get; set; }

            public string? AssetTag { get; set; }

            public string? ModelNumber { get; set; }
            public string? Manufacturer { get; set; }
            public string? SerialNumber { get; set; }

            public string Status { get; set; } = "Active"; 

            public DateTime? InstallationDate { get; set; }

            public string? Location { get; set; }

            public DateTime CreatedDate { get; set; } = DateTime.Now;
            public DateTime? RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }
        }
    }
