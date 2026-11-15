using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace AgricultureEquipmentRental.Interfaces;

public interface IFileService
{
    Task<string> SaveFileAsync(IFormFile file, string subFolder);
    void DeleteFile(string relativePath);
}
