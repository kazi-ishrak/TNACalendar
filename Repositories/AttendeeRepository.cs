using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Test_Calendar.Data;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public class AttendeeRepository : Repository<Attendee>, IAttendeeRepository
    {
        public AttendeeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Attendee>> GetAttendeesByEventIdAsync(Guid eventId)
        {
            return await _context.Attendees
                .Where(a => a.EventId == eventId)
                .Include(a => a.User)
                .ToListAsync();
        }

        public async Task<Attendee?> GetAttendeeByEventAndUserIdAsync(Guid eventId, Guid userId)
        {
            return await _context.Attendees
                .FirstOrDefaultAsync(a => a.EventId == eventId && a.UserId == userId);
        }
    }
}