using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Test_Calendar.Data;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public class CalendarRepository : Repository<Calendar>, ICalendarRepository
    {
        public CalendarRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Calendar>> GetCalendarsByUserIdAsync(Guid userId)
        {
            return await _context.Calendars
                .Where(c => c.OwnerId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Calendar>> GetSharedCalendarsByUserIdAsync(Guid userId)
        {
            return await _context.Calendars
                .Include(c => c.Shares)
                .Where(c => c.Shares.Any(s => s.SharedWithUserId == userId))
                .ToListAsync();
        }

        public async Task<bool> IsCalendarSharedWithUserAsync(Guid calendarId, Guid userId)
        {
            return await _context.CalendarShares
                .AnyAsync(cs => cs.CalendarId == calendarId && cs.SharedWithUserId == userId);
        }
    }
}