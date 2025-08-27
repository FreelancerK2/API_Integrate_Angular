using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using RtcWebApi.Areas.Certificate.Enums;
using RtcWebApi.Areas.Certificate.Exceptions;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Certificate.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly RtcWebApiDbContext _context;
        private string localAppData;
        private string certificatesFolder;

        public CertificateService(RtcWebApiDbContext context)
        {
            _context = context;
            localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            certificatesFolder = Path.Combine(localAppData, "RtcWebApi", "certificates");
        }

        public async Task<List<Models.Certificate>> GetCertificatesAsync()
        {
            return await _context.Certificates.ToListAsync();
        }

        public async Task<Models.Certificate> GenerateCertificateAsync(CreateCertificateDto dto)
        {
            var certificate = new Models.Certificate
            {
                StudentName = dto.StudentName,
                CourseName = dto.CourseName,
                CompletedDate = dto.CompletedDate,
                TemplateId = dto.TemplateId,
            };
            certificate.FilePath = $"{certificate.GeneratedAt:yyyyMMddHHmmss} certificate_{certificate.StudentName}_{certificate.CourseName}.pdf";

            var template = _context.CertificateTemplates.Find(dto.TemplateId);
            if (template == null)
            {
                throw new TemplateNotFoundException("Certificate template not found.");
            }

            _context.Certificates.Add(certificate);
            await _context.SaveChangesAsync();

            var document = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Margin(50);

                    if (!string.IsNullOrWhiteSpace(template.ImagePath) && File.Exists(template.ImagePath))
                    {
                        page.Background().Image(template.ImagePath).FitUnproportionally();
                    }

                    switch (template.PaperSize)
                    {
                        case PaperSizeType.Tabloid:
                            BuildTabloidLayout(page, certificate);
                            break;

                        case PaperSizeType.A4:
                            BuildA4Layout(page, certificate);
                            break;

                        default:
                            throw new InvalidOperationException("Unsupported paper size.");
                    }

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span($"Generated on {certificate.GeneratedAt:MMMM dd, yyyy HH:mm}")
                                .FontSize(10)
                                .FontColor(Colors.Grey.Medium);
                        });
                });
            });

            if (!Directory.Exists(certificatesFolder))
                Directory.CreateDirectory(certificatesFolder);
            var fullFilePath = Path.Combine(certificatesFolder, certificate.FilePath);

            document.GeneratePdf(fullFilePath);

            return certificate;
        }
        
        public Task<byte[]> DownloadCertificateAsync(int id)
        {
            var certificate = _context.Certificates.Find(id);
            if (certificate == null)
            {
                return Task.FromResult(Array.Empty<byte>());
            }

            byte[]? fileBytes = null;
            if (certificate != null)
            {
                var fullFilePath = Path.Combine(certificatesFolder, certificate.FilePath);

                if (File.Exists(fullFilePath))
                {
                    fileBytes = File.ReadAllBytes(fullFilePath);
                }
            }
            if (fileBytes == null)
            {
                fileBytes = Array.Empty<byte>();
            }

            return Task.FromResult(fileBytes);
        }
        public Task<bool> SendCertificateAsync(int id, string email)
        {
            var certificate = _context.Certificates.Find(id);
            if (certificate == null)
            {
                return Task.FromResult(false);
            }
            // send email...

            return Task.FromResult(true);
        }

        public Task<bool> DeleteCertificateAsync(int id)
        {
            var certificate = _context.Certificates.Find(id);
            if (certificate == null)
            {
                return Task.FromResult(false);
            }

            _context.Certificates.Remove(certificate);
            _context.SaveChanges();

            var fullFilePath = Path.Combine(certificatesFolder, certificate.FilePath);
            if (File.Exists(fullFilePath))
            {
                File.Delete(fullFilePath);
            }

            return Task.FromResult(true);
        }



        private void BuildA4Layout(PageDescriptor page, Models.Certificate certificate)
        {
            page.Size(PageSizes.A4);

            page.Content()
                .AlignMiddle()
                .Column(column =>
                {
                    column.Spacing(25);

                    var style = new TextStyle
                    {
                        IntroFontSize = 20,
                        NameFontSize = 30,
                        BodyFontSize = 18,
                        CourseFontSize = 24,
                        DateFontSize = 16,
                        PaddingTop = 50,
                        PaddingBottom = 50,
                        LineThickness = 0
                    };

                    AddCertificateContent(column, certificate, style);
                });
        }

        private void BuildTabloidLayout(PageDescriptor page, Models.Certificate certificate)
        {
            page.Size(PageSizes.Tabloid);
            page.MarginHorizontal(100);

            page.Content()
                .AlignMiddle()
                .Column(column =>
                {
                    column.Spacing(30);

                    var style = new TextStyle
                    {
                        IntroFontSize = 35,
                        NameFontSize = 45,
                        BodyFontSize = 30,
                        CourseFontSize = 35,
                        DateFontSize = 31,
                        PaddingTop = 50,
                        PaddingBottom = 50,
                        LineThickness = 0
                    };

                    AddCertificateContent(column, certificate, style);
                });
        }

        private void AddCertificateContent(ColumnDescriptor column, Models.Certificate certificate, TextStyle style)
        {
            column.Item().AlignCenter().Text("This certificate is awarded to")
                .FontSize(style.IntroFontSize);

            column.Item().AlignCenter().Text(certificate.StudentName)
                .FontSize(style.NameFontSize)
                .Bold()
                .FontColor(Colors.Black);

            column.Item().AlignCenter().Text("for successfully completing")
                .FontSize(style.BodyFontSize);

            column.Item().AlignCenter().Text(certificate.CourseName)
                .FontSize(style.CourseFontSize)
                .Bold();

            column.Item().AlignCenter().Text($"on {certificate.GeneratedAt:MMMM dd, yyyy}")
                .FontSize(style.DateFontSize)
                .Italic();

            column.Item().PaddingTop(style.PaddingTop).PaddingBottom(style.PaddingBottom)
                .LineHorizontal(style.LineThickness)
                .LineColor(Colors.Grey.Medium);
        }

        private class TextStyle
        {
            public float IntroFontSize { get; set; }
            public float NameFontSize { get; set; }
            public float BodyFontSize { get; set; }
            public float CourseFontSize { get; set; }
            public float DateFontSize { get; set; }
            public float PaddingTop { get; set; }
            public float PaddingBottom { get; set; }
            public float LineThickness { get; set; }
        }
    }
}
