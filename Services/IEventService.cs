using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Test_Calendar.DTOs;

namespace Test_Calendar.Services
{
    public interface IEventService
    {
        Task<EventResponseDto> CreateAsync(Guid userId, EventCreateDto eventCreateDto);
        Task<EventResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<EventResponseDto>> GetByCalendarIdAsync(Guid calendarId);
        Task<IEnumerable<EventResponseDto>> GetByDateRangeAsync(Guid calendarId, DateTime startDate, DateTime endDate);
        Task<EventResponseDto> UpdateAsync(Guid id, EventUpdateDto eventUpdateDto);
        Task DeleteAsync(Guid id);
        Task AddAttendeeAsync(Guid eventId, AttendeeCreateDto attendeeCreateDto);
        Task RemoveAttendeeAsync(Guid eventId, Guid userId);
    }
}