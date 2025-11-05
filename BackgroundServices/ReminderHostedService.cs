using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Test_Calendar.Hubs;
using Test_Calendar.Models;
using Test_Calendar.Repositories;
using Test_Calendar.Services;

namespace Test_Calendar.BackgroundServices
{
    public class ReminderHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReminderHostedService> _logger;
        private readonly TimeSpan _checkInterval;

        public ReminderHostedService(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            ILogger<ReminderHostedService> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;

            var checkIntervalMinutes = _configuration.GetValue<int>("ReminderSettings:CheckIntervalMinutes", 5);
            _checkInterval = TimeSpan.FromMinutes(checkIntervalMinutes);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ReminderHostedService is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessRemindersAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing reminders.");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("ReminderHostedService is stopping.");
        }

        private async Task ProcessRemindersAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();
            var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();

            var reminderWindows = _configuration.GetSection("ReminderSettings:ReminderWindows")
                .GetChildren()
                .Select(x => TimeSpan.FromMinutes(int.Parse(x.Value)))
                .ToList();

            var now = DateTime.UtcNow;
            var maxReminderWindow = reminderWindows.Max();
            var fromTime = now;
            var toTime = now.Add(maxReminderWindow);

            var events = await eventRepository.GetEventsRequiringRemindersAsync(fromTime, toTime);

            int reminderCount = 0;
            int errorCount = 0;

            foreach (var eventItem in events)
            {
                try
                {
                    var timeUntilEvent = eventItem.StartDateTime - now;

                    // Check if this event needs a reminder at this time
                    var applicableWindows = reminderWindows.Where(w => timeUntilEvent <= w && timeUntilEvent > w.Subtract(_checkInterval)).ToList();

                    if (applicableWindows.Any())
                    {
                        // Send reminders to accepted attendees and event creator
                        var recipients = eventItem.Attendees.Where(a => a.Status == AttendeeStatus.Accepted)
                            .Select(a => a.UserId.ToString())
                            .ToList();

                        if (eventItem.CreatedById.HasValue && !recipients.Contains(eventItem.CreatedById.Value.ToString()))
                        {
                            recipients.Add(eventItem.CreatedById.Value.ToString());
                        }

                        foreach (var userId in recipients)
                        {
                            try
                            {
                                var reminderData = new
                                {
                                    EventId = eventItem.Id,
                                    Title = eventItem.Title,
                                    StartDateTime = eventItem.StartDateTime,
                                    Location = eventItem.Location,
                                    TimeUntilEvent = timeUntilEvent.TotalMinutes
                                };

                                await hubContext.Clients.User(userId).SendAsync("Reminder", reminderData);
                                reminderCount++;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to send reminder to user {UserId} for event {EventId}", userId, eventItem.Id);
                                errorCount++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing reminder for event {EventId}", eventItem.Id);
                    errorCount++;
                }
            }

            if (reminderCount > 0 || errorCount > 0)
            {
                _logger.LogInformation("Reminder processing completed. Sent {ReminderCount} reminders with {ErrorCount} errors.", reminderCount, errorCount);
            }
        }
    }
}