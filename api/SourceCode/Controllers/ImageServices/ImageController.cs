using CsvHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using SourceCode.Data;
using SourceCode.Models.Authentication;
using SourceCode.Models.HardwareSet;
using SourceCode.Models.Project;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace SourceCode.Controllers.ImageServices
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : Controller
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        public ImageController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [Authorize]
        [HttpPost("SaveImageData")]
        public async Task<IActionResult> SaveImageData([FromForm] string data, IFormFile? file = null)
        {
            if (string.IsNullOrEmpty(data))
            {
                return BadRequest();
            }
            byte[] ImageData = { };
            if (file != null)
            {
                IFormFile image = Request.Form.Files[0];
                using (var memoryStream = new MemoryStream())
                {
                    await image.CopyToAsync(memoryStream);
                    ImageData = memoryStream.ToArray();
                }
            }
            if (data.StartsWith('I') || data.StartsWith('E') || data.StartsWith('U'))
            {
                var userdata = await _context.Users.Where(s => s.UserId == data && s.RecEndDate == null).FirstAsync();
                if (userdata == null)
                {
                    return NotFound();
                }
                if (userdata.UserPhoto != ImageData && ImageData.Length > 0)
                {
                    userdata.UserPhoto = ImageData;
                }
                else
                {
                    var pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                    var fileName = "UserLogo.png";
                    var file1 = Path.Combine(pathToFile, fileName);
                    var filePath = Path.Combine(file1);
                    var provider = new FileExtensionContentTypeProvider();
                    if (!provider.TryGetContentType(filePath, out var contentType))
                    {
                        contentType = "application/octet-stream";
                    }
                    userdata.UserPhoto = await System.IO.File.ReadAllBytesAsync(filePath);
                }
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception Ex)
                {
                    Console.WriteLine("SaveImageDataForUser" + Ex.Message);
                }
            }
            else
            {
                return NotFound();
            }
            return Ok(new
            {
                StatusCode = 200,
                Mesasage = "Image Updated"
            });
        }

        [Authorize]
        [HttpPost("SaveProjectImage")]
        public IActionResult SaveProjectImage([FromForm] string data, [FromForm] int CurrentIndex, [FromForm] int TotalCount, IFormFile? file = null)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return BadRequest();
                }
                byte[] imageData = { };
                if (file != null)
                {
                    IFormFile image = Request.Form.Files[0];
                    using (var memoryStream = new MemoryStream())
                    {
                        image.CopyTo(memoryStream);
                        imageData = memoryStream.ToArray();
                    }
                }
                string path = Path.Combine(@"C:\ArchinetData", "Files");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                path = Path.Combine(path, "ProjectImages");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                path = Path.Combine(path, data.ToString() + ".jpg");
                if (System.IO.File.Exists(path))
                {
                    if (CurrentIndex == 0)
                    {
                        System.IO.File.Delete(path);
                    }
                }
                using (var stream = new FileStream(path, FileMode.Append))
                {
                    stream.Write(imageData, 0, imageData.Length);
                }
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Project Image saved successfully"
                });
            }
            catch (Exception Ex)
            {
                LogWriteController.SendErrorToText("SaveProjectImage", Ex.Message);
                return BadRequest(Ex.Message);
            }
        }


    
        [HttpGet]
        [Route("GetSilverShoreLogo")]
        public async Task<IActionResult> GetSilverShoreLogo()
        {
            var image = await _context.SettingsMasters.Where(i => i.RecEndDate == null).FirstAsync();
            if (image == null)
            {
                return NotFound(new { Message = "Unknown error occured" });
            }
            if (image.SilverShore_Logo_Path == null)
            {
                return BadRequest(new { Message = "Image not present" });
            }
            if (image.SilverShore_Logo_Path != null)
            {
                try
                {
                    var SourcePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData");
                    var pathToFile = Path.Combine(SourcePath, image.SilverShore_Logo_Path);
                    var provider = new FileExtensionContentTypeProvider();
                    if (!provider.TryGetContentType(pathToFile, out var contentType))
                    {
                        contentType = "application/octet-stream";
                    }
                    var imageData = await System.IO.File.ReadAllBytesAsync(pathToFile);
                    var stream = new MemoryStream(imageData);
                    return new FileStreamResult(stream, "image/png"); 
                }
                catch (Exception e)
                {
                    LogWriteController.SendErrorToText("GetSilverShoreLogo", e.Message);
                    return BadRequest(new { Message = e.Message });
                }
            }
            return NotFound();
        }

       
        [HttpGet]
        [Route("GetImage/{FileName}")]
        public async Task<IActionResult> GetSilverShoreLogo(string FileName)
        {

            try
            {
                var SourcePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData");
                var pathToFile = Path.Combine(SourcePath, FileName);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(pathToFile, out var contentType))
                {
                    contentType = "application/octet-stream";
                }
                var imageData = await System.IO.File.ReadAllBytesAsync(pathToFile);
                var stream = new MemoryStream(imageData);
                return new FileStreamResult(stream, "image/png"); 
            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("GetSilverShoreLogo", e.Message);
                return BadRequest(new { Message = e.Message });
            }

            return NotFound();
        }

        //[Authorize]
        [HttpGet]
        [Route("GetFloorPlanImage/{FileName}")]
        public async Task<IActionResult> GetFloorPlanImage(string FileName)
        {
            try
            {
                var SourcePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                var pathToFile = Path.Combine(SourcePath, FileName);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(pathToFile, out var contentType))
                {
                    contentType = "application/octet-stream";
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(pathToFile);
                var stream = new MemoryStream(fileBytes);

                Response.Headers.Add("Content-Disposition", "inline; filename=" + FileName);
                Response.ContentType = contentType;

                return File(stream, contentType);
            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("GetSilverShoreLogo", e.Message);
                return BadRequest(new { Message = e.Message });
            }

            return NotFound();
        }

       

        [Authorize]
        [HttpPost("GetAllProductImageCount")]
        public async Task<IActionResult> GetAllProductImageCount()
        {
            int TotalImageCount = 0;

            string rootFolderPath = @"C:\ArchinetData\Products1";
            var pngdata = Directory.GetFiles(rootFolderPath, "*.png", SearchOption.AllDirectories).ToList();
            var jpgdata = Directory.GetFiles(rootFolderPath, "*.jpg", SearchOption.AllDirectories).ToList();
            var jpegdata = Directory.GetFiles(rootFolderPath, "*.jpeg", SearchOption.AllDirectories).ToList();
            List<string> totalImages = new List<string>();
            totalImages.AddRange(pngdata);
            totalImages.AddRange(jpgdata);
            totalImages.AddRange(jpegdata);


            var data = totalImages.Select(d => new
            {
                path = Path.GetDirectoryName(d),
                fileName = Path.GetFileName(d),
            }).ToList();

           

            string filePath = Path.Combine(@"C://ArchinetData", "ProductData.csv");
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(data);
            }
            return Ok(new
            {
                PNGImageCount = pngdata.Count(),
                PNGProductCount = pngdata,
                JPGImageCount = jpgdata.Count(),
                JPGProductCount = jpgdata,
                JPEGImageCount = jpegdata.Count(),
                JPEGProductCount = jpegdata,
                data1 = data
            });
        }

  
        [HttpGet]
        [Route("GetLoginPageImage/{FileName}")]
        public async Task<IActionResult> GetLoginPageImage(string FileName)
        {
            try
            {
                var SourcePath = Path.Combine("C:\\ArchinetData", "Files", "LoginImages");
                var pathToFile = Path.Combine(SourcePath, FileName);
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(pathToFile, out var contentType))
                {
                    contentType = "application/octet-stream";
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(pathToFile);
                var stream = new MemoryStream(fileBytes);

                Response.Headers.Add("Content-Disposition", "inline; filename=" + FileName);
                Response.ContentType = contentType;
                Response.Headers.Append("Cache-Control", "public, max-age=31536000");

                string eTag = Convert.ToBase64String(MD5.Create().ComputeHash(fileBytes));
                Response.Headers.Append("ETag", eTag);

                if (Request.Headers["If-None-Match"] == eTag)
                {
                    return StatusCode(304); 
                }

                return File(stream, contentType);
            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("GetLoginPageImage", e.Message);
                return BadRequest(new { Message = e.Message });
            }

        }

        [HttpGet]
        [Route("GetLoginPageImageDetails")]
        public async Task<IActionResult> GetLoginPageImageDetails()
        {
            try
            {
                var ls = _context.LoginImages.ToList().OrderByDescending(x => x.Id);
                return Ok(ls);
            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("GetLoginPageImageDetails", e.Message);
                return BadRequest(new { Message = e.Message });
            }

        }

        [Authorize]
        [HttpPost("SaveLoginPageImages")]
        public async Task<IActionResult> SaveLoginPageImages([FromForm] string name, [FromForm] string id, [FromForm] string address, IFormFile? file)
        {
            try
            {
                var images = _context.LoginImages.Where(x => x.Id == new Guid(id)).FirstOrDefault();

                if (file != null)
                {
                    var pathToFile = Path.Combine("C:\\ArchinetData", "Files", "LoginImages");
                    var fileName = file?.FileName;
                    var file1 = Path.Combine(pathToFile, fileName);
                    var filePath = Path.Combine(file1);
                    var provider = new FileExtensionContentTypeProvider();
                    if (!provider.TryGetContentType(filePath, out var contentType))
                    {
                        contentType = "application/octet-stream";
                    }
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }
                }
                images.Name = name;
                images.Address = address;
                _context.SaveChanges();


                return Ok();
            }
            catch (Exception e)
            {
                LogWriteController.SendErrorToText("SaveLoginPageImages", e.Message);
                return BadRequest();
            }
        }


       

        public class ProductData
        {
            public string ProductId { get; set; }
            public string ProductName { get; set; }
            public string ImagePresent { get; set; }
        }

        public class ImageModel
        {
            public IFormFile file { get; set; }
            public string Id { get; set; }
        }

        public class CsvModel
        {
            public string ProductId { get; set; }
            public string ProductName { get; set; }
            public string ProductCode { get; set; }
            public string Price { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
        }

        public class SuccessModel
        {
            public int SuccessCount { get; set; }
            public int FailureCount { get; set; }
        }

        public class CsvModel1
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public string CategorySequence { get; set; }
            public string PriceInAED { get; set; }
            public bool? IsSuccess { get; set; } = false;

        }
    }
}
