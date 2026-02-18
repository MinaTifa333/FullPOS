    using DinkToPdf;
    using DinkToPdf.Contracts;
    using System.Drawing.Printing;
using PaperKind = DinkToPdf.PaperKind;


namespace FullPos.Services.Export
{


    public class PDFExportService
    {
        private readonly IConverter _converter;

        public PDFExportService(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] GenerateCustomerInvoiceReportPdf(string htmlContent)
        {
            var doc = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10 },
                },
                Objects = {
                new ObjectSettings
                {
                    HtmlContent = htmlContent,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
            };

            return _converter.Convert(doc);
        }
    }

}
