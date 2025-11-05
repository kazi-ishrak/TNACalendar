using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Test_Calendar.DTOs;
using Test_Calendar.Services;

namespace Test_Calendar.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly ICalendarService _calendarService;
        private static readonly Dictionary<string, HashSet<string>> _userConnections = new();
        private static readonly Dictionary<string, HashSet<string>> _calendarGroups = new();

        public NotificationHub(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.Identity?.Name;
            if (!string.IsNullOrEmpty(userId))
            {
                lock (_userConnections)
                {
                    if (!_userConnections.ContainsKey(userId))
                        _userConnections[userId] = new HashSet<string>();
                    _userConnections[userId].Add(Context.ConnectionId);
                }
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.Identity?.Name;
            if (!string.IsNullOrEmpty(userId))
            {
                lock (_userConnections)
                {
                    if (_userConnections.ContainsKey(userId))
                    {
                        _userConnections[userId].Remove(Context.ConnectionId);
                        if (_userConnections[userId].Count == 0)
                            _userConnections.Remove(userId);
                    }
                }

                // Remove from all calendar groups
                lock (_calendarGroups)
                {
                    foreach (var calendarGroup in _calendarGroups.Where(cg => cg.Value.Contains(Context.ConnectionId)))
                    {
                        calendarGroup.Value.Remove(Context.ConnectionId);
                    }
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinCalendarGroup(string calendarId)
        {
            var userId = Context.User?.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
                throw new HubException("User not authenticated");

            // Validate user has access to calendar
            try
            {
                var userGuid = Guid.Parse(userId);
                await _calendarService.GetByIdAsync(Guid.Parse(calendarId));
                // Additional permission check could be added here
            }
            catch
            {
                throw new HubException("Unauthorized access to calendar");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, calendarId);

            lock (_calendarGroups)
            {
                if (!_calendarGroups.ContainsKey(calendarId))
                    _calendarGroups[calendarId] = new HashSet<string>();
                _calendarGroups[calendarId].Add(Context.ConnectionId);
            }
        }

        public async Task LeaveCalendarGroup(string calendarId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, calendarId);

            lock (_calendarGroups)
            {
                if (_calendarGroups.ContainsKey(calendarId))
                {
                    _calendarGroups[calendarId].Remove(Context.ConnectionId);
                    if (_calendarGroups[calendarId].Count == 0)
                        _calendarGroups.Remove(calendarId);
                }
            }
        }

        public async Task SendEventUpdate(string calendarId, EventResponseDto eventDto)
        {
            await Clients.Group(calendarId).SendAsync("EventUpdate", eventDto);
        }

        public async Task SendAttendeeUpdate(string calendarId, AttendeeResponseDto attendeeDto)
        {
            await Clients.Group(calendarId).SendAsync("AttendeeUpdate", attendeeDto);
        }

        public async Task SendCalendarUpdate(string calendarId, CalendarResponseDto calendarDto)
        {
            await Clients.Group(calendarId).SendAsync("CalendarUpdate", calendarDto);
        }

        public async Task SendUserNotification(string userId, string type, string message, object? data = null)
        {
            var currentUserId = Context.User?.Identity?.Name;
            if (currentUserId != userId)
                throw new HubException("Unauthorized to send notifications to other users");

            HashSet<string> connectionIds;
            lock (_userConnections)
            {
                connectionIds = _userConnections.ContainsKey(userId) ? new HashSet<string>(_userConnections[userId]) : new HashSet<string>();
            }

            foreach (var connectionId in connectionIds)
            {
                await Clients.Client(connectionId).SendAsync("UserNotification", type, message, data);
            }
        }

        // Legacy method for backward compatibility
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}