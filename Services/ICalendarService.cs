using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test_Calendar.DTOs;

namespace Test_Calendar.Services
{
    public interface ICalendarService
    {
        Task<CalendarResponseDto> CreateAsync(Guid userId, CalendarCreateDto calendarCreateDto);
        Task<CalendarResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<CalendarResponseDto>> GetByUserIdAsync(Guid userId);
        Task<CalendarResponseDto> UpdateAsync(Guid id, CalendarCreateDto calendarUpdateDto);
        Task DeleteAsync(Guid id);
        Task ShareAsync(Guid calendarId, CalendarShareDto shareDto);
    }
}