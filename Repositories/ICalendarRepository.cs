using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test_Calendar.Models;

namespace Test_Calendar.Repositories
{
    public interface ICalendarRepository : IRepository<Calendar>
    {
        Task<IEnumerable<Calendar>> GetCalendarsByUserIdAsync(Guid userId);
        Task<IEnumerable<Calendar>> GetSharedCalendarsByUserIdAsync(Guid userId);
        Task<bool> IsCalendarSharedWithUserAsync(Guid calendarId, Guid userId);
    }
}