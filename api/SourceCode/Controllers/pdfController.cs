using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SourceCode.Helper;
using System.Text.Json;

namespace SourceCode.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PdfController : ControllerBase
    {
        [Authorize]
        [HttpPost("generate")]
        public async Task<IActionResult> GeneratePdf(PdfRequest request)
        {
            if (request == null || request.data == null || request.filename == null || request.Columnwidths == null || request.heders == null)
            {
                return BadRequest("Invalid request data.");
            }
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error generating PDF: {ex.Message}");
            }
        }

 
     

    }

    public class PdfRequest
    {
        public List<Dictionary<string, object>> data { get; set; }
        public string filename { get; set; }
        public float[] Columnwidths { get; set; }
        public List<string> heders { get; set; }
    }
    public class ProjectPdfRequest
    {
        public List<Dictionary<string, object>> data { get; set; }
        public string filename { get; set; }
        public float[] Columnwidths { get; set; }
        public List<string> heders { get; set; }
        public string CurrentRevision { get; set; }  
        public string CompareRevision { get; set; }  
    }

   
   
   

}


