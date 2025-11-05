using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public interface IEventRepository : IRepository<Event>
    {
        Task<IEnumerable<Event>> GetEventsByCalendarIdAsync(Guid calendarId);
        Task<IEnumerable<Event>> GetEventsByDateRangeAsync(Guid calendarId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Event>> GetEventsByUserIdAsync(Guid userId);
        Task<IEnumerable<Event>> GetEventsRequiringRemindersAsync(DateTime fromTime, DateTime toTime);
    }
}