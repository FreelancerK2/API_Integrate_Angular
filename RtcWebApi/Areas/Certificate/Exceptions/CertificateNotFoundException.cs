namespace RtcWebApi.Areas.Certificate.Exceptions
{
    public class CertificateNotFoundException : Exception
    {
        public CertificateNotFoundException(string message) : base(message) { }
    }
}
