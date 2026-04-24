using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace SourceCode.Helper
{
    public interface IPdfService
    {
        byte[] GeneratePdf(List<Dictionary<string, string>> data, List<string> headers);
    }

    public class PdfHelper:IPdfService
    {
        public byte[] GeneratePdf(List<Dictionary<string, string>> data, List<string> headers)
        {
            using var stream = new MemoryStream();

            var writer = new PdfWriter(stream);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf, PageSize.A4.Rotate());

            var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // ===== TITLE =====
            document.Add(new Paragraph("Inspection Record")
                .SetFont(boldFont)
                .SetFontSize(14)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

            document.Add(new Paragraph("Asset Inspection")
                .SetFont(boldFont)
                .SetFontSize(12)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

            document.Add(new Paragraph("\n"));

            // ===== HEADER TABLE  =====
            Table headerTable = new Table(4).UseAllAvailableWidth();

            // Row 1
            headerTable.AddCell(GetCell("Inspection Name:", boldFont));
            headerTable.AddCell(GetCell("Asset Inspection Report", normalFont));
            headerTable.AddCell(GetCell("Inspection Date:", boldFont));
            headerTable.AddCell(GetCell(DateTime.Now.ToString("dd-MM-yyyy"), normalFont));

            // Row 2
            headerTable.AddCell(GetCell("Inspector Name:", boldFont));
            headerTable.AddCell(GetCell("", normalFont)); 
            headerTable.AddCell(GetCell("Status:", boldFont));
            headerTable.AddCell(GetCell("", normalFont)); 

            document.Add(headerTable);

            document.Add(new Paragraph("\n"));

            // ===== MAIN TABLE =====
            Table table = new Table(headers.Count).UseAllAvailableWidth();

            // HEADER ROW
            foreach (var header in headers)
            {
                table.AddHeaderCell(
                    new Cell().Add(new Paragraph(header)
                        .SetFont(boldFont)
                        .SetFontSize(11))
                    .SetBorder(new iText.Layout.Borders.SolidBorder(1))
                );
            }

            // DATA ROWS
            foreach (var row in data)
            {
                foreach (var header in headers)
                {
                    table.AddCell(
                        new Cell().Add(new Paragraph(row.ContainsKey(header) ? row[header] : "-")
                            .SetFont(normalFont)
                            .SetFontSize(10))
                        .SetBorder(new iText.Layout.Borders.SolidBorder(1))
                    );
                }
            }

            document.Add(table);

            document.Add(new Paragraph("\n"));

            // ===== FOOTER =====
            Table footer = new Table(2).UseAllAvailableWidth();

            footer.AddCell(GetCell("Prepared By", boldFont));
            footer.AddCell(GetCell("Checked By", boldFont));

            footer.AddCell(GetCell("QC Inspector", normalFont));
            footer.AddCell(GetCell("QA Engineer", normalFont));

            document.Add(footer);

            document.Close();

            return stream.ToArray();
        }

        private Cell GetCell(string text, PdfFont font)
        {
            return new Cell()
                .Add(new Paragraph(text).SetFont(font).SetFontSize(10))
                .SetBorder(new iText.Layout.Borders.SolidBorder(1))
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT);
        }
    }
}
