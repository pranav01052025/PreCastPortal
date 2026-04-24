using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Data;
using SourceCode.Helper;
using SourceCode.Models.Assets;



[Route("api/[controller]")]
[ApiController]
public class AssetController : ControllerBase
{
    private readonly SilverShoreDBContext _context;
    private readonly IPdfService _pdfService;

    public AssetController(SilverShoreDBContext context, IPdfService pdfService)
    {
        _context = context;
        _pdfService = pdfService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
    {
        var query = from a in _context.Assets

                    join c in _context.AssetCategories
                        on a.AssetCategory equals c.AssetCategoryId into cat
                    from c in cat.DefaultIfEmpty()

                    join s in _context.AssetSubCategories
                        on a.AssetSubCategory equals s.AssetSubCategoryId into sub
                    from s in sub.DefaultIfEmpty()

                    join t in _context.AssetTypes
                        on a.AssetType equals t.AssetTypeId into typ
                    from t in typ.DefaultIfEmpty()

                    where a.RecEndDate == null

                    select new
                    {
                        a.Id,
                        a.AssetId,
                        a.AssetName,

                        a.AssetCategory,
                        AssetCategoryName = c.AssetCategoryName,

                        a.AssetSubCategory,
                        AssetSubCategoryName = s.AssetSubCategoryName,

                        a.AssetType,
                        AssetTypeName = t.AssetTypeName,
                        a.ModelNumber,
                        a.Manufacturer,
                        a.AssetDescription,
                        a.Status,
                        a.Location,
                        a.CreatedDate
                    };

        var totalRecords = await query.CountAsync();

        var data = await query
            .OrderByDescending(x=>x.CreatedDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            totalRecords,
            assetData = data
        });
    }

    [Authorize]
    [HttpGet("by-asset-id/{assetId}")]
    public async Task<IActionResult> GetByAssetId(string assetId)
    {
        var asset = await (
            from a in _context.Assets

            join c in _context.AssetCategories
                on a.AssetCategory equals c.AssetCategoryId into cat
            from c in cat.DefaultIfEmpty()

            join sc in _context.AssetSubCategories
                on a.AssetSubCategory equals sc.AssetSubCategoryId into sub
            from sc in sub.DefaultIfEmpty()

            join t in _context.AssetTypes
                on a.AssetType equals t.AssetTypeId into typ
            from t in typ.DefaultIfEmpty()

            where a.AssetId == assetId

            select new
            {
                a.Id,
                a.AssetId,
                a.AssetName,

                a.AssetCategory,
                AssetCategoryName = c.AssetCategoryName,

                a.AssetSubCategory,
                AssetSubCategoryName = sc.AssetSubCategoryName,

                a.AssetType,
                AssetTypeName = t.AssetTypeName,

                a.AssetDescription,
                a.Status,
                a.Location,
                a.CreatedDate
            }
        ).FirstOrDefaultAsync();

        if (asset == null)
            return NotFound("Asset not found");

        return Ok(asset);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Asset asset)
    {
        try
        {
            asset.Id = Guid.NewGuid();
            asset.RecStartDate = DateTime.UtcNow;
            asset.Status ??= "Active";
            asset.CreatedDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(asset.AssetId))
            {
                asset.AssetId = "AST-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            }

            var exists = await _context.Assets
                .AnyAsync(x => x.AssetId == asset.AssetId);

            if (exists)
            {
                return BadRequest("AssetId already exists");
            }

            await _context.Assets.AddAsync(asset);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Asset created successfully",
                data = asset
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error while creating asset",
                error = ex.Message
            });
        }
    }

    [Authorize]
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Asset updatedAsset)
    {
        try
        {
            var asset = await _context.Assets.FindAsync(updatedAsset.Id);

            if (asset == null)
                return NotFound(new { message = "Asset not found" });

            asset.AssetId = updatedAsset.AssetId;
            asset.AssetName = updatedAsset.AssetName;
            asset.AssetCategory = updatedAsset.AssetCategory;
            asset.AssetSubCategory = updatedAsset.AssetSubCategory;
            asset.AssetType = updatedAsset.AssetType;
            asset.AssetDescription = updatedAsset.AssetDescription;
            asset.Status = updatedAsset.Status;
            asset.Location = updatedAsset.Location;
            asset.ModelNumber = updatedAsset.ModelNumber;
            asset.Manufacturer = updatedAsset.Manufacturer;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Asset updated successfully",
                data = asset
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error while updating asset",
                error = ex.Message
            });
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var asset = await _context.Assets
                .FirstOrDefaultAsync(x => x.Id == id);

            if (asset == null)
                return NotFound(new { message = "Asset not found" });

            if (asset.RecEndDate != null)
                return BadRequest(new { message = "Asset already deleted" });

            asset.RecEndDate = DateTime.UtcNow;

            _context.Assets.Update(asset);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Asset deleted successfully",
                id = asset.Id
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error while deleting asset",
                error = ex.Message
            });
        }
    }

    [Authorize]
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.AssetCategories
            .Where(x => x.RecEndDate == null)
            .Select(x => new
            {
                x.AssetCategoryId,
                x.AssetCategoryName
            })
            .ToListAsync();

        return Ok(categories);
    }

    [Authorize]
    [HttpGet("subcategories")]
    public async Task<IActionResult> GetSubCategories(string categoryId)
    {
        if (string.IsNullOrEmpty(categoryId))
            return BadRequest("CategoryId is required");

        var subCategories = await _context.AssetSubCategories
            .Where(x => x.AssetCategoryId == categoryId && x.RecEndDate == null)
            .Select(x => new
            {
                x.AssetSubCategoryId,
                x.AssetSubCategoryName,
                x.MaintainanceInterval
            })
            .ToListAsync();

        return Ok(subCategories);
    }

    [Authorize]
    [HttpGet("validate/{assetCode}")]
    public async Task<IActionResult> ValidateAsset(string assetCode)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.AssetId == assetCode && a.Status=="Active");

        if (asset == null) return NotFound("Asset not found or inactive.");

        return Ok(new
        {
            asset.Id,
            asset.AssetName,
            asset.AssetCategory
        });
    }

    [Authorize]
    [HttpGet("assetTypeList")]
    public async Task<IActionResult> GetAssetTypeList()
    {
        var data = await _context.AssetTypes
            .Where(x => x.RecEndDate == null)
            .Select(x => new
            {
                x.Id,
                x.AssetTypeId,
                x.AssetTypeName
            })
            .OrderBy(x => x.AssetTypeName)
            .ToListAsync();

        return Ok(data);
    }

    [HttpPost("export-pdf")]
    public async Task<IActionResult> ExportAssetsToPdf([FromBody] AssetFilterDto filter)
    {
        try
        {
            var query = from a in _context.Assets

                        join c in _context.AssetCategories
                            on a.AssetCategory equals c.AssetCategoryId into cat
                        from c in cat.DefaultIfEmpty()

                        join s in _context.AssetSubCategories
                            on a.AssetSubCategory equals s.AssetSubCategoryId into sub
                        from s in sub.DefaultIfEmpty()

                        join t in _context.AssetTypes
                            on a.AssetType equals t.AssetTypeId into typ
                        from t in typ.DefaultIfEmpty()

                        where a.RecEndDate == null
                        select new
                        {
                            a.AssetName,

                            a.AssetCategory, 
                            AssetCategoryName = c != null ? c.AssetCategoryName : null,

                            a.AssetSubCategory, 
                            AssetSubCategoryName = s != null ? s.AssetSubCategoryName : null,

                            a.AssetType, 
                            AssetTypeName = t != null ? t.AssetTypeName : null,

                            a.AssetDescription
                        };


            if (!string.IsNullOrEmpty(filter.AssetName))
                query = query.Where(x => x.AssetName.Contains(filter.AssetName));

            if (!string.IsNullOrEmpty(filter.AssetCategoryId))
            {
                var categoryId = filter.AssetCategoryId.Trim().ToLower();
                query = query.Where(x => x.AssetCategory != null &&
                                         x.AssetCategory.ToLower() == categoryId);
            }

            if (!string.IsNullOrEmpty(filter.AssetSubCategoryId))
            {
                var subCategoryId = filter.AssetSubCategoryId.Trim().ToLower();
                query = query.Where(x => x.AssetSubCategory != null &&
                                         x.AssetSubCategory.ToLower() == subCategoryId);
            }

            if (!string.IsNullOrEmpty(filter.AssetTypeId))
            {
                var assetTypeId = filter.AssetTypeId.Trim().ToLower();
                query = query.Where(x => x.AssetType != null &&
                                         x.AssetType.ToLower() == assetTypeId);
            }

            var data = await query.Select(x => new AssetExportDto
            {
                AssetName = x.AssetName,
                AssetCategoryName = x.AssetCategoryName,
                AssetSubCategoryName = x.AssetSubCategoryName,
                AssetDescription = x.AssetDescription,
                AssetTypeName = x.AssetTypeName
            }).ToListAsync();

            if (data.Count == 0)
                return BadRequest("No data available");


            var headers = new List<string>
            {
                "Asset Name",
                "Category",
                "Subcategory",
                "Description",
                "Asset Type"
            };

            var mappedData = data.Select(x => new Dictionary<string, string>
            {
                ["Asset Name"] = x.AssetName ?? "-",
                ["Category"] = x.AssetCategoryName ?? "-",
                ["Subcategory"] = x.AssetSubCategoryName ?? "-",
                ["Description"] = x.AssetDescription ?? "-",
                ["Asset Type"] = x.AssetTypeName ?? "-"
            }).ToList();

            var pdfBytes = _pdfService.GeneratePdf(mappedData, headers);

            return File(pdfBytes, "application/pdf", "Asset_List.pdf");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.ToString()); 
        }
    }


    public class AssetFilterDto
    {
        public string? AssetName { get; set; }
        public string? AssetCategoryId { get; set; }
        public string? AssetSubCategoryId { get; set; }
        public string? AssetTypeId { get; set; }
    }

    public class AssetExportDto
    {
        public string? AssetName { get; set; }
        public string? AssetCategoryName { get; set; }
        public string? AssetSubCategoryName { get; set; }
        public string? AssetDescription { get; set; }
        public string? AssetTypeName { get; set; }
    }

}