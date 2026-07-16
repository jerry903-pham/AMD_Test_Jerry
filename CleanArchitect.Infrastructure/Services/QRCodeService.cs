using CleanArchitect.Application.Interfaces;
using QRCoder;

namespace CleanArchitect.Infrastructure.Services
{
    public class QRCodeService : IQRCodeService
    {
        public string Generate(string text)
        {
            using QRCodeGenerator generator = new();

            QRCodeData data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qr = new(data);

            //return qr.GetGraphic(20);
            var bytes = qr.GetGraphic(12);
            return Convert.ToBase64String(bytes);
        }
    }
}
