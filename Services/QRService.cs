using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using QRCoder;
using AgricultureEquipmentRental.Interfaces;

namespace AgricultureEquipmentRental.Services;

public class QRService : IQRService
{
    private readonly IWebHostEnvironment _hostEnvironment;

    public QRService(IWebHostEnvironment hostEnvironment)
    {
        _hostEnvironment = hostEnvironment;
    }

    public string GenerateQRCodeImage(string payload, string fileName)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);

        string webRoot = !string.IsNullOrEmpty(_hostEnvironment.WebRootPath)
            ? _hostEnvironment.WebRootPath
            : Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        string uploadsFolder = Path.Combine(webRoot, "uploads", "qrcodes");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        string safeFileName = $"{fileName}_{Guid.NewGuid():N}.png";
        string filePath = Path.Combine(uploadsFolder, safeFileName);
        File.WriteAllBytes(filePath, qrCodeBytes);

        return $"/uploads/qrcodes/{safeFileName}";
    }

    public string GenerateQRCodeBase64(string payload)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);

        return $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";
    }
}
