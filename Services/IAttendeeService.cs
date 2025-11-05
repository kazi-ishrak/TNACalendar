using System;
using System.Threading.Tasks;
using Test_Calendar.DTOs;

namespace Test_Calendar.Services
{
    public interface IAttendeeService
    {
        Task<AttendeeResponseDto> GetByIdAsync(Guid id);
        Task UpdateRsvpAsync(Guid attendeeId, RsvpUpdateDto rsvpUpdateDto);
    }
}