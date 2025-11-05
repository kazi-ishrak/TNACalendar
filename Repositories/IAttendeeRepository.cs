using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public interface IAttendeeRepository : IRepository<Attendee>
    {
        Task<IEnumerable<Attendee>> GetAttendeesByEventIdAsync(Guid eventId);
        Task<Attendee?> GetAttendeeByEventAndUserIdAsync(Guid eventId, Guid userId);
    }
}