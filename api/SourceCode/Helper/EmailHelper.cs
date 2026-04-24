using Microsoft.AspNetCore.Mvc;
using MimeKit;
using SourceCode.Controllers;
using SourceCode.Models.Project;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace SourceCode.Helper
{
    public class EmailHelper
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPassword;
        private readonly string _fromEmail;
        private readonly string _bccEmail;
        private readonly IConfiguration _configuration;
        bool productionFlag = true;
        public EmailHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public EmailHelper()
        {
            var configuration = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json")
                        .Build();

            productionFlag = configuration.GetValue<bool>("ProductionFlag");
            if (productionFlag)
            //production flag is true
            {
                //_smtpHost = "relay.ports.email";
                //_smtpPort = 587;
                //_smtpUser = "noreply@archinet.ae";
                //_smtpPassword = "oeghvhMA4G9xfYPIttezwR494J33fX0CNQ43tHbU";
                //_fromEmail = "noreply@archinet.ae";
                //_bccEmail = "archinet@silvershoreonline.com";
                _smtpHost = "smtppro.zoho.in";
                _smtpPort = 587;
                _smtpUser = "sourabh.devadkar@neilsoft.com";
                _smtpPassword = "tudC6gNCQA3b";
                _fromEmail = "sourabh.devadkar@neilsoft.com";
                _bccEmail = "shravani.shete@neilsoft.com";
            }
           //production flag is false
            else
            {
                _smtpHost = "smtppro.zoho.in";
                _smtpPort = 587;
                _smtpUser = "sourabh.devadkar@neilsoft.com";
                _smtpPassword = "tudC6gNCQA3b";
                _fromEmail = "sourabh.devadkar@neilsoft.com";
                _bccEmail = "shravani.shete@neilsoft.com";
            }
        }

        public async Task SendEmailAsync(string[] toEmails, string subject, string body, bool externalMail = false, string[] attachmentPaths = null, string projectId = null, string ccMail = null, string bccMail = null)
        {
            try
            {
                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                message.From = new MailAddress(_fromEmail);
                if (externalMail)
                {
                    foreach (var email in toEmails)
                    {
                        message.To.Add(new MailAddress(email));
                    }
                }
                else
                {
                    message.To.Add(new MailAddress(_fromEmail));
                    foreach (var email in toEmails)
                    {
                        message.Bcc.Add(new MailAddress(email));
                    }
                }

                if (!string.IsNullOrWhiteSpace(ccMail))
                {
                    string[] ccMails = ccMail.Split(',');
                    foreach (string ccmail in ccMails)
                    {
                        message.CC.Add(new MailAddress(ccmail));
                    }
                }

                if (!string.IsNullOrWhiteSpace(bccMail))
                {
                    string[] bccMails = bccMail.Split(',');
                    foreach (string bccmail in bccMails)
                    {
                        message.Bcc.Add(new MailAddress(bccmail));
                    }
                }

                foreach (var path in attachmentPaths ?? Array.Empty<string>())
                {
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        var attachment = new Attachment(path);
                        string customFileName = $"{projectId}_Quotation.pdf";
                        attachment.Name = customFileName;
                        message.Attachments.Add(attachment);
                    }
                }
                message.Bcc.Add(new MailAddress(_bccEmail));
                message.Subject = subject;
                message.IsBodyHtml = true;
                message.Body = body;
                smtp.Port = _smtpPort;
                smtp.Host = _smtpHost;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                try
                {
                    if (productionFlag)
                    {
                        smtp.Send(message);
                    }
                }
                catch (Exception ex)
                {
                    LogWriteController.SendErrorToText("Send Mail", ex.Message);
                }
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("SendMail", ex.Message);
            }
        }

        //Send Email for release quotation not send through email by application
        public string GenerateQuotationHtmlTable(IEnumerable<dynamic> quotations)
        {
            try
            {
                // Get logo as base64
                string pathToFile = Path.Combine(Directory.GetCurrentDirectory(), "Assets//Images");
                string file = Path.Combine(pathToFile, "Archinet_Logo2711.png");
                string base64Image = "";
                if (File.Exists(file))
                {
                    byte[] imageBytes = File.ReadAllBytes(file);
                    base64Image = Convert.ToBase64String(imageBytes);
                }

                var html = new StringBuilder();

                html.Append("<p style='font-size:16px; font-family:Calibri; color:#333;'>Hi there,</p>");
                html.Append("<p style='font-size:16px; font-family:Calibri; color:#333;'>");
                html.Append("Below is the list of quotations that have been released but not yet emailed to the users. ");
                html.Append("Please send these quotations and update their status in the Archinet application accordingly. ");
                html.Append("</p>");

                // Table header
                html.Append("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse; font-family:Calibri; font-size:14px;'>");
                html.Append("<tr style='background-color:#f2f2f2;'>");
                html.Append("<th>Project Name</th>");
                html.Append("<th>Quotation No</th>");
                html.Append("<th>Company</th>");
                html.Append("<th>Quotation By</th>");
                html.Append("<th>Quotation Date</th>");
                html.Append("</tr>");

                // Table rows
                if (quotations != null && quotations.Any())
                {
                    foreach (var q in quotations)
                    {
                        html.Append("<tr>");
                        html.Append($"<td>{q.projectName ?? ""}</td>");
                        html.Append($"<td>{q.quotationNo ?? ""}</td>");
                        html.Append($"<td>{q.company ?? ""}</td>");
                        html.Append($"<td>{q.quotationByName ?? ""}</td>");
                        html.Append($"<td>{(q.quotationDate != null ? ((DateTime)q.quotationDate).ToString("yyyy-MM-dd") : "")}</td>");
                        html.Append("</tr>");
                    }
                }
                else
                {
                    html.Append("<tr><td colspan='5' style='text-align:center; color:gray;'>No quotations available.</td></tr>");
                }
                html.Append("</table>");

                // Closing regards
                html.Append("<p style='font-size:16px; font-family:Calibri; color:#333;'>");
                html.Append("Best Regards,<br>");
                html.Append("The Archinet<span style='font-size:20px; font-family:Calibri; color:#333;'>®</span> Team");
                html.Append("</p>");

                // Logo image
                if (!string.IsNullOrEmpty(base64Image))
                {
                    html.Append($"<img src='data:image/png;base64,{base64Image}' alt='Archinet Logo' style='width:150px;' />");
                }

                return html.ToString();
            }
            catch (Exception ex)
            {
                LogWriteController.SendErrorToText("GenerateQuotationHtmlTable", ex.Message);
                return "<p style='font-size:16px;font-family:Calibri;color:gray;'>An error occurred while generating the quotation table. Please contact support.</p>";
            }
        }

        //Send Thank You Email For Reading Plugin Guidelines
        public async Task SendEmailAsyncForReadingPluginGuideLines(string email, string subject, string body)
        {
            await SendEmailAsync(
                new string[] { email }, subject, body, externalMail: true
            );
        }
    }
}