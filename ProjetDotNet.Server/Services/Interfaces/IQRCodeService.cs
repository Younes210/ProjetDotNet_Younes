namespace ProjetDotNet.Server.Services.Interfaces
{
    public interface IQRCodeService
    {
        string GenerateQRCode(string text);
        byte[] GenerateQRCodeBytes(string text);
    }
}