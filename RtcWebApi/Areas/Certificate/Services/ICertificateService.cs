namespace RtcWebApi.Areas.Certificate.Services
{
    public interface ICertificateService
    {
        Task<List<Models.Certificate>> GetCertificatesAsync();
        Task<Models.Certificate> GenerateCertificateAsync(CreateCertificateDto dto);
        Task<byte[]> DownloadCertificateAsync(int id);
        Task<bool> SendCertificateAsync(int id, string email);
        Task<bool> DeleteCertificateAsync(int id);
    }
}
