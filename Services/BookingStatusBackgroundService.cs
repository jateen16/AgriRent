using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using AgricultureEquipmentRental.Interfaces;

namespace AgricultureEquipmentRental.Services;

public class BookingStatusBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BookingStatusBackgroundService> _logger;

    public BookingStatusBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<BookingStatusBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BookingStatusBackgroundService started. Monitoring rental dates for InUse and Completed transitions.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
                await bookingService.SyncBookingStatusesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during background booking status synchronization.");
            }

            // Check every 60 seconds
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("BookingStatusBackgroundService stopped.");
    }
}
