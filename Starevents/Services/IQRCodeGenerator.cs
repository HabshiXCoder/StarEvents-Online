namespace Starevents.Services
{
    // c. ABSTRACTION: QR generation contract.
    public interface IQRCodeGenerator
    {
        string GenerateQRCode(string content, string savePath);
    }
}