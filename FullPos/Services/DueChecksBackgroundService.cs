using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace FullPos.Services
{
    public class DueChecksBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DueChecksBackgroundService> _logger;

        public DueChecksBackgroundService(IServiceProvider serviceProvider, ILogger<DueChecksBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var checkService = scope.ServiceProvider.GetRequiredService<CheckService>();
                    var checkNotificationService = scope.ServiceProvider.GetRequiredService<CheckNotificationService>();

                    var checks = await checkService.GetChecksAsync();

                    var dueChecks = checks
                        .Where(c => !c.IsPaid && c.ChequeDueDate.HasValue)
                        .Where(c =>
                        {
                            var dueDate = c.ChequeDueDate.Value.ToDateTime(new TimeOnly(0, 0));
                            return dueDate >= DateTime.Today && dueDate <= DateTime.Today.AddDays(7);
                        })
                        .ToList();

                    if (dueChecks.Any())
                    {
                        var notification = new DueCheckNotification
                        {
                            DueChecksCount = dueChecks.Count,
                            DueChecksTotal = dueChecks.Sum(c => c.Amount)
                        };

                        checkNotificationService.NotifyDueCheck(notification);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in DueChecksBackgroundService");
                }

                // تحقق كل 5 دقائق (يمكن تعديل المدة)
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}