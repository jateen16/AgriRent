namespace AgricultureEquipmentRental.Interfaces;

public interface IQRService
{
    string GenerateQRCodeImage(string payload, string fileName);
    string GenerateQRCodeBase64(string payload);
}
