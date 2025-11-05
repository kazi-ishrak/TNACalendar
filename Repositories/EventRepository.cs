using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Test_Calendar.Data;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public class EventRepository : Repository<Event>, IEventRepository
    {
        public EventRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Event>> GetEventsByCalendarIdAsync(Guid calendarId)
        {
            return await _context.Events
                .Where(e => e.CalendarId == calendarId)
                .Include(e => e.Attendees)
                .Include(e => e.RecurrenceRule)
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> GetEventsByDateRangeAsync(Guid calendarId, DateTime startDate, DateTime endDate)
        {
            return await _context.Events
                .Where(e => e.CalendarId == calendarId &&
                           e.StartDateTime >= startDate &&
                           e.EndDateTime <= endDate)
                .Include(e => e.Attendees)
                .Include(e => e.RecurrenceRule)
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> GetEventsByUserIdAsync(Guid userId)
        {
            return await _context.Events
                .Where(e => e.CreatedById == userId)
                .Include(e => e.Attendees)
                .Include(e => e.RecurrenceRule)
                .ToListAsync();
        }

        public async Task<IEnumerable<Event>> GetEventsRequiringRemindersAsync(DateTime fromTime, DateTime toTime)
        {
            return await _context.Events
                .Where(e => e.StartDateTime >= fromTime && e.StartDateTime <= toTime)
                .Include(e => e.Attendees.Where(a => a.Status == AttendeeStatus.Accepted))
                .Include(e => e.CreatedBy)
                .ToListAsync();
        }
    }
}