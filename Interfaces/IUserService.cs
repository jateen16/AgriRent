using System.Collections.Generic;
using System.Threading.Tasks;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Interfaces;

public interface IUserService
{
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<IEnumerable<ApplicationUser>> GetAllAsync();
    Task<IEnumerable<ApplicationUser>> GetByRoleAsync(string roleName);
    Task<bool> ToggleActiveAsync(string id);
    Task<bool> VerifyUserAsync(string id, bool isVerified);
}
