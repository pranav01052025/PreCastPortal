using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SourceCode.Controllers.SearchServices;
using SourceCode.Data;
using SourceCode.Models;
using SourceCode.Models.Authentication;
using SourceCode.Models.ContactHub;
using SourceCode.Models.Project;
using System.Linq;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SourceCode.Controllers.CompanyServices
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly SilverShoreDBContext _context;
        private readonly IConfiguration _config;
        private List<CompanyDetails> objCompanyDetails;
        public CompanyController(SilverShoreDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        private static string headerImg1 = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData", "new_ss_logo.jpg");
        private static string headerImg2 = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData", "archinet_header_logo.png");
        private static string headerImg3 = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData", "EL_logo.png");
        private static string watermarkImagePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets//CompanyData", "Eurolever.png");
        

        //[HttpPost("ContactHubGeneratePdf")]
        //public async Task<IActionResult> ContactHubGeneratePdf(GeneratePdfRequest request)
        //{
        //    try
        //    {
        //        var pdfBytes = await GenerateContactHubPdf(request.CompanyName, request.IndustryName, request.ContactName, request.Project, request.Country, request.City);

        //        using (var input = new MemoryStream(pdfBytes))
        //        {
        //            using (var output = new MemoryStream())
        //            {
        //                PdfReader reader = new PdfReader(input);
        //                PdfEncryptor.Encrypt(reader, output, true, null, null, PdfWriter.ALLOW_SCREENREADERS); //"Silvershore@1"

        //                var protectedPdfBytes = output.ToArray();
        //                return File(protectedPdfBytes, "application/pdf", "ContactHub.pdf");
        //            }
        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Error generating PDF: {ex.Message}");
        //    }
        //}

        //private async Task<byte[]> GenerateContactHubPdf(string CompanyName = "-", string IndustryName = "-", string ContactName = "-", string Project = "-", string Country = "-", string City = "-")
        //{
        //    string strCompany = "";
        //    try
        //    {
        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            List<Company> objCompany = await _context.Companies.Where(c => c.RecEndDate == null && c.IsActive == true).Distinct().ToListAsync();

        //            if (CompanyName != "-")
        //            {
        //                objCompany = objCompany.Where(c => c.CompanyName.ToLower().Contains(CompanyName.ToLower())).Distinct().ToList();
        //            }

        //            if (Country != "-")
        //            {
        //                objCompany = objCompany.Where(c => c.CountryID.ToLower().Contains(Country.ToLower())).Distinct().ToList();
        //            }

        //            if (City != "-")
        //            {
        //                objCompany = objCompany.Where(c => c.CityID.ToLower().Contains(City.ToLower())).Distinct().ToList();
        //            }

        //            if (IndustryName != "-")
        //            {
        //                //objCompany = (from c in objCompany
        //                //              join i in _context.Industry on c.IndustryID equals i.IndustryID
        //                //              where i.IndustryName.ToLower().Contains(IndustryName.ToLower()) && i.RecEndDate == null && i.IsActive == true
        //                //              select c).Distinct().ToList();
        //                objCompany = objCompany.Where(c => c.IndustryID.ToLower().Contains(IndustryName.ToLower())).Distinct().ToList();
        //            }


        //            if (ContactName != "-")
        //            {
        //                objCompany = (from c in objCompany
        //                              join cc in _context.CompanyContact on c.CompanyId equals cc.CompanyID
        //                              where cc.ContactName.ToLower().Contains(ContactName.ToLower()) && cc.RecEndDate == null
        //                              select c).Distinct().ToList();
        //            }

        //            if (Project != "-")
        //            {
        //                objCompany = (from c in objCompany
        //                              join p in _context.Projects on c.CompanyId equals p.CompanyId
        //                              where p.ProjectName.ToLower().Contains(Project.ToLower()) && p.RecEndDate == null && p.IsApproved == true
        //                              select c).Distinct().ToList();
        //            }
        //            objCompanyDetails = (from c in objCompany
        //                                 orderby c.CompanyName ascending

        //                                 select new CompanyDetails
        //                                 {
        //                                     CompanyID = c.CompanyId,
        //                                     IndustryID = c.IndustryID,
        //                                     CompanyName = c.CompanyName,
        //                                     Owner = c.Owner,
        //                                     Address = c.Address,
        //                                     CountryID = c.CountryID,
        //                                     CityID = c.CityID,
        //                                     LandlineNo1 = c.CCLandlineNo1 + ' ' + c.LandlineNo1,
        //                                     MobileNo1 = c.CCMobileNo1 + ' ' + c.MobileNo1,
        //                                     URL = c.URL,
        //                                     CompanyEmail = c.CompanyEmail,
        //                                 }).Distinct().ToList();

        //            Document objDoc = new Document(PageSize.A4, 25, 25, 30, 30);
        //            PdfWriter objPdfWriter = PdfWriter.GetInstance(objDoc, memoryStream);
        //            objPdfWriter.PageEvent = new PageEventHelper();
        //            BaseFont bFontRegular = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        //            BaseFont bFontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

        //            ContactsPage(objDoc, objPdfWriter, objCompanyDetails);
        //            objDoc.Close();
        //            objPdfWriter.Close();
        //            return memoryStream.ToArray();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        strCompany = strCompany + "";
        //        LogWriteController.SendErrorToText("GenerateContactHubPdf", ex.Message);
        //        return null;
        //    }
        //}

        [HttpGet("GetCompanyContactDetailsByCompanyID/{CompanyID}")]
        public async Task<List<CompanyContactDetails>> GetCompanyContactDetailsByCompanyID(string CompanyID)
        {
            var ProductData = new List<CompanyContactDetails>();
            if (string.IsNullOrWhiteSpace(CompanyID))
            {
                // return BadRequest("CompanyID is required.");
            }

            var objCompanyContactClass = (from companyContact in _context.CompanyContact
                                          where companyContact.CompanyID == CompanyID && companyContact.RecEndDate == null
                                          orderby companyContact.ContactName ascending

                                          select new CompanyContactDetails
                                          {
                                              CompanyContactID = companyContact.CompanyContactID,
                                              CompanyID = companyContact.CompanyID,
                                              JobTitleID = companyContact.JobTitleID,
                                              ContactName = companyContact.ContactName,
                                              Address = companyContact.Address,
                                              CountryID = companyContact.CountryID,
                                              CountryCode = companyContact.CCLandlineNo1,
                                              CityID = companyContact.CityID,
                                              ZipCode = companyContact.ZipCode,
                                              CCLandlineNo1 = companyContact.CCLandlineNo1,
                                              LandlineNo1 = companyContact.LandlineNo1,
                                              CCLandlineNo2 = companyContact.CCLandlineNo2,
                                              LandlineNo2 = companyContact.LandlineNo2,
                                              CCMobileNo1 = companyContact.CCMobileNo1,
                                              MobileNo1 = companyContact.MobileNo1,
                                              CCMobileNo2 = companyContact.CCMobileNo2,
                                              MobileNo2 = companyContact.MobileNo2,
                                              EmailID = companyContact.EmailID.Trim(),
                                              IsActive = companyContact.IsActive,

                                          }).Distinct().ToList();

            if (objCompanyContactClass != null)
            {
                foreach (var item in objCompanyContactClass)
                {
                    ProductData.Add(item);
                }

                // return Ok(ProductData);
            }
            else
            {
                //return StatusCode(StatusCodes.Status404NotFound, "Company Contact not found.");
            }

            return ProductData;
        }

        //private void ContactsPage(Document document, PdfWriter writer, List<CompanyDetails> objCompanyDetails)
        //{
        //    try
        //    {
        //        document.Open();
        //        PdfContentByte cb = writer.DirectContent;

        //        float yaxis = 700;
        //        float lineHeight = 10;
        //        float columnWidth = 100;
        //        float footerMargin = 60;
        //        float pageHeight = document.PageSize.Height;

        //        BaseFont bFontRegular = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        //        BaseFont bFontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

        //        if (objCompanyDetails == null || objCompanyDetails.Count == 0) return;

        //        foreach (var companyDetail in objCompanyDetails)
        //        {

        //            if (yaxis < footerMargin)
        //            {
        //                document.NewPage();
        //                yaxis = pageHeight - 150;
        //            }


        //            float companyNameX = 105;
        //            float companyNameWidth = 260;
        //            float industryNameX = 445;
        //            float industryNameWidth = 200;

        //            var companyNameLines = WrapText(cb, companyDetail.CompanyName ?? "", bFontRegular, 8, companyNameWidth);
        //            var industryNameLines = WrapText(cb, companyDetail.IndustryID ?? "", bFontRegular, 8, industryNameWidth);

        //            int maxLinesForCompanyAndIndustry = Math.Max(companyNameLines.Count, industryNameLines.Count);

        //            cb.BeginText();
        //            cb.SetColorFill(BaseColor.BLACK);
        //            cb.SetFontAndSize(bFontBold, 8);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Company Name:", 32, yaxis, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Industry Name:", 370, yaxis, 0);
        //            cb.EndText();


        //            for (int i = 0; i < maxLinesForCompanyAndIndustry; i++)
        //            {

        //                if (yaxis < footerMargin)
        //                {
        //                    document.NewPage();
        //                    yaxis = pageHeight - 150;
        //                }

        //                cb.BeginText();
        //                cb.SetColorFill(BaseColor.BLACK);
        //                cb.SetFontAndSize(bFontRegular, 8);

        //                if (i < companyNameLines.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, companyNameLines[i], companyNameX, yaxis, 0);

        //                if (i < industryNameLines.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, industryNameLines[i], industryNameX, yaxis, 0);

        //                cb.EndText();
        //                yaxis -= lineHeight;
        //            }


        //            yaxis -= 3;

        //            if (yaxis < footerMargin)
        //            {
        //                document.NewPage();
        //                yaxis = pageHeight - 150;
        //            }

        //            float companyEmailX = 105;
        //            float companyEmailWidth = 240;
        //            float mobileNumberXdata = 445;
        //            float mobileNumberWidthdata = 200;




        //            var companyEmailLines = WrapText(cb, companyDetail.CompanyEmail ?? " ", bFontRegular, 8, companyNameWidth);
        //            var mobileNumberLinesdata = WrapText(cb, companyDetail.MobileNo1 ?? " ", bFontRegular, 8, industryNameWidth);

        //            int maxLinesForEmailAndMobileNumber = Math.Max(companyEmailLines.Count, mobileNumberLinesdata.Count);

        //            cb.BeginText();
        //            cb.SetColorFill(BaseColor.BLACK);
        //            cb.SetFontAndSize(bFontBold, 8);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Company Email:", 32, yaxis, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Mobile Number:", 370, yaxis, 0);
        //            cb.EndText();

        //            if (companyEmailLines.Count == 0 && mobileNumberLinesdata.Count == 0)
        //            {

        //                yaxis -= lineHeight;
        //            }

        //            for (int i = 0; i < maxLinesForEmailAndMobileNumber; i++)
        //            {
        //                if (yaxis < footerMargin)
        //                {
        //                    document.NewPage();
        //                    yaxis = pageHeight - 150;
        //                }

        //                cb.BeginText();
        //                cb.SetColorFill(BaseColor.BLACK);
        //                cb.SetFontAndSize(bFontRegular, 8);

        //                if (i < companyEmailLines.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, companyEmailLines[i], companyEmailX, yaxis, 0);

        //                if (i < mobileNumberLinesdata.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, mobileNumberLinesdata[i], mobileNumberXdata, yaxis, 0);

        //                cb.EndText();
        //                yaxis -= lineHeight;
        //            }

        //            yaxis -= 3;

        //            if (yaxis < footerMargin)
        //            {
        //                document.NewPage();
        //                yaxis = pageHeight - 150;
        //            }

        //            float ownerNameX = 105;
        //            float ownerNameWidth = 240;
        //            float countryXdata = 445;
        //            float countryWidthdata = 200;

        //            var ownerNameLines = WrapText(cb, companyDetail.Owner ?? "", bFontRegular, 8, ownerNameWidth);
        //            var countryLinesdata = WrapText(cb, companyDetail.CountryID ?? "", bFontRegular, 8, countryWidthdata);

        //            int maxLinesForOwnerAndCountry = Math.Max(ownerNameLines.Count, countryLinesdata.Count);

        //            cb.BeginText();
        //            cb.SetColorFill(BaseColor.BLACK);
        //            cb.SetFontAndSize(bFontBold, 8);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Owner Name:", 32, yaxis, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Country:", 370, yaxis, 0);
        //            cb.EndText();

        //            for (int i = 0; i < maxLinesForOwnerAndCountry; i++)
        //            {
        //                if (yaxis < footerMargin)
        //                {
        //                    document.NewPage();
        //                    yaxis = pageHeight - 150;
        //                }

        //                cb.BeginText();
        //                cb.SetColorFill(BaseColor.BLACK);
        //                cb.SetFontAndSize(bFontRegular, 8);

        //                if (i < ownerNameLines.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, ownerNameLines[i], ownerNameX, yaxis, 0);

        //                if (i < countryLinesdata.Count)
        //                    cb.ShowTextAligned(Element.ALIGN_LEFT, countryLinesdata[i], countryXdata, yaxis, 0);

        //                cb.EndText();
        //                yaxis -= lineHeight;
        //            }

        //            yaxis -= 15;



        //            if (yaxis < footerMargin)
        //            {
        //                document.NewPage();
        //                yaxis = pageHeight - 150;
        //            }

        //            float contactNameX = 45;
        //            float contactNameWidth = 130;

        //            float jobTitleX = contactNameX + contactNameWidth + 5;
        //            float jobTitleWidth = 70;

        //            float phoneNumberX = jobTitleX + jobTitleWidth + 5;
        //            float phoneNumberWidth = 80;

        //            float mobileX = phoneNumberX + phoneNumberWidth + 10;
        //            float mobileWidth = 80;

        //            float emailX = mobileX + mobileWidth + 10;
        //            float emailWidth = 150;


        //            cb.SetColorFill(BaseColor.LIGHT_GRAY);
        //            cb.Rectangle(30, yaxis, 535, 15);
        //            cb.Fill();

        //            cb.SetColorFill(BaseColor.BLACK);
        //            cb.BeginText();
        //            cb.SetFontAndSize(bFontBold, 8);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Contact Name", contactNameX, yaxis + 5, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Job Title", jobTitleX + 2, yaxis + 5, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Phone Number", phoneNumberX + 1, yaxis + 5, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Mobile", mobileX + 1, yaxis + 5, 0);
        //            cb.ShowTextAligned(Element.ALIGN_LEFT, "Email", emailX + 15, yaxis + 5, 0);
        //            cb.EndText();

        //            yaxis -= 15;


        //            var contactDetails = GetCompanyContactDetailsByCompanyID(companyDetail.CompanyID).Result;
        //            foreach (var contact in contactDetails)
        //            {

        //                if (yaxis < footerMargin)
        //                {
        //                    document.NewPage();
        //                    yaxis = pageHeight - 150;
        //                }


        //                var contactNameLines = WrapText(cb, contact.ContactName ?? "", bFontRegular, 8, contactNameWidth);
        //                var jobTitleLines = WrapText(cb, contact.JobTitleID ?? "", bFontRegular, 8, jobTitleWidth);


        //                string phoneNumber = companyDetail.LandlineNo1 ?? "";
        //                string countryCodePhoneNumber = companyDetail.CCLandlineNo1 ?? "";


        //                if (!string.IsNullOrEmpty(countryCodePhoneNumber))
        //                {
        //                    phoneNumber = countryCodePhoneNumber + " " + phoneNumber;
        //                }
        //                var phoneNumberLines = WrapText(cb, phoneNumber ?? "", bFontRegular, 8, phoneNumberWidth);

        //                string mobileNumber = contact.MobileNo1 ?? "";
        //                string countryCode = contact.CCMobileNo1 ?? "";


        //                if (!string.IsNullOrEmpty(countryCode))
        //                {
        //                    mobileNumber = countryCode + " " + mobileNumber;
        //                }

        //                var mobileLines = WrapText(cb, mobileNumber, bFontRegular, 8, mobileWidth);
        //                var emailLines = WrapText(cb, contact.EmailID ?? "", bFontRegular, 8, emailWidth);

        //                int maxLines = Math.Max(contactNameLines.Count,
        //                                Math.Max(jobTitleLines.Count,
        //                                Math.Max(phoneNumberLines.Count,
        //                                Math.Max(mobileLines.Count, emailLines.Count))));

        //                for (int i = 0; i < maxLines; i++)
        //                {
        //                    cb.BeginText();
        //                    cb.SetColorFill(BaseColor.BLACK);
        //                    cb.SetFontAndSize(bFontRegular, 8);

        //                    if (i < contactNameLines.Count)
        //                        cb.ShowTextAligned(Element.ALIGN_LEFT, contactNameLines[i], contactNameX, yaxis, 0);
        //                    if (i < jobTitleLines.Count)
        //                        cb.ShowTextAligned(Element.ALIGN_LEFT, jobTitleLines[i], jobTitleX, yaxis, 0);
        //                    if (i < phoneNumberLines.Count)
        //                        cb.ShowTextAligned(Element.ALIGN_LEFT, phoneNumberLines[i], phoneNumberX, yaxis, 0);
        //                    if (i < mobileLines.Count)
        //                        cb.ShowTextAligned(Element.ALIGN_LEFT, mobileLines[i], mobileX, yaxis, 0);
        //                    if (i < emailLines.Count)
        //                        cb.ShowTextAligned(Element.ALIGN_LEFT, emailLines[i], emailX, yaxis, 0);

        //                    cb.EndText();
        //                    yaxis -= lineHeight;
        //                }


        //                cb.SetColorFill(BaseColor.LIGHT_GRAY);
        //                cb.Rectangle(30, yaxis + 5, 535, 0.5f);
        //                cb.Fill();

        //                yaxis -= 5;
        //            }
        //            yaxis -= 35;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriteController.SendErrorToText("CreateQuotation ContactsPage", ex.Message);
        //    }
        //}

        private void ContactsPage(Document document, PdfWriter writer, List<CompanyDetails> objCompanyDetails)
        {
            try
            {
                document.Open();
                PdfContentByte cb = writer.DirectContent;

                float yaxis = 700;
                float lineHeight = 10;
                float columnWidth = 100;
                float footerMargin = 60;
                float pageHeight = document.PageSize.Height;

                BaseFont bFontRegular = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                BaseFont bFontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

                if (objCompanyDetails == null || objCompanyDetails.Count == 0) return;

                foreach (var companyDetail in objCompanyDetails)
                {

                    if (yaxis < footerMargin)
                    {
                        document.NewPage();
                        yaxis = pageHeight - 150;
                    }


                    float companyNameX = 105;
                    float companyNameWidth = 260;
                    float industryNameX = 445;
                    float industryNameWidth = 200;

                    var companyNameLines = WrapText(cb, companyDetail.CompanyName ?? "", bFontRegular, 8, companyNameWidth);
                    var industryNameLines = WrapText(cb, companyDetail.IndustryID ?? "", bFontRegular, 8, industryNameWidth);

                    int maxLinesForCompanyAndIndustry = Math.Max(companyNameLines.Count, industryNameLines.Count);

                    cb.BeginText();
                    cb.SetColorFill(BaseColor.BLACK);
                    cb.SetFontAndSize(bFontBold, 8);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Company Name:", 32, yaxis, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Industry Name:", 370, yaxis, 0);
                    cb.EndText();


                    for (int i = 0; i < maxLinesForCompanyAndIndustry; i++)
                    {

                        if (yaxis < footerMargin)
                        {
                            document.NewPage();
                            yaxis = pageHeight - 150;
                        }

                        cb.BeginText();
                        cb.SetColorFill(BaseColor.BLACK);
                        cb.SetFontAndSize(bFontRegular, 8);

                        if (i < companyNameLines.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, companyNameLines[i], companyNameX, yaxis, 0);

                        if (i < industryNameLines.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, industryNameLines[i], industryNameX, yaxis, 0);

                        cb.EndText();
                        yaxis -= lineHeight;
                    }


                    yaxis -= 3;

                    if (yaxis < footerMargin)
                    {
                        document.NewPage();
                        yaxis = pageHeight - 150;
                    }

                    float companyEmailX = 105;
                    float companyEmailWidth = 240;
                    float mobileNumberXdata = 445;
                    float mobileNumberWidthdata = 200;




                    var companyEmailLines = WrapText(cb, companyDetail.CompanyEmail ?? " ", bFontRegular, 8, companyNameWidth);
                    var mobileNumberLinesdata = WrapText(cb, companyDetail.LandlineNo1 ?? " ", bFontRegular, 8, industryNameWidth);

                    int maxLinesForEmailAndMobileNumber = Math.Max(companyEmailLines.Count, mobileNumberLinesdata.Count);

                    cb.BeginText();
                    cb.SetColorFill(BaseColor.BLACK);
                    cb.SetFontAndSize(bFontBold, 8);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Company Email:", 32, yaxis, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Phone Number:", 370, yaxis, 0);
                    cb.EndText();

                    if (companyEmailLines.Count == 0 && mobileNumberLinesdata.Count == 0)
                    {

                        yaxis -= lineHeight;
                    }

                    for (int i = 0; i < maxLinesForEmailAndMobileNumber; i++)
                    {
                        if (yaxis < footerMargin)
                        {
                            document.NewPage();
                            yaxis = pageHeight - 150;
                        }

                        cb.BeginText();
                        cb.SetColorFill(BaseColor.BLACK);
                        cb.SetFontAndSize(bFontRegular, 8);

                        if (i < companyEmailLines.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, companyEmailLines[i], companyEmailX, yaxis, 0);

                        if (i < mobileNumberLinesdata.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, mobileNumberLinesdata[i], mobileNumberXdata, yaxis, 0);

                        cb.EndText();
                        yaxis -= lineHeight;
                    }

                    yaxis -= 3;

                    if (yaxis < footerMargin)
                    {
                        document.NewPage();
                        yaxis = pageHeight - 150;
                    }

                    float ownerNameX = 105;
                    float ownerNameWidth = 240;
                    float countryXdata = 445;
                    float countryWidthdata = 200;

                    var ownerNameLines = WrapText(cb, companyDetail.Owner ?? "", bFontRegular, 8, ownerNameWidth);
                    var countryLinesdata = WrapText(cb, companyDetail.CountryID ?? "", bFontRegular, 8, countryWidthdata);

                    int maxLinesForOwnerAndCountry = Math.Max(ownerNameLines.Count, countryLinesdata.Count);

                    cb.BeginText();
                    cb.SetColorFill(BaseColor.BLACK);
                    cb.SetFontAndSize(bFontBold, 8);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Owner Name:", 32, yaxis, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Country:", 370, yaxis, 0);
                    cb.EndText();

                    if (ownerNameLines.Count == 0 && countryLinesdata.Count == 0)
                    {
                        yaxis -= lineHeight;
                    }

                    for (int i = 0; i < maxLinesForOwnerAndCountry; i++)
                    {
                        if (yaxis < footerMargin)
                        {
                            document.NewPage();
                            yaxis = pageHeight - 150;
                        }

                        cb.BeginText();
                        cb.SetColorFill(BaseColor.BLACK);
                        cb.SetFontAndSize(bFontRegular, 8);

                        if (i < ownerNameLines.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, ownerNameLines[i], ownerNameX, yaxis, 0);

                        if (i < countryLinesdata.Count)
                            cb.ShowTextAligned(Element.ALIGN_LEFT, countryLinesdata[i], countryXdata, yaxis, 0);

                        cb.EndText();
                        yaxis -= lineHeight;
                    }

                    yaxis -= 15;



                    if (yaxis < footerMargin)
                    {
                        document.NewPage();
                        yaxis = pageHeight - 150;
                    }

                    float contactNameX = 45;
                    float contactNameWidth = 130;

                    float jobTitleX = contactNameX + contactNameWidth + 5;
                    float jobTitleWidth = 70;

                    float phoneNumberX = jobTitleX + jobTitleWidth + 5;
                    float phoneNumberWidth = 80;

                    float mobileX = phoneNumberX + phoneNumberWidth + 10;
                    float mobileWidth = 80;

                    float emailX = mobileX + mobileWidth + 10;
                    float emailWidth = 150;


                    cb.SetColorFill(BaseColor.LIGHT_GRAY);
                    cb.Rectangle(30, yaxis, 535, 15);
                    cb.Fill();

                    cb.SetColorFill(BaseColor.BLACK);
                    cb.BeginText();
                    cb.SetFontAndSize(bFontBold, 8);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Contact Name", contactNameX, yaxis + 5, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Job Title", jobTitleX + 2, yaxis + 5, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Phone Number", phoneNumberX + 1, yaxis + 5, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Mobile", mobileX + 1, yaxis + 5, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Email", emailX + 15, yaxis + 5, 0);
                    cb.EndText();

                    yaxis -= 15;


                    var contactDetails = GetCompanyContactDetailsByCompanyID(companyDetail.CompanyID).Result;
                    foreach (var contact in contactDetails)
                    {

                        if (yaxis < footerMargin)
                        {
                            document.NewPage();
                            yaxis = pageHeight - 150;
                        }


                        var contactNameLines = WrapText(cb, contact.ContactName ?? "", bFontRegular, 8, contactNameWidth);
                        var jobTitleLines = WrapText(cb, contact.JobTitleID ?? "", bFontRegular, 8, jobTitleWidth);


                        string phoneNumber = companyDetail.LandlineNo1 ?? "";
                        string countryCodePhoneNumber = companyDetail.CCLandlineNo1 ?? "";


                        if (!string.IsNullOrEmpty(countryCodePhoneNumber))
                        {
                            phoneNumber = countryCodePhoneNumber + " " + phoneNumber;
                        }
                        var phoneNumberLines = WrapText(cb, phoneNumber ?? "", bFontRegular, 8, phoneNumberWidth);

                        string mobileNumber = contact.MobileNo1 ?? "";
                        string countryCode = contact.CCMobileNo1 ?? "";


                        if (!string.IsNullOrEmpty(countryCode))
                        {
                            mobileNumber = countryCode + " " + mobileNumber;
                        }

                        var mobileLines = WrapText(cb, mobileNumber, bFontRegular, 8, mobileWidth);
                        var emailLines = WrapText(cb, contact.EmailID ?? "", bFontRegular, 8, emailWidth);

                        int maxLines = Math.Max(contactNameLines.Count,
                                        Math.Max(jobTitleLines.Count,
                                        Math.Max(phoneNumberLines.Count,
                                        Math.Max(mobileLines.Count, emailLines.Count))));

                        for (int i = 0; i < maxLines; i++)
                        {
                            cb.BeginText();
                            cb.SetColorFill(BaseColor.BLACK);
                            cb.SetFontAndSize(bFontRegular, 8);

                            if (i < contactNameLines.Count)
                                cb.ShowTextAligned(Element.ALIGN_LEFT, contactNameLines[i], contactNameX, yaxis, 0);
                            if (i < jobTitleLines.Count)
                                cb.ShowTextAligned(Element.ALIGN_LEFT, jobTitleLines[i], jobTitleX, yaxis, 0);
                            if (i < phoneNumberLines.Count)
                                cb.ShowTextAligned(Element.ALIGN_LEFT, phoneNumberLines[i], phoneNumberX, yaxis, 0);
                            if (i < mobileLines.Count)
                                cb.ShowTextAligned(Element.ALIGN_LEFT, mobileLines[i], mobileX, yaxis, 0);
                            if (i < emailLines.Count)
                                cb.ShowTextAligned(Element.ALIGN_LEFT, emailLines[i], emailX, yaxis, 0);

                            cb.EndText();
                            yaxis -= lineHeight;
                        }


                        cb.SetColorFill(BaseColor.LIGHT_GRAY);
                        cb.Rectangle(30, yaxis + 5, 535, 0.5f);
                        cb.Fill();

                        yaxis -= 5;
                    }
                    yaxis -= 35;
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CreateQuotation ContactsPage", ex.Message);
            }
        }

        private List<string> WrapText(PdfContentByte cb, string text, BaseFont font, float fontSize, float columnWidth)
        {
            var wrappedLines = new List<string>();
            string[] words = text.Split(' ');

            string line = "";
            foreach (var word in words)
            {
                string testLine = line + (line.Length > 0 ? " " : "") + word;
                float width = font.GetWidthPoint(testLine, fontSize);
                if (width > columnWidth)
                {
                    wrappedLines.Add(line);
                    line = word;
                }
                else
                {
                    line = testLine;
                }
            }

            if (!string.IsNullOrEmpty(line))
                wrappedLines.Add(line);

            return wrappedLines;
        }

        public class PageEventHelper : PdfPageEventHelper
        {

            public override void OnStartPage(PdfWriter writer, Document document)
            {
                int pageNumber = writer.PageNumber;



                try
                {

                    Form_Header(document, writer);

                    Form_Footer(document, writer);
                    // AddWatermarkToEachPage(document, writer, watermarkImagePath);
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("CreateQuotation OnStartPage", ex.Message);
                }

            }

            private void Form_Header(Document document, PdfWriter writer)
            {
                try
                {
                    PdfContentByte cb = writer.DirectContent;

                    // First image (on the left side)

                    string imageURL1 = headerImg1;
                    iTextSharp.text.Image headerImage1 = iTextSharp.text.Image.GetInstance(imageURL1);
                    float desiredWidth1 = 300f;
                    float desiredHeight1 = 100f;

                    headerImage1.ScaleToFit(desiredWidth1, desiredHeight1);
                    float paddingTop = 20f;
                    float paddingLeft = 30f;

                    float pageWidth = document.PageSize.Width;
                    float pageHeight = document.PageSize.Height;
                    headerImage1.SetAbsolutePosition(paddingLeft, pageHeight - headerImage1.ScaledHeight - paddingTop);
                    cb.AddImage(headerImage1);

                    // Second image (on the right side)
                    string imageURL2 = headerImg2;
                    iTextSharp.text.Image headerImage2 = iTextSharp.text.Image.GetInstance(imageURL2);
                    float desiredWidth2 = 100;
                    float desiredHeight2 = 100f;

                    headerImage2.ScaleToFit(desiredWidth2, desiredHeight2);
                    float topMargin = 50f;
                    float paddingRight = 27f;
                    float rightPositionX = pageWidth - paddingRight - desiredWidth2;

                    headerImage2.SetAbsolutePosition(rightPositionX, pageHeight - headerImage2.ScaledHeight - topMargin);
                    cb.AddImage(headerImage2);
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("CreateQuotation Form_Header", ex.Message);
                }

            }

            //private void Form_Footer(Document document, PdfWriter writer)
            //{
            //    try
            //    {
            //        PdfContentByte cb = writer.DirectContent;
            //        cb.BeginText();
            //        BaseFont bFontRegular = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            //        BaseFont bFontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            //        cb.SetFontAndSize(bFontRegular, 10);
            //        cb.ShowTextAligned(Element.ALIGN_LEFT, "Silver Shore Trading Co. LLC ", 25, 25, 0);
            //        cb.ShowTextAligned(Element.ALIGN_LEFT, "E  sales@silvershoreonline.com", 192, 25, 0);
            //        cb.ShowTextAligned(Element.ALIGN_LEFT, "T +971 4 351 6667 ", 350, 25, 0);
            //        cb.ShowTextAligned(Element.ALIGN_LEFT, "silvershoreonline.com ", 445, 25, 0);
            //        cb.ShowTextAligned(Element.ALIGN_LEFT, "P " + writer.PageNumber, 550, 25, 0);
            //        cb.EndText();
            //    }
            //    catch (Exception ex)
            //    {
            //        LogWriteController.SendErrorToText("CreateQuotation Form_Footer", ex.Message);
            //    }

            //}


            private void Form_Footer(Document document, PdfWriter writer)
            {
                try
                {
                    PdfContentByte cb = writer.DirectContent;

                    // Draw the vertical green line at x=25
                    cb.SetColorStroke(new BaseColor(25, 135, 84));
                    cb.SetLineWidth(1); // Set the line width
                    cb.MoveTo(25, 10); // Start point of the line (x=25, y=10)
                    cb.LineTo(25, 36); // End point of the line (x=25, y=30)
                    cb.Stroke(); // Draw the line
                    cb.BeginText();
                    BaseFont bFontRegular = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    BaseFont bFontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb.SetFontAndSize(bFontRegular, 10);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "Silver Shore Trading Co. LLC ", 45, 25, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "P.O BOX 1881 Dubai, UAE ", 45, 12, 0);
                    cb.SetFontAndSize(bFontBold, 10);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "T", 240, 25, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "E", 240, 12, 0);

                    cb.SetFontAndSize(bFontRegular, 10);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "+971 4 351 6667 ", 250, 25, 0);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "sales@silvershoreonline.com", 250, 12, 0);
                    cb.SetFontAndSize(bFontBold, 10);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "silvershoreonline.com ", 410, 25, 0);
                    cb.SetFontAndSize(bFontRegular, 10);
                    cb.ShowTextAligned(Element.ALIGN_LEFT, "P " + writer.PageNumber, 550, 25, 0);
                    cb.EndText();
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("CreateQuotation Form_Footer", ex.Message);
                }

            }
        }
        /// ***** company Start ***** ///

        /// <summary>
        /// Add company
        /// </summary>
        /// <param name="objCompanyDetailsClass">Object of CompanyDetails Class</param>
        /// <returns></returns>
        [HttpPost("AddCompany")]
        //[AllowAnonymous]
        public async Task<IActionResult> AddCompany([FromBody] AddCompanyDetails objCompanyDetailsClass)
        {
            try
            {
                Company objCompanyClass = new Company();

                if (_context.Companies == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Something went wrong while adding new company."
                    });
                }

                if (_context.Companies.Any(v => v.CompanyName.ToLower() == objCompanyDetailsClass.CompanyName.ToLower() && v.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Company Name already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.LandlineNo1 || vc.LandlineNo2 == objCompanyDetailsClass.LandlineNo1 ||
vc.MobileNo1 == objCompanyDetailsClass.LandlineNo1 || vc.MobileNo2 == objCompanyDetailsClass.LandlineNo1) && vc.RecEndDate == null) && objCompanyDetailsClass.LandlineNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 1 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.LandlineNo2 || vc.LandlineNo2 == objCompanyDetailsClass.LandlineNo2 ||
                vc.MobileNo1 == objCompanyDetailsClass.LandlineNo2 || vc.MobileNo2 == objCompanyDetailsClass.LandlineNo2) && vc.RecEndDate == null) && objCompanyDetailsClass.LandlineNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 2 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.MobileNo1 || vc.LandlineNo2 == objCompanyDetailsClass.MobileNo1 ||
                vc.MobileNo1 == objCompanyDetailsClass.MobileNo1 || vc.MobileNo2 == objCompanyDetailsClass.MobileNo1) && vc.RecEndDate == null) && objCompanyDetailsClass.MobileNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 1 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.MobileNo2 || vc.LandlineNo2 == objCompanyDetailsClass.MobileNo2 ||
                vc.MobileNo1 == objCompanyDetailsClass.MobileNo2 || vc.MobileNo2 == objCompanyDetailsClass.MobileNo2) && vc.RecEndDate == null) && objCompanyDetailsClass.MobileNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 2 already exists."
                    });
                }



                objCompanyClass.Id = Guid.NewGuid();
                string strCompanyID = await GenerateCompanyID(_context);
                objCompanyClass.CompanyId = strCompanyID;
                objCompanyClass.IndustryID = objCompanyDetailsClass.IndustryName;
                objCompanyClass.CompanyName = objCompanyDetailsClass.CompanyName;
                objCompanyClass.CompanyDescription = objCompanyDetailsClass.CompanyDescription;
                objCompanyClass.Owner = objCompanyDetailsClass.Owner;
                objCompanyClass.Address = objCompanyDetailsClass.Address;
                objCompanyClass.CountryID = objCompanyDetailsClass.CountryID;
                objCompanyClass.CityID = objCompanyDetailsClass.CityID;
                objCompanyClass.ZipCode = objCompanyDetailsClass.ZipCode;
                objCompanyClass.CCLandlineNo1 = objCompanyDetailsClass.CCLandlineNo1;
                objCompanyClass.LandlineNo1 = objCompanyDetailsClass.LandlineNo1;
                objCompanyClass.CCLandlineNo2 = objCompanyDetailsClass.CCLandlineNo2;
                objCompanyClass.LandlineNo2 = objCompanyDetailsClass.LandlineNo2;
                objCompanyClass.CCMobileNo1 = objCompanyDetailsClass.CCMobileNo1;
                objCompanyClass.MobileNo1 = objCompanyDetailsClass.MobileNo1;
                objCompanyClass.CCMobileNo2 = objCompanyDetailsClass.CCMobileNo2;
                objCompanyClass.MobileNo2 = objCompanyDetailsClass.MobileNo2;
                objCompanyClass.URL = objCompanyDetailsClass.URL;
                objCompanyClass.CurrencyID = objCompanyDetailsClass.CurrencyID;
                objCompanyClass.GovernmentAgency = objCompanyDetailsClass.GovernmentAgency;
                objCompanyClass.AnnualRevenue = objCompanyDetailsClass.AnnualRevenue;
                objCompanyClass.NoteForCompetitor = objCompanyDetailsClass.NoteForCompetitor;
                objCompanyClass.CompanyEmail = objCompanyDetailsClass.CompanyEmail;
                objCompanyClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objCompanyClass.RecEndDate = null;
                objCompanyClass.IsActive = true;
                objCompanyClass.RecBy = objCompanyDetailsClass.RecBy;

                _context.Companies.Add(objCompanyClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    CompanyID = objCompanyClass.CompanyId,
                    Message = "Company added successfully...!"
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("AddCompany", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while adding new company.");
            }
        }

        [HttpPost("UpdateCompany")]
        public ActionResult<Company> UpdateCompany([FromBody] UpdateCompanyDetails objCompanyDetailsClass)
        {
            try
            {
                if (objCompanyDetailsClass == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Please fill the required details while updating."
                    });
                }

                if (_context.Companies.Any(c => c.CompanyName.ToLower() == objCompanyDetailsClass.CompanyName.ToLower() && c.CompanyId != objCompanyDetailsClass.CompanyID && c.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "company Name already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.LandlineNo1 || vc.LandlineNo2 == objCompanyDetailsClass.LandlineNo1 ||
vc.MobileNo1 == objCompanyDetailsClass.LandlineNo1 || vc.MobileNo2 == objCompanyDetailsClass.LandlineNo1) && vc.CompanyId != objCompanyDetailsClass.CompanyID && vc.RecEndDate == null) && objCompanyDetailsClass.LandlineNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 1 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.LandlineNo2 || vc.LandlineNo2 == objCompanyDetailsClass.LandlineNo2 ||
                vc.MobileNo1 == objCompanyDetailsClass.LandlineNo2 || vc.MobileNo2 == objCompanyDetailsClass.LandlineNo2) && vc.CompanyId != objCompanyDetailsClass.CompanyID && vc.RecEndDate == null) && objCompanyDetailsClass.LandlineNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 2 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.MobileNo1 || vc.LandlineNo2 == objCompanyDetailsClass.MobileNo1 ||
                vc.MobileNo1 == objCompanyDetailsClass.MobileNo1 || vc.MobileNo2 == objCompanyDetailsClass.MobileNo1) && vc.CompanyId != objCompanyDetailsClass.CompanyID && vc.RecEndDate == null) && objCompanyDetailsClass.MobileNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 1 already exists."
                    });
                }

                if (_context.Companies.Any(vc => (vc.LandlineNo1 == objCompanyDetailsClass.MobileNo2 || vc.LandlineNo2 == objCompanyDetailsClass.MobileNo2 ||
                vc.MobileNo1 == objCompanyDetailsClass.MobileNo2 || vc.MobileNo2 == objCompanyDetailsClass.MobileNo2) && vc.CompanyId != objCompanyDetailsClass.CompanyID && vc.RecEndDate == null) && objCompanyDetailsClass.MobileNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 2 already exists."
                    });
                }

                Company updateCompany = _context.Companies
                    .Where(x => x.RecEndDate == null && x.IsActive == true && x.CompanyId == objCompanyDetailsClass.CompanyID)
                    .First();

                updateCompany.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();

                Company objCompanyClass = new Company();

                objCompanyClass.Id = Guid.NewGuid();
                objCompanyClass.CompanyId = objCompanyDetailsClass.CompanyID;
                objCompanyClass.IndustryID = objCompanyDetailsClass.IndustryName;
                objCompanyClass.CompanyName = objCompanyDetailsClass.CompanyName;
                objCompanyClass.CompanyDescription = objCompanyDetailsClass.CompanyDescription;
                objCompanyClass.Owner = objCompanyDetailsClass.Owner;
                objCompanyClass.Address = objCompanyDetailsClass.Address;
                objCompanyClass.CountryID = objCompanyDetailsClass.CountryID;
                objCompanyClass.CityID = objCompanyDetailsClass.CityID;
                objCompanyClass.ZipCode = objCompanyDetailsClass.ZipCode;
                objCompanyClass.CCLandlineNo1 = objCompanyDetailsClass.CCLandlineNo1;
                objCompanyClass.LandlineNo1 = objCompanyDetailsClass.LandlineNo1;
                objCompanyClass.CCLandlineNo2 = objCompanyDetailsClass.CCLandlineNo2;
                objCompanyClass.LandlineNo2 = objCompanyDetailsClass.LandlineNo2;
                objCompanyClass.CCMobileNo1 = objCompanyDetailsClass.CCMobileNo1;
                objCompanyClass.MobileNo1 = objCompanyDetailsClass.MobileNo1;
                objCompanyClass.CCMobileNo2 = objCompanyDetailsClass.CCMobileNo2;
                objCompanyClass.MobileNo2 = objCompanyDetailsClass.MobileNo2;
                objCompanyClass.URL = objCompanyDetailsClass.URL;
                objCompanyClass.CurrencyID = objCompanyDetailsClass.CurrencyID;
                objCompanyClass.GovernmentAgency = objCompanyDetailsClass.GovernmentAgency;
                objCompanyClass.AnnualRevenue = objCompanyDetailsClass.AnnualRevenue;
                objCompanyClass.NoteForCompetitor = objCompanyDetailsClass.NoteForCompetitor;
                objCompanyClass.CompanyEmail = updateCompany.CompanyEmail;
                objCompanyClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objCompanyClass.RecEndDate = null;
                objCompanyClass.IsActive = true;
                objCompanyClass.RecBy = objCompanyDetailsClass.RecBy;

                _context.Companies.Add(objCompanyClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "company details updated successfully."
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateCompany", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while updating company details.");
            }
        }



        [HttpGet("GetCompanyByCompanyID")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetCompanyByCompanyID([FromQuery] GetID objGetIDClass)
        {
            try
            {

                List<CompanyDetails> objCompanyClass = await (from company in _context.Companies
                                                              where company.RecEndDate == null
                                                              && company.CompanyId == objGetIDClass.ID && company.IsActive == true
                                                              orderby company.RecStartDate ascending

                                                              select new CompanyDetails
                                                              {
                                                                  CompanyID = company.CompanyId,
                                                                  IndustryID = company.IndustryID,
                                                                  CompanyName = company.CompanyName,
                                                                  CompanyDescription = company.CompanyDescription,
                                                                  Owner = company.Owner,
                                                                  Address = company.Address,
                                                                  CountryID = company.CountryID,
                                                                  CityID = company.CityID,
                                                                  ZipCode = company.ZipCode,
                                                                  CCLandlineNo1 = company.CCLandlineNo1,
                                                                  LandlineNo1 = company.LandlineNo1,
                                                                  CCLandlineNo2 = company.CCLandlineNo2,
                                                                  LandlineNo2 = company.LandlineNo2,
                                                                  CCMobileNo1 = company.CCMobileNo1,
                                                                  MobileNo1 = company.MobileNo1,
                                                                  CCMobileNo2 = company.CCMobileNo2,
                                                                  MobileNo2 = company.MobileNo2,
                                                                  URL = company.URL,
                                                                  CurrencyID = company.CurrencyID,
                                                                  GovernmentAgency = company.GovernmentAgency,
                                                                  AnnualRevenue = company.AnnualRevenue,
                                                                  NoteForCompetitor = company.NoteForCompetitor,
                                                                  IsActive = company.IsActive,
                                                                  CompanyEmail = company.CompanyEmail
                                                              }).ToListAsync();

                if (objCompanyClass != null)
                {
                    return Ok(objCompanyClass);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "company not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ViewCompanyDetailsByCompanyId", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching company details by CompanyID.");
            }
        }

        [HttpGet("GetAllCompanyList")]
        public async Task<ActionResult<IEnumerable<CompanyListModel>>> GetAllCompany()
        {
            try
            {

                List<CompanyListModel> CompanyList = await (from company in _context.Companies
                                                            where company.RecEndDate == null && company.IsActive == true
                                                            orderby company.CompanyName ascending
                                                            select new CompanyListModel
                                                            {
                                                                CompanyId = company.CompanyId,
                                                                CompanyName = company.CompanyName,
                                                            }).ToListAsync();

                if (CompanyList.Count > 0)
                {
                    return Ok(CompanyList);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "company not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetAllCompany", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while getting all company");
            }
        }


        [HttpPost("GetConstructionProjectList")]
        public async Task<ActionResult<IEnumerable<string>>> GetConstructionProjectList([FromBody] ConstructionProjectRequest request)
        {
            try
            {
                var constructionProjectList = await _context.Projects
                    .Where(p => p.RecEndDate == null
                             && p.RetailFlag == request.RetailFlag && p.RecEndDate == null
                             && p.ConstructionProject != null)
                    .Select(p => p.ConstructionProject.Trim())
                    .Distinct()
                    .OrderBy(p => p)
                    .ToListAsync();

                if (constructionProjectList.Any())
                {
                    return Ok(constructionProjectList);
                }

                return NotFound("Construction projects not found.");
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetConstructionProjectList", ex.Message);
                return BadRequest("Something went wrong while getting construction project list");
            }
        }

        /// <param name="objSilverShoreDBContext"></param>
        /// <returns>CompanyID</returns>
        private async Task<string> GenerateCompanyID(SilverShoreDBContext objSilverShoreDBContext)
        {
            try
            {
                string strCompanyID;
                long count = 0;
                count = await objSilverShoreDBContext.Companies.Select(u => u.CompanyId).Distinct().CountAsync();

                if (count != null && count != 0)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    strCompanyID = string.Concat("C", nextStrNumber.PadLeft(5, '0'));

                    if (await objSilverShoreDBContext.Companies.Where(h => h.CompanyId == strCompanyID).AnyAsync())
                    {
                        count = await objSilverShoreDBContext.Companies.Select(u => u.CompanyId).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        return strCompanyID = string.Concat("C", nextStrNumber);
                    }

                    return strCompanyID;
                }
                else
                { return strCompanyID = "C00001"; }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GenerateCompanyID", ex.Message);
                return string.Empty;
            }
        }

        [HttpPost("DeleteCompany")]
        public async Task<IActionResult> DeleteCompany([FromBody] GetID objGetID)
        {
            try
            {
                Company objCompanyClass = await _context.Companies
                    .Where(x => x.RecEndDate == null && x.CompanyId == objGetID.ID)
                    .FirstAsync();

                if (objCompanyClass == null)
                {
                    return Ok(new
                    {
                        errorcode = 404,
                        Message = "Company not found"
                    });
                }
                else
                {
                    CompanyContact objCompanyContactClass = await _context.CompanyContact
                   .Where(cc => cc.UserId == null && cc.RecEndDate == null && cc.CompanyID == objGetID.ID)
                   .FirstOrDefaultAsync();

                    if (objCompanyContactClass == null)
                    {
                        Project objProjectClass = await _context.Projects.Where(x => x.RecEndDate == null && x.CompanyId == objGetID.ID).FirstOrDefaultAsync();

                        if (objProjectClass == null)
                        {
                            objCompanyClass.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                            await _context.SaveChangesAsync();

                            return Ok(new
                            {
                                StatusCode = StatusCodes.Status200OK,
                                Message = "Company deleted successfully"
                            });
                        }
                        else
                        {
                            return Ok(new
                            {
                                errorcode = 404,
                                Message = "Company can not be deleted, project already registered against company"
                            });
                        }
                    }
                    else
                    {
                        return Ok(new
                        {
                            errorcode = 404,
                            Message = "Company can not be deleted, user already assigned to company"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("DeleteCompany", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while deleting Company.");
            }
        }

        [HttpPost("DeleteContact")]
        public async Task<IActionResult> DeleteContact([FromBody] GetID objGetID)
        {
            try
            {
                CompanyContact objCompanyContactClass = await _context.CompanyContact
                    .Where(cc => cc.UserId == null && cc.RecEndDate == null && cc.CompanyContactID == objGetID.ID)
                    .FirstOrDefaultAsync();

                if (objCompanyContactClass == null)
                {
                    return Ok(new
                    {
                        errorcode = 404,
                        Message = "contact can not be deleted, contact user already assigned to company"
                    });
                }
                else
                {
                    objCompanyContactClass.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Company Contact deleted successfully"
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("DeleteConatct", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while deleting Company Contact.");
            }
        }
        
        /// <param name="objIndustryDetailClass">Object of IndustryDetail Class</param>
        [HttpPost("AddIndustry")]
        //[AllowAnonymous]
        public async Task<IActionResult> AddIndustry([FromBody] IndustryDetail objIndustryDetailClass)
        {
            try
            {
                Industry objIndustryClass = new Industry();

                bool isIndustryExists = _context.Industry.Where(u => u.IndustryID == objIndustryDetailClass.IndustryID).Any();

                if (_context.Industry == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Something went wrong while adding new Industry."
                    });
                }

                if (_context.Industry.Any(vt => vt.IndustryName.ToLower() == objIndustryDetailClass.IndustryName.ToLower() && vt.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Industry Name already exists"
                    });
                }

                string message = string.Empty;

                if (!isIndustryExists)
                {
                    message = "Industry added successfully.";

                    string strIndustryID = await GenerateIndustryID(_context);
                    objIndustryClass.IndustryID = strIndustryID;
                }

                objIndustryClass.Id = Guid.NewGuid();
                objIndustryClass.IndustryName = objIndustryDetailClass.IndustryName.Trim();
                objIndustryClass.IndustryDetails = objIndustryDetailClass.IndustryDetails.Trim();
                objIndustryClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objIndustryClass.RecEndDate = null;
                objIndustryClass.IsActive = true;
                objIndustryClass.RecBy = objIndustryDetailClass.RecBy;

                _context.Industry.Add(objIndustryClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = message
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("IndustryDetail", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while adding new Industry.");
            }
        }

        [HttpPost("UpdateIndustry")]
        public ActionResult<Industry> UpdateIndustry([FromBody] IndustryDetail objIndustryDetailClass)
        {
            try
            {
                if (objIndustryDetailClass == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Please fill the required details while updating."
                    });
                }

                if (_context.Industry.Any(vt => vt.IndustryName.ToLower() == objIndustryDetailClass.IndustryName.ToLower() && vt.IndustryID != objIndustryDetailClass.IndustryID && vt.RecEndDate == null))
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Industry Name already exists."
                    });
                }

                Industry updateIndustry = _context.Industry
                    .Where(x => x.RecEndDate == null && x.IsActive == true && x.IndustryID == objIndustryDetailClass.IndustryID)
                    .First();

                updateIndustry.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();

                Industry objIndustryClass = new Industry();

                objIndustryClass.Id = Guid.NewGuid();
                objIndustryClass.IndustryID = objIndustryDetailClass.IndustryID;
                objIndustryClass.IndustryName = objIndustryDetailClass.IndustryName.Trim();
                objIndustryClass.IndustryDetails = objIndustryDetailClass.IndustryDetails.Trim();
                objIndustryClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objIndustryClass.RecEndDate = null;
                objIndustryClass.IsActive = objIndustryDetailClass.IsActive;
                objIndustryClass.RecBy = objIndustryDetailClass.RecBy;

                _context.Industry.Add(objIndustryClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Industry details updated successfully."
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateIndustry", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while updating Industry details.");
            }
        }

        [HttpGet("GetAllIndustry")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllIndustry()
        {
            try
            {
                List<string> IndustryList = await _context.Companies
                    .Where(x => x.RecEndDate == null && !string.IsNullOrWhiteSpace(x.IndustryID)).Select(x => x.IndustryID).Distinct()
                    .ToListAsync();

                if (IndustryList.Count > 0)
                {
                    return Ok(IndustryList);
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Industry not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetAllIndustry", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while getting all Industry");
            }
        }

        [HttpGet("GetIndustryByIndustryID")]
        public async Task<ActionResult<Industry>> GetIndustryByIndustryID([FromBody] GetID objGetIDClass)
        {
            try
            {
                List<IndustryDetail> objIndustryClass = await (from Industry in _context.Industry
                                                               where Industry.RecEndDate == null
                                                               && Industry.IndustryID == objGetIDClass.ID && Industry.IsActive == true
                                                               orderby Industry.RecStartDate ascending

                                                               select new IndustryDetail
                                                               {
                                                                   IndustryName = Industry.IndustryName,
                                                                   IndustryDetails = Industry.IndustryDetails,
                                                               }).ToListAsync();

                if (objIndustryClass != null)
                {
                    return Ok(objIndustryClass);
                }
                else
                {
                    return StatusCode(StatusCodes.Status404NotFound, "Industry not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ViewIndustryDetailsByIndustryId", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Industry details by IndustryID.");
            }
        }

        /// <summary>
        /// Generate new IndustryID
        /// </summary>
        /// <param name="objSilverShoreDBContext"></param>
        /// <returns>IndustryID</returns>
        private async Task<string> GenerateIndustryID(SilverShoreDBContext objSilverShoreDBContext)
        {
            try
            {
                string strIndustryID;
                long count = 0;
                count = await objSilverShoreDBContext.Industry.Select(u => u.IndustryID).Distinct().CountAsync();

                if (count != null && count != 0)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    strIndustryID = string.Concat("IID", nextStrNumber.PadLeft(5, '0'));

                    if (await objSilverShoreDBContext.Industry.Where(h => h.IndustryID == strIndustryID).AnyAsync())
                    {
                        count = await objSilverShoreDBContext.Industry.Select(u => u.IndustryID).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        return strIndustryID = string.Concat("IID", nextStrNumber);
                    }

                    return strIndustryID;
                }
                else
                { return strIndustryID = "IID00001"; }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GenerateIndustryID", ex.Message);
                return string.Empty;
            }
        }

        [HttpPost("DeleteIndustry")]
        public async Task<IActionResult> DeleteIndustry([FromBody] GetID objGetID)
        {
            try
            {
                Industry objIndustryClass = await _context.Industry
                    .Where(x => x.RecEndDate == null && x.IndustryID == objGetID.ID)
                    .FirstAsync();

                if (objIndustryClass == null)
                {
                    return Ok(new
                    {
                        errorcode = 404,
                        Message = "Industry not found"
                    });
                }
                else
                {
                    objIndustryClass.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Industry deleted successfully"
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("DeleteIndustry", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while deleting Industry.");
            }
        }

       
        /// <param name="objCompanyContactDetailsClass">Object of CompanyContactDetails Class</param>
        /// <returns></returns>
        [HttpPost("AddCompanyContactDetails")]
        //[AllowAnonymous]
        public async Task<IActionResult> AddCompanyContactDetails([FromBody] CompanyContactDetails objCompanyContactDetailsClass)
        {
            try
            {
                CompanyContact objCompanyContactClass = new CompanyContact();

                bool isCompanyContactExists = _context.CompanyContact.Where(u => u.CompanyContactID == objCompanyContactDetailsClass.CompanyContactID).Any();

                if (_context.CompanyContact == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Something went wrong while adding new Company Contact."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.LandlineNo1 || vc.LandlineNo2 == objCompanyContactDetailsClass.LandlineNo1 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.LandlineNo1 || vc.MobileNo2 == objCompanyContactDetailsClass.LandlineNo1) && vc.RecEndDate == null) && objCompanyContactDetailsClass.LandlineNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 1 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.LandlineNo2 || vc.LandlineNo2 == objCompanyContactDetailsClass.LandlineNo2 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.LandlineNo2 || vc.MobileNo2 == objCompanyContactDetailsClass.LandlineNo2) && vc.RecEndDate == null) && objCompanyContactDetailsClass.LandlineNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 2 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.MobileNo1 || vc.LandlineNo2 == objCompanyContactDetailsClass.MobileNo1 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.MobileNo1 || vc.MobileNo2 == objCompanyContactDetailsClass.MobileNo1) && vc.RecEndDate == null) && objCompanyContactDetailsClass.MobileNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 1 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.MobileNo2 || vc.LandlineNo2 == objCompanyContactDetailsClass.MobileNo2 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.MobileNo2 || vc.MobileNo2 == objCompanyContactDetailsClass.MobileNo2) && vc.RecEndDate == null) && objCompanyContactDetailsClass.MobileNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 2 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => vc.EmailID.ToLower() == objCompanyContactDetailsClass.EmailID.ToLower() && vc.RecEndDate == null) && objCompanyContactDetailsClass.EmailID.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Email already exists."
                    });
                }

                string message = string.Empty;

                if (!isCompanyContactExists)
                {
                    message = "Company Contact added successfully.";

                    string strCompanyContactID = await GenerateCompanyContactID(_context);
                    objCompanyContactClass.CompanyContactID = strCompanyContactID;
                }

                objCompanyContactClass.Id = Guid.NewGuid();
                objCompanyContactClass.CompanyID = objCompanyContactDetailsClass.CompanyID;
                objCompanyContactClass.JobTitleID = objCompanyContactDetailsClass.JobTitleID;
                objCompanyContactClass.ContactName = objCompanyContactDetailsClass.ContactName.Trim();
                objCompanyContactClass.Address = objCompanyContactDetailsClass.Address;
                objCompanyContactClass.CountryID = objCompanyContactDetailsClass.CountryID;
                objCompanyContactClass.CityID = objCompanyContactDetailsClass.CityID;
                objCompanyContactClass.ZipCode = objCompanyContactDetailsClass.ZipCode;
                objCompanyContactClass.CCLandlineNo1 = objCompanyContactDetailsClass.CCLandlineNo1;
                objCompanyContactClass.LandlineNo1 = objCompanyContactDetailsClass.LandlineNo1;
                objCompanyContactClass.CCLandlineNo2 = objCompanyContactDetailsClass.CCLandlineNo2;
                objCompanyContactClass.LandlineNo2 = objCompanyContactDetailsClass.LandlineNo2;
                objCompanyContactClass.CCMobileNo1 = objCompanyContactDetailsClass.CCMobileNo1;
                objCompanyContactClass.MobileNo1 = objCompanyContactDetailsClass.MobileNo1;
                objCompanyContactClass.CCMobileNo2 = objCompanyContactDetailsClass.CCMobileNo2;
                objCompanyContactClass.MobileNo2 = objCompanyContactDetailsClass.MobileNo2;
                objCompanyContactClass.EmailID = objCompanyContactDetailsClass.EmailID.Trim();
                objCompanyContactClass.IsActive = objCompanyContactDetailsClass.IsActive;
                objCompanyContactClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objCompanyContactClass.RecEndDate = null;
                objCompanyContactClass.RecBy = objCompanyContactDetailsClass.RecBy;

                _context.CompanyContact.Add(objCompanyContactClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = message
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CompanyContactDetails", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while adding new Company Contact.");
            }
        }


        [HttpPost("UpdateCompanyContact")]
        public ActionResult<CompanyContact> UpdateCompanyContact([FromBody] CompanyContactDetails objCompanyContactDetailsClass)
        {
            try
            {
                if (objCompanyContactDetailsClass == null)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Please fill the required details while updating."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.LandlineNo1 || vc.LandlineNo2 == objCompanyContactDetailsClass.LandlineNo1 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.LandlineNo1 || vc.MobileNo2 == objCompanyContactDetailsClass.LandlineNo1) && vc.CompanyContactID != objCompanyContactDetailsClass.CompanyContactID && vc.RecEndDate == null) && objCompanyContactDetailsClass.LandlineNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 1 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.LandlineNo2 || vc.LandlineNo2 == objCompanyContactDetailsClass.LandlineNo2 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.LandlineNo2 || vc.MobileNo2 == objCompanyContactDetailsClass.LandlineNo2) && vc.CompanyContactID != objCompanyContactDetailsClass.CompanyContactID && vc.RecEndDate == null) && objCompanyContactDetailsClass.LandlineNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Landline number 2 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.MobileNo1 || vc.LandlineNo2 == objCompanyContactDetailsClass.MobileNo1 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.MobileNo1 || vc.MobileNo2 == objCompanyContactDetailsClass.MobileNo1) && vc.CompanyContactID != objCompanyContactDetailsClass.CompanyContactID && vc.RecEndDate == null) && objCompanyContactDetailsClass.MobileNo1.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 1 already exists."
                    });
                }

                if (_context.CompanyContact.Any(vc => (vc.LandlineNo1 == objCompanyContactDetailsClass.MobileNo2 || vc.LandlineNo2 == objCompanyContactDetailsClass.MobileNo2 ||
                vc.MobileNo1 == objCompanyContactDetailsClass.MobileNo2 || vc.MobileNo2 == objCompanyContactDetailsClass.MobileNo2) && vc.CompanyContactID != objCompanyContactDetailsClass.CompanyContactID && vc.RecEndDate == null) && objCompanyContactDetailsClass.MobileNo2.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Mobile number 2 already exists."
                    });
                }

                if (_context.CompanyContact.Any(cd => cd.EmailID.ToLower() == objCompanyContactDetailsClass.EmailID.ToLower() && cd.CompanyContactID != objCompanyContactDetailsClass.CompanyContactID && cd.RecEndDate == null) && objCompanyContactDetailsClass.EmailID.ToString().Length > 0)
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Contact email already exists."
                    });
                }

                CompanyContact updateCompanyContact = _context.CompanyContact
                    .Where(x => x.RecEndDate == null && x.CompanyContactID == objCompanyContactDetailsClass.CompanyContactID)
                    .First();

                updateCompanyContact.RecEndDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();

                CompanyContact objCompanyContactClass = new CompanyContact();

                objCompanyContactClass.Id = Guid.NewGuid();
                objCompanyContactClass.CompanyContactID = objCompanyContactDetailsClass.CompanyContactID;
                objCompanyContactClass.CompanyID = objCompanyContactDetailsClass.CompanyID;
                objCompanyContactClass.JobTitleID = objCompanyContactDetailsClass.JobTitleID;
                objCompanyContactClass.ContactName = objCompanyContactDetailsClass.ContactName.Trim();
                objCompanyContactClass.Address = objCompanyContactDetailsClass.Address;
                objCompanyContactClass.CountryID = objCompanyContactDetailsClass.CountryID;
                objCompanyContactClass.CityID = objCompanyContactDetailsClass.CityID;
                objCompanyContactClass.ZipCode = objCompanyContactDetailsClass.ZipCode;
                objCompanyContactClass.CCLandlineNo1 = objCompanyContactDetailsClass.CCLandlineNo1;
                objCompanyContactClass.LandlineNo1 = objCompanyContactDetailsClass.LandlineNo1;
                objCompanyContactClass.CCLandlineNo2 = objCompanyContactDetailsClass.CCLandlineNo2;
                objCompanyContactClass.LandlineNo2 = objCompanyContactDetailsClass.LandlineNo2;
                objCompanyContactClass.CCMobileNo1 = objCompanyContactDetailsClass.CCMobileNo1;
                objCompanyContactClass.MobileNo1 = objCompanyContactDetailsClass.MobileNo1;
                objCompanyContactClass.CCMobileNo2 = objCompanyContactDetailsClass.CCMobileNo2;
                objCompanyContactClass.MobileNo2 = objCompanyContactDetailsClass.MobileNo2;
                objCompanyContactClass.EmailID = objCompanyContactDetailsClass.EmailID;
                objCompanyContactClass.IsActive = objCompanyContactDetailsClass.IsActive;
                objCompanyContactClass.RecStartDate = Convert.ToDateTime(DateTime.Now).ToUniversalTime();
                objCompanyContactClass.RecEndDate = null;
                objCompanyContactClass.RecBy = objCompanyContactDetailsClass.RecBy;

                _context.CompanyContact.Add(objCompanyContactClass);
                _context.SaveChanges();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Company Contact details updated successfully."
                });
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("UpdateCompanyContact", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while updating Company Contact details.");
            }
        }

        [HttpGet("GetAllCompanyContact")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetAllCompanyContact()
        {
            try
            {
                
                List<CompanyContactDetails> CompanyContactList = await (from companyContact in _context.CompanyContact
                                                                        where companyContact.RecEndDate == null && companyContact.IsActive == true
                                                                        orderby companyContact.ContactName ascending

                                                                        select new CompanyContactDetails
                                                                        {
                                                                            CompanyContactID = companyContact.CompanyContactID,
                                                                            CompanyID = companyContact.CompanyID,
                                                                            JobTitleID = companyContact.JobTitleID,
                                                                            ContactName = companyContact.ContactName.Trim(),
                                                                            Address = companyContact.Address.Trim(),
                                                                            CountryID = companyContact.CountryID,
                                                                            CountryCode = companyContact.CCLandlineNo1,
                                                                            CityID = companyContact.CityID,
                                                                            ZipCode = companyContact.ZipCode,
                                                                            CCLandlineNo1 = companyContact.CCLandlineNo1,
                                                                            LandlineNo1 = companyContact.LandlineNo1,
                                                                            CCLandlineNo2 = companyContact.CCLandlineNo2,
                                                                            LandlineNo2 = companyContact.LandlineNo2,
                                                                            CCMobileNo1 = companyContact.CCMobileNo1,
                                                                            MobileNo1 = companyContact.MobileNo1,
                                                                            CCMobileNo2 = companyContact.CCMobileNo2,
                                                                            MobileNo2 = companyContact.MobileNo2,
                                                                            EmailID = companyContact.EmailID.Trim(),
                                                                            IsActive = companyContact.IsActive,

                                                                        }).ToListAsync();

                if (CompanyContactList.Count > 0)
                {
                    return Ok(CompanyContactList);
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Company Contact not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetAllCompanyContact", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while getting all Company Contact");
            }
        }

        [HttpGet("GetCompanyContactsByContactName")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetCompanyContactsByContactName([FromQuery] SearchByName objSearchByNameClass)
        {
            try
            {
                
                List<CompanyContactDetails> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                            where companyContact.ContactName.ToLower().Contains(objSearchByNameClass.name.ToLower()) && companyContact.RecEndDate == null && companyContact.IsActive == true

                                                                            orderby companyContact.ContactName ascending

                                                                            select new CompanyContactDetails
                                                                            {
                                                                                CompanyContactID = companyContact.CompanyContactID,
                                                                                CompanyID = companyContact.CompanyID,
                                                                                JobTitleID = companyContact.JobTitleID,
                                                                                ContactName = companyContact.ContactName.Trim(),

                                                                                Address = companyContact.Address.Trim(),
                                                                                CountryID = companyContact.CountryID,
                                                                                CountryCode = companyContact.CCLandlineNo1,
                                                                                CityID = companyContact.CityID,
                                                                                ZipCode = companyContact.ZipCode,
                                                                                CCLandlineNo1 = companyContact.CCLandlineNo1,
                                                                                LandlineNo1 = companyContact.LandlineNo1,
                                                                                CCLandlineNo2 = companyContact.CCLandlineNo2,
                                                                                LandlineNo2 = companyContact.LandlineNo2,
                                                                                CCMobileNo1 = companyContact.CCMobileNo1,
                                                                                MobileNo1 = companyContact.MobileNo1,
                                                                                CCMobileNo2 = companyContact.CCMobileNo2,
                                                                                MobileNo2 = companyContact.MobileNo2,
                                                                                EmailID = companyContact.EmailID.Trim(),
                                                                                IsActive = companyContact.IsActive,

                                                                            }).ToListAsync();

                if (objCompanyContactClass != null)
                {
                    return Ok(objCompanyContactClass);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Company Contact not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetCompanyContactsByContactName", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company details by Contact Name.");
            }
        }

        [HttpGet("GetCompanyByIndustryName")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetCompanyByIndustryName([FromQuery] SearchByName objSearchByNameClass)
        {
            try
            {
                

                List<CompanyContactDetails> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                            join company in _context.Companies on companyContact.CompanyID equals company.CompanyId
                                                                            where company.IndustryID.ToLower().Contains(objSearchByNameClass.name.ToLower()) && company.IsActive == true && company.RecEndDate == null && companyContact.RecEndDate == null && companyContact.IsActive == true
                                                                            orderby companyContact.ContactName ascending

                                                                            select new CompanyContactDetails
                                                                            {
                                                                                CompanyContactID = companyContact.CompanyContactID,
                                                                                CompanyID = companyContact.CompanyID,
                                                                                JobTitleID = companyContact.JobTitleID,
                                                                                ContactName = companyContact.ContactName.Trim(),
                                                                                //JobTitleName = jobTitle.JobTitleName.Trim(),
                                                                                IndustryName = company.IndustryID.Trim(),
                                                                                Address = companyContact.Address.Trim(),
                                                                                CountryID = companyContact.CountryID,
                                                                                CountryCode = companyContact.CCLandlineNo1,
                                                                                CityID = companyContact.CityID,
                                                                                ZipCode = companyContact.ZipCode,
                                                                                CCLandlineNo1 = companyContact.CCLandlineNo1,
                                                                                LandlineNo1 = companyContact.LandlineNo1,
                                                                                CCLandlineNo2 = companyContact.CCLandlineNo2,
                                                                                LandlineNo2 = companyContact.LandlineNo2,
                                                                                CCMobileNo1 = companyContact.CCMobileNo1,
                                                                                MobileNo1 = companyContact.MobileNo1,
                                                                                CCMobileNo2 = companyContact.CCMobileNo2,
                                                                                MobileNo2 = companyContact.MobileNo2,
                                                                                EmailID = companyContact.EmailID.Trim(),
                                                                                IsActive = companyContact.IsActive,

                                                                            }).ToListAsync();

                if (objCompanyContactClass != null)
                {
                    return Ok(objCompanyContactClass);
                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Company Contact not found for searched Industry Name."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetCompanyByIndustryName", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company details by Industry Name.");
            }
        }

   

        [HttpGet("IsContactNameExist")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> IsContactNameExist([FromQuery] SearchByName objSearchByNameClass)
        {
            try
            {
               
                List<SearchByName> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                   where companyContact.ContactName.ToLower() == objSearchByNameClass.name.ToLower() && companyContact.RecEndDate == null
                                                                   join company in _context.Companies on companyContact.CompanyID equals company.CompanyId
                                                                   where company.IsActive == true && company.RecEndDate == null

                                                                   orderby company.CompanyName ascending

                                                                   select new SearchByName
                                                                   {
                                                                       userName = companyContact.ContactName,
                                                                       name = company.CompanyName,
                                                                       jobTitle = companyContact.JobTitleID,
                                                                       email = companyContact.EmailID,
                                                                       ccMobile = companyContact.CCMobileNo1,
                                                                       mobileNo = companyContact.MobileNo1,

                                                                   }).ToListAsync();

               
                if (objCompanyContactClass.Count != 0)
                {
                    string strDetails = "";

                    foreach (var objContact in objCompanyContactClass)
                    {


                        strDetails += $", Company Name: {objContact.name}, Job Title: {objContact.jobTitle}";

                        if (!string.IsNullOrEmpty(objContact.email))
                        {
                            strDetails += $", Email: {objContact.email}";
                        }

                        if (!string.IsNullOrEmpty(objContact.ccMobile) && !string.IsNullOrEmpty(objContact.mobileNo))
                        {
                            strDetails += $", Mobile No: {objContact.ccMobile} {objContact.mobileNo}";
                        }

                    }


                    if (strDetails.Length > 1)
                    {
                        strDetails = strDetails.TrimStart(',');
                    }

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Contacts = objCompanyContactClass
                      
                    });
                }

                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status100Continue,
                        Message = "Contact name not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("IsContactNameExist", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company Contact details by CompanyContactID.");
            }
        }

        [HttpGet("IsUpdateContactNameExist/{Name}/{ID}")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> IsUpdateContactNameExist([FromRoute] string Name, [FromRoute] string ID)
        {
            try
            {
                

                List<SearchByName> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                   where companyContact.ContactName.ToLower() == Name.ToLower() && companyContact.CompanyContactID != ID && companyContact.RecEndDate == null
                                                                   join company in _context.Companies on companyContact.CompanyID equals company.CompanyId
                                                                   where company.IsActive == true && company.RecEndDate == null

                                                                   orderby company.CompanyName ascending

                                                                   select new SearchByName
                                                                   {
                                                                       name = company.CompanyName,
                                                                       jobTitle = companyContact.JobTitleID,
                                                                       email = companyContact.EmailID,
                                                                       ccMobile = companyContact.CCMobileNo1,
                                                                       mobileNo = companyContact.MobileNo1,
                                                                   }).ToListAsync();

               
                if (objCompanyContactClass.Count != 0)
                {
                    string strDetails = "";

                    foreach (var objContact in objCompanyContactClass)
                    {


                        strDetails += $", Company Name: {objContact.name}, Job Title: {objContact.jobTitle}";

                        if (!string.IsNullOrEmpty(objContact.email))
                        {
                            strDetails += $", Email: {objContact.email}";
                        }

                        if (!string.IsNullOrEmpty(objContact.ccMobile) && !string.IsNullOrEmpty(objContact.mobileNo))
                        {
                            strDetails += $", Mobile No: {objContact.ccMobile} {objContact.mobileNo}";
                        }

                    }


                    if (strDetails.Length > 1)
                    {
                        strDetails = strDetails.TrimStart(',');
                    }

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Contacts = objCompanyContactClass
                       
                    });
                }

                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status100Continue,
                        Message = "Contact name not found."
                    });
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("IsUpdateContactNameExist", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company Contact details by CompanyContactID.");
            }
        }

        [HttpPost("GetCompanyFilter")]
      
        public async Task<ActionResult<GetCompanyFilterResponseModel>> GetCompanyFilter(CompanyFilterRequestModel requestModel)
        {
            GetCompanyFilterResponseModel model = new GetCompanyFilterResponseModel();
            try
            {
                List<Company> objCompany = await _context.Companies.Where(c => c.RecEndDate == null && c.IsActive == true).Distinct().ToListAsync();

                if (requestModel.CompanyName != "-")
                {
                    objCompany = objCompany.Where(c => c.CompanyName.ToLower().Contains(requestModel.CompanyName.ToLower())).Distinct().ToList();
                }

                if (requestModel.Country != "-")
                {
                    objCompany = objCompany.Where(c => c.CountryID.ToLower().Contains(requestModel.Country.ToLower())).Distinct().ToList();
                }

                if (requestModel.City != "-")
                {
                    objCompany = objCompany.Where(c => c.CityID.ToLower().Contains(requestModel.City.ToLower())).Distinct().ToList();
                }

                if (requestModel.IndustryName != "-")
                {
                    //objCompany = (from c in objCompany
                    //              join i in _context.Industry on c.IndustryID equals i.IndustryID
                    //              where i.IndustryName.ToLower().Contains(IndustryName.ToLower()) && i.RecEndDate == null && i.IsActive == true
                    //              select c).Distinct().ToList();
                    objCompany = objCompany.Where(c => c.IndustryID.ToLower().Contains(requestModel.IndustryName.ToLower())).Distinct().ToList();
                }


                if (requestModel.ContactName != "-")
                {
                    objCompany = (from c in objCompany
                                  join cc in _context.CompanyContact on c.CompanyId equals cc.CompanyID
                                  where cc.ContactName.ToLower().Contains(requestModel.ContactName.ToLower()) && cc.RecEndDate == null
                                  select c).Distinct().ToList();
                }

                if (requestModel.Project != "-")
                {
                    objCompany = (from c in objCompany
                                  join p in _context.Projects on c.CompanyId equals p.CompanyId
                                  where p.ProjectName.ToLower().Contains(requestModel.Project.ToLower()) && p.RecEndDate == null && p.IsApproved == true
                                  select c).Distinct().ToList();
                }

                List<CompanyDetails> objCompanyDetails = new List<CompanyDetails>();
                objCompanyDetails = (from c in objCompany
                                     select new CompanyDetails
                                     {
                                         CompanyID = c.CompanyId,
                                         IndustryID = c.IndustryID,
                                         CompanyName = c.CompanyName,
                                         CompanyDescription = c.CompanyDescription,
                                         Owner = c.Owner,
                                         Address = c.Address,
                                         CountryID = c.CountryID,
                                         CityID = c.CityID,
                                         ZipCode = c.ZipCode,
                                         CCLandlineNo1 = c.CCLandlineNo1,
                                         LandlineNo1 = c.LandlineNo1,
                                         CCLandlineNo2 = c.CCLandlineNo2,
                                         LandlineNo2 = c.LandlineNo2,
                                         CCMobileNo1 = c.CCMobileNo1,
                                         MobileNo1 = c.MobileNo1,
                                         CCMobileNo2 = c.CCMobileNo2,
                                         MobileNo2 = c.MobileNo2,
                                         URL = c.URL,
                                         CurrencyID = c.CurrencyID,
                                         GovernmentAgency = c.GovernmentAgency,
                                         AnnualRevenue = c.AnnualRevenue,
                                         NoteForCompetitor = c.NoteForCompetitor,
                                         IsActive = c.IsActive,
                                     }).OrderBy(c => c.CompanyName).Distinct().ToList();
                model.totalRecords = objCompanyDetails.Count;
                model.data = objCompanyDetails.Skip((requestModel.PageIndex - 1) * requestModel.PageSize).Take(requestModel.PageSize).ToList();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("IsUpdateContactNameExist", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company Contact details by CompanyContactID.");
            }
            return model;
        }


      

        [HttpGet("GetProjectsByCompanyID/{CompanyID}")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetProjectsByCompanyID([FromRoute] string CompanyID)
        {
            if (string.IsNullOrWhiteSpace(CompanyID))
            {
                return BadRequest("CompanyID is required.");
            }

            try
            {
                List<ProjectModel> objCompanyContactClass = await (from project in _context.Projects
                                                                   where project.CompanyId == CompanyID && project.RecEndDate == null && project.IsApproved == true
                                                                   orderby project.ProjectName ascending

                                                                   select new ProjectModel
                                                                   {
                                                                       ProjectId = project.ProjectId,
                                                                       ProjectName = project.ProjectName,
                                                                       ProjectDescription = project.ProjectDescription,
                                                                       ProjectStage = project.ProjectStage,
                                                                       ConstructionProject = project.ConstructionProject,
                                                                       ProjectStatus = project.ProjectStatus,
                                                                       CustomerReferenceNumber = string.IsNullOrEmpty(project.CustomerReferenceNumber) ? "NA" : project.CustomerReferenceNumber,
                                                                       City = project.City,
                                                                       GeographicalLocation = project.GeographicalLocation,
                                                                       Country = project.Country,
                                                                       BuildingType = project.BuildingType,
                                                                       ProjectRevision = project.ProjectRevision,
                                                                       CreatedDate = project.CreatedDate,
                                                                       LastUpdatedBy = project.LastUpdatedBy,
                                                                       CompanyID = project.CompanyId,
                                                                       //UserName = u.FirstName + " " + u.LastName,
                                                                       //CompanyName = c.CompanyName,
                                                                       ApprovalDate = project.ApprovalDate,
                                                                       IsApproved = project.IsApproved,
                                                                       IsArchived = project.IsArchived,
                                                                       Currency = project.Currency,
                                                                       ApprovedBy = project.ApprovedBy,
                                                                       RejectReason = project.Message

                                                                   }).ToListAsync();

                if (objCompanyContactClass != null)
                {
                    return Ok(objCompanyContactClass);
                }
                else
                {
                    return StatusCode(StatusCodes.Status404NotFound, "Company Contact not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetProjectsByCompanyID", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving Company contacts.");
            }
        }

        [HttpGet("GetCompanyContactsByCompanyID/{CompanyID}")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetCompanyContactsByCompanyID([FromRoute] string CompanyID)
        {
            if (string.IsNullOrWhiteSpace(CompanyID))
            {
                return BadRequest("CompanyID is required.");
            }

            try
            {
                List<CompanyContactDetails> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                            where companyContact.CompanyID == CompanyID && companyContact.RecEndDate == null && companyContact.IsActive == true

                                                                            orderby companyContact.ContactName ascending

                                                                            select new CompanyContactDetails
                                                                            {
                                                                                CompanyContactID = companyContact.CompanyContactID,
                                                                                CompanyID = companyContact.CompanyID,
                                                                                JobTitleID = companyContact.JobTitleID,
                                                                                ContactName = companyContact.ContactName,
                                                                                Address = companyContact.Address,
                                                                                CountryID = companyContact.CountryID,
                                                                                CountryCode = companyContact.CCLandlineNo1,
                                                                                CityID = companyContact.CityID,
                                                                                ZipCode = companyContact.ZipCode,
                                                                                CCLandlineNo1 = companyContact.CCLandlineNo1,
                                                                                LandlineNo1 = companyContact.LandlineNo1,
                                                                                CCLandlineNo2 = companyContact.CCLandlineNo2,
                                                                                LandlineNo2 = companyContact.LandlineNo2,
                                                                                CCMobileNo1 = companyContact.CCMobileNo1,
                                                                                MobileNo1 = companyContact.MobileNo1,
                                                                                CCMobileNo2 = companyContact.CCMobileNo2,
                                                                                MobileNo2 = companyContact.MobileNo2,
                                                                                EmailID = companyContact.EmailID.Trim(),
                                                                                IsActive = companyContact.IsActive,

                                                                            }).ToListAsync();


                if (objCompanyContactClass != null)
                {
                    return Ok(objCompanyContactClass);
                }
                else
                {
                    return StatusCode(StatusCodes.Status404NotFound, "Company Contact not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetCompanyContactsByCompanyID", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving Company contacts.");
            }
        }

        [HttpGet("GetCompanyContactByCompanyContactID")]
        public async Task<ActionResult<IEnumerable<CompanyContact>>> GetCompanyContactByCompanyContactID([FromQuery] GetID objGetIDClass)
        {
            try
            {
                List<CompanyContactDetails> objCompanyContactClass = await (from companyContact in _context.CompanyContact
                                                                            where companyContact.RecEndDate == null
                                                                            && companyContact.CompanyContactID == objGetIDClass.ID
                                                                            orderby companyContact.RecStartDate ascending

                                                                            select new CompanyContactDetails
                                                                            {
                                                                                Id = companyContact.CompanyContactID,
                                                                                CompanyContactID = companyContact.CompanyContactID,
                                                                                CompanyID = companyContact.CompanyID,
                                                                                JobTitleID = companyContact.JobTitleID,
                                                                                ContactName = companyContact.ContactName,
                                                                                Address = companyContact.Address,
                                                                                CountryID = companyContact.CountryID,
                                                                                CountryCode = companyContact.CCLandlineNo1,
                                                                                CityID = companyContact.CityID,
                                                                                ZipCode = companyContact.ZipCode,
                                                                                CCLandlineNo1 = companyContact.CCLandlineNo1,
                                                                                LandlineNo1 = companyContact.LandlineNo1,
                                                                                CCLandlineNo2 = companyContact.CCLandlineNo2,
                                                                                LandlineNo2 = companyContact.LandlineNo2,
                                                                                CCMobileNo1 = companyContact.CCMobileNo1,
                                                                                MobileNo1 = companyContact.MobileNo1,
                                                                                CCMobileNo2 = companyContact.CCMobileNo2,
                                                                                MobileNo2 = companyContact.MobileNo2,
                                                                                EmailID = companyContact.EmailID,
                                                                                IsActive = companyContact.IsActive
                                                                            }).ToListAsync();

                if (objCompanyContactClass != null)
                {
                    return Ok(objCompanyContactClass);
                }
                else
                {
                    return StatusCode(StatusCodes.Status404NotFound, "Company Contact not found.");
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("ViewCompanyContactDetailsByCompanyContactId", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, "Something went wrong while searching Company Contact details by CompanyContactID.");
            }
        }

       
        /// <param name="objSilverShoreDBContext"></param>
        /// <returns>CompanyContactID</returns>
        private async Task<string> GenerateCompanyContactID(SilverShoreDBContext objSilverShoreDBContext)
        {
            try
            {
                string strCompanyContactID;
                long count = 0;
                count = await objSilverShoreDBContext.CompanyContact.Select(u => u.CompanyContactID).Distinct().CountAsync();

                if (count != null && count != 0)
                {
                    long nextNumber = count + 1;
                    string nextStrNumber = nextNumber.ToString();
                    strCompanyContactID = string.Concat("CC", nextStrNumber.PadLeft(5, '0'));

                    if (await objSilverShoreDBContext.CompanyContact.Where(h => h.CompanyContactID == strCompanyContactID).AnyAsync())
                    {
                        count = await objSilverShoreDBContext.CompanyContact.Select(u => u.CompanyContactID).CountAsync();
                        nextNumber = count + 1;
                        nextStrNumber = nextNumber.ToString().PadLeft(5, '0');
                        return strCompanyContactID = string.Concat("CC", nextStrNumber);
                    }

                    return strCompanyContactID;
                }
                else
                { return strCompanyContactID = "CC00001"; }
            }
            catch (Exception ex)
            {
                //Common.Common.SendErrorToText("GenerateCompanyContactID", ex.Message);
                return string.Empty;
            }
        }

        

        [HttpGet("GeoLocationList")]
        public async Task<ActionResult<IEnumerable<string>>> GeoLocationList()
        {
            var data = await _context.GeographicalLocations.Where(d => d.RecEndDate == null).Select(s => s.Location).OrderBy(s => s).ToListAsync();
            return data;
        }

        [HttpGet("CountryList/{Location}")]
        public async Task<ActionResult<IEnumerable<string>>> CountryList(string Location)
        {
            var data = await _context.Countries.Where(s => s.Continent.Contains(Location) && s.RecEndDate == null).Select(s => s.CountryName).OrderBy(s => s).ToListAsync();
            return data;
        }

        [HttpGet("AllCountriesList")]
        public async Task<ActionResult> AllCountriesList()
        {
            var data = await _context.Countries.Where(s => s.RecEndDate == null).Select(s => new { s.CountryName, s.CountryMobileCode }).OrderBy(s => s.CountryName).ToListAsync();
            return Ok(data);
        }

        [HttpGet("CityList/{Country}")]
        public async Task<ActionResult<IEnumerable<string>>> CityList(string Country = "-")
        {
            List<string> data = new List<string>();
            try
            {
                if (Country == "-")
                {
                    data = await _context.Cities.Where(s => s.RecEndDate == null).Select(s => s.CityName).OrderBy(s => s).ToListAsync();
                }
                else
                {
                    data = await _context.Cities.Where(s => s.Country.Contains(Country) && s.RecEndDate == null).Select(s => s.CityName).OrderBy(s => s).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("CityList", ex.Message);
            }
            return data;
        }

        [HttpGet("GetCountryCode/{Country}")]
        public async Task<ActionResult<IEnumerable<string>>> GetCountryCode(string Country)
        {
            var countryCode = await _context.Countries
         .Where(s => s.CountryName.Contains(Country))
         .Select(s => s.CountryMobileCode)
         .FirstOrDefaultAsync();

            return Ok(countryCode);
        }

        [HttpGet("GetCurrencyList")]
        public async Task<ActionResult<IEnumerable<Currency>>> GetCurrencyList()
        {
            List<Currency> CurrencyList = new List<Currency>();
            try
            {
                CurrencyList = await _context.Currencies.Where(c => c.RecEndDate == null).OrderBy(s => s.CurrencyType).ToListAsync();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GetCurrencyList", ex.Message);
            }
            return CurrencyList;
        }

        [HttpPost("AddCompanyData/{FileName}/{Country}/{City}")]
        public async Task<IActionResult> AddCompanyData(string FileName, string Country = "", string City = "-")
        {
            try
            {

                string directoryPath = Path.Combine("C:\\ArchinetData");
                string filePath = Path.Combine(directoryPath, FileName);


                if (!Directory.Exists(directoryPath))
                {
                    return NotFound("The directory does not exist.");
                }
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("The file does not exist.");
                }


                string fileContent = await System.IO.File.ReadAllTextAsync(filePath);
                var lines = fileContent.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                Company objCompanyClass = null;
                string IndustryID = "";

                foreach (var line in lines)
                {
                    string trimmedLine = line.Trim();
                    if (trimmedLine.StartsWith("Type:"))
                    {
                        IndustryID = trimmedLine.Substring("Type:".Length).Trim().Split('#')[0].Trim();
                    }


                    else if (trimmedLine.StartsWith("Company:"))
                    {

                        if (objCompanyClass != null)
                        {
                            _context.Companies.Add(objCompanyClass);
                            await _context.SaveChangesAsync();
                        }

                        string strCompanyID = await GenerateCompanyID(_context);
                        objCompanyClass = new Company
                        {
                            CompanyId = strCompanyID,
                            Id = Guid.NewGuid(),
                            CountryID = Country,
                            CityID = City != "-" ? City : "",
                            CompanyName = trimmedLine.Substring("Company:".Length).Trim().Split('#')[0].Trim(),
                            RecStartDate = DateTime.Now,
                            RecEndDate = null,
                            IsActive = true,
                            CompanyDescription = "",
                            IndustryID = IndustryID,
                            Owner = "",
                            Address = "",
                            ZipCode = "",
                            CCLandlineNo1 = "",
                            LandlineNo1 = "",
                            CCLandlineNo2 = "",
                            LandlineNo2 = "",
                            CCMobileNo1 = "",
                            MobileNo1 = "",
                            CCMobileNo2 = "",
                            MobileNo2 = "",
                            URL = "",
                            CurrencyID = "",
                            GovernmentAgency = "",
                            AnnualRevenue = "",
                            NoteForCompetitor = "",
                            RecBy = "",
                            CompanyEmail = "",
                        };
                    }

                    else if (trimmedLine.StartsWith("Phone Number:") && objCompanyClass != null)
                    {

                        var OldPhoneNumber = trimmedLine.Substring("Phone Number:".Length).Trim();
                        var newGeneratedPhoneNumber = OldPhoneNumber.Split('#')[0].Trim();
                        var newGeneratedPhoneNumberPart = newGeneratedPhoneNumber.Split(' ');

                        var countryCode = newGeneratedPhoneNumberPart[0].Trim();
                        var mobileNumber = string.Join(" ", newGeneratedPhoneNumberPart.Skip(1)).Trim();
                        if (countryCode != "" && !countryCode.StartsWith("+"))
                        {
                            countryCode = "+" + countryCode;
                        }
                        mobileNumber = mobileNumber.Replace(" ", "");

                        objCompanyClass.CCLandlineNo1 = countryCode;
                        objCompanyClass.LandlineNo1 = mobileNumber;

                    }
                    else if (trimmedLine.StartsWith("Email:") && objCompanyClass != null)
                    {
                        objCompanyClass.CompanyEmail = trimmedLine.Substring("Email:".Length).Trim().Split('#')[0].Trim();

                    }

                    else if (trimmedLine.Contains("#"))
                    {
                        if (trimmedLine.StartsWith("Name") && trimmedLine.Contains("Title") && trimmedLine.Contains("Phone Number") && trimmedLine.Contains("Mobile") && trimmedLine.Contains("Email"))
                        {
                            continue;
                        }
                        var parts = trimmedLine.Split('#').Select(p => p.Trim()).ToArray();
                        if (parts.Length >= 5 && objCompanyClass != null)
                        {
                            var mobileParts = parts[3].Split(' ');
                            var mobilecountryCode = mobileParts[0].Trim();
                            var mobileNumber = string.Join(" ", mobileParts.Skip(1)).Trim();
                            if (mobilecountryCode != "" && !mobilecountryCode.StartsWith("+"))
                            {
                                mobilecountryCode = "+" + mobilecountryCode;
                            }
                            mobileNumber = mobileNumber.Replace(" ", "");

                            var landLineParts = parts[2].Split(' ');
                            var landlinecountryCode = landLineParts[0].Trim();
                            var landlineNumber = string.Join(" ", landLineParts.Skip(1)).Trim();

                            if (landlinecountryCode != "" && !landlinecountryCode.StartsWith("+"))
                            {
                                landlinecountryCode = "+" + landlinecountryCode;
                            }
                            landlineNumber = landlineNumber.Replace(" ", "");

                            string strCompanyContactID = await GenerateCompanyContactID(_context);

                            var objCompanyContactClass = new CompanyContact
                            {
                                Id = Guid.NewGuid(),
                                CompanyContactID = strCompanyContactID,
                                CompanyID = objCompanyClass.CompanyId,
                                ContactName = parts[0],
                                JobTitleID = parts[1],
                                LandlineNo1 = landlineNumber,
                                CCLandlineNo1 = landlinecountryCode,
                                MobileNo1 = mobileNumber,
                                CCMobileNo1 = mobilecountryCode,
                                EmailID = parts[4],
                                RecStartDate = DateTime.UtcNow,
                                RecEndDate = null,
                                IsActive = true,
                                CountryID = "",
                                CityID = "",
                                UserId = "",
                                Address = "",
                                ZipCode = "",
                                LandlineNo2 = "",
                                MobileNo2 = "",
                                CCMobileNo2 = "",
                                CCLandlineNo2 = "",
                            };

                            _context.CompanyContact.Add(objCompanyContactClass);
                            await _context.SaveChangesAsync();
                        }
                    }
                }

                if (objCompanyClass != null)
                {
                    _context.Companies.Add(objCompanyClass);
                    await _context.SaveChangesAsync();
                }

                return Ok("Companies Added successfully");
            }

            
            catch (Exception ex)
            {

                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }



       
    }

    public class GetCompanyFilterResponseModel
    {
        public int totalRecords { get; set; } = 0;
        public List<CompanyDetails> data { get; set; }
    }

    public class AddCompanyDetails
    {
       
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        public string? IndustryName { get; set; }
        public string? Owner { get; set; }
        public string? Address { get; set; }
        public string? CountryID { get; set; }
       
        public string? CityID { get; set; }
        public string? ZipCode { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? URL { get; set; }
        public string? CurrencyID { get; set; }
        public string? GovernmentAgency { get; set; }
        public string? AnnualRevenue { get; set; }
        public string? NoteForCompetitor { get; set; }
        public bool IsActive { get; set; }
        public string RecBy { get; set; }
        public string? CompanyEmail { get; set; }
    }

    public class UpdateCompanyDetails
    {
        public string CompanyID { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        public string? IndustryName { get; set; }
        public string? Owner { get; set; }
        public string? Address { get; set; }
        public string? CountryID { get; set; }
        public string? CityID { get; set; }
        public string? ZipCode { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? URL { get; set; }
        public string? CurrencyID { get; set; }
        public string? GovernmentAgency { get; set; }
        public string? AnnualRevenue { get; set; }
        public string? NoteForCompetitor { get; set; }
        public bool IsActive { get; set; }
        public string RecBy { get; set; }
        public string? CompanyEmail { get; set; }
    }

    public class IndustryDetail
    {
        public string IndustryID { get; set; }
        public string IndustryName { get; set; }
        public string IndustryDetails { get; set; }
        public bool IsActive { get; set; }
        public DateTime RecStartDate { get; set; }
        public string RecBy { get; set; }
    }

    public class CompanyContactDetails
    {
        public string Id { get; set; }
        public string CompanyContactID { get; set; }
        public string CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public string? JobTitleID { get; set; }
        
        public string? IndustryName { get; set; }
        public string? ContactName { get; set; }
        public string? Address { get; set; }
        public string? CountryID { get; set; }
        public string? CountryCode { get; set; }
        public string? CityID { get; set; }
        public string? ZipCode { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? EmailID { get; set; }
        public string? UserId { get; set; }
        public string? ProjectId { get; set; }
        public string? ProiectName { get; set; }
        public bool IsActive { get; set; }
        public string? RecBy { get; set; }
    }

    public class SearchByName
    {
        public string? userName { get; set; }
        public string name { get; set; }
        public string? jobTitle { get; set; }
        public string? email { get; set; }
        public string? ccMobile { get; set; }
        public string? mobileNo { get; set; }
    }

    public class ProjectModel
    {
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }
        public string ProjectStage { get; set; }
        public string ConstructionProject { get; set; }
        public string ProjectStatus { get; set; }
        public string GeographicalLocation { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string BuildingType { get; set; }
        public byte[]? ProjectImage { get; set; }
        public string? CustomerReferenceNumber { get; set; }
        public int ProjectRevision { get; set; }
        public DateTime CreatedDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string CompanyID { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsApproved { get; set; }
        public string? Currency { get; set; }
        public string? Price { get; set; }
        public string? ApprovedBy { get; set; }
        public string? RejectReason { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string UserName { get; set; }
        public string CompanyName { get; set; }
    }
    public class CompanyDetails
    {
        public string CompanyID { get; set; }
        public string? IndustryID { get; set; }
        public string CompanyName { get; set; }
        public string? CompanyDescription { get; set; }
        //  public string? IndustryName { get; set; }
        public string? Owner { get; set; }
        public string? Address { get; set; }
        public string? CountryID { get; set; }
        //public string? CountryCode { get; set; }
        public string? CityID { get; set; }
        public string? ZipCode { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? URL { get; set; }
        public string? CurrencyID { get; set; }
        public string? GovernmentAgency { get; set; }
        public string? AnnualRevenue { get; set; }
        public string? NoteForCompetitor { get; set; }
        public bool IsActive { get; set; }
        //public DateTime RecStartDate { get; set; }
        public string RecBy { get; set; }
        public string? CompanyEmail { get; set; }
    }

    public class GeneratePdfRequest
    {
        public string? CompanyName { get; set; }
        public string? IndustryName { get; set; }
        public string? ContactName { get; set; }
        public string? Project { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
    }

    public class ContactDetails
    {
        public string ContactName { get; set; }
        public string? JobTitleID { get; set; }
        public string? CountryID { get; set; }
        public string? CityID { get; set; }
        public string? MobileNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? EmailID { get; set; }
    }

    public class PdfContactHub
    {
        public string CompanyID { get; set; }
        public string CompanyName { get; set; }
        public string? IndustryID { get; set; }
        public string? Owner { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? CCLandlineNo1 { get; set; }
        public string? LandlineNo1 { get; set; }
        public string? CCLandlineNo2 { get; set; }
        public string? LandlineNo2 { get; set; }
        public string? CCMobileNo1 { get; set; }
        public string? MobileNo1 { get; set; }
        public string? CCMobileNo2 { get; set; }
        public string? MobileNo2 { get; set; }
        public string? URL { get; set; }
        public List<ContactDetails> Contacts { get; set; }
    }

    public class CompanyFilterRequestModel
    {
        public string CompanyName { get; set; } = "-";
        public string IndustryName { get; set; } = "-";
        public string ContactName { get; set; } = "-";
        public string Project { get; set; } = "-";
        public string Country { get; set; } = "-";
        public string City { get; set; } = "-";
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class ConstructionProjectRequest
    {
        public bool RetailFlag { get; set; }
    }

}
