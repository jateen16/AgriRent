using System.Collections.Generic;
using System.Threading.Tasks;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Interfaces;

public interface INotificationService
{
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task<bool> MarkAsReadAsync(int notificationId, string userId);
    Task<bool> MarkAllAsReadAsync(string userId);
}
