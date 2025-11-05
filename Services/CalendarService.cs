using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Test_Calendar.DTOs;
using Test_Calendar.Hubs;
using Test_Calendar.Models;
using Test_Calendar.Repositories;

namespace Test_Calendar.Services
{
    public class CalendarService : ICalendarService
    {
        private readonly ICalendarRepository _calendarRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext;

        public CalendarService(ICalendarRepository calendarRepository, IUserRepository userRepository, IMapper mapper, IHubContext<NotificationHub> hubContext)
        {
            _calendarRepository = calendarRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<CalendarResponseDto> CreateAsync(Guid userId, CalendarCreateDto calendarCreateDto)
        {
            var calendar = _mapper.Map<Calendar>(calendarCreateDto);
            calendar.OwnerId = userId;
            calendar.UpdatedAt = DateTime.UtcNow;

            await _calendarRepository.AddAsync(calendar);

            var createdCalendar = await _calendarRepository.GetByIdAsync(calendar.Id);
            var calendarDto = _mapper.Map<CalendarResponseDto>(createdCalendar);

            // Broadcast calendar creation to owner's group
            await _hubContext.Clients.Group(calendar.Id.ToString()).SendAsync("CalendarUpdate", calendarDto);

            return calendarDto;
        }

        public async Task<CalendarResponseDto> GetByIdAsync(Guid id)
        {
            var calendar = await _calendarRepository.GetByIdAsync(id);
            if (calendar == null)
                throw new KeyNotFoundException("Calendar not found");

            return _mapper.Map<CalendarResponseDto>(calendar);
        }

        public async Task<IEnumerable<CalendarResponseDto>> GetByUserIdAsync(Guid userId)
        {
            var calendars = await _calendarRepository.GetCalendarsByUserIdAsync(userId);
            var sharedCalendars = await _calendarRepository.GetSharedCalendarsByUserIdAsync(userId);

            var allCalendars = calendars.Concat(sharedCalendars);
            return _mapper.Map<IEnumerable<CalendarResponseDto>>(allCalendars);
        }

        public async Task<CalendarResponseDto> UpdateAsync(Guid id, CalendarCreateDto calendarUpdateDto)
        {
            var calendar = await _calendarRepository.GetByIdAsync(id);
            if (calendar == null)
                throw new KeyNotFoundException("Calendar not found");

            _mapper.Map(calendarUpdateDto, calendar);
            calendar.UpdatedAt = DateTime.UtcNow;

            await _calendarRepository.UpdateAsync(calendar);

            var updatedCalendarDto = _mapper.Map<CalendarResponseDto>(calendar);

            // Broadcast calendar update to calendar group
            await _hubContext.Clients.Group(calendar.Id.ToString()).SendAsync("CalendarUpdate", updatedCalendarDto);

            return updatedCalendarDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            var calendar = await _calendarRepository.GetByIdAsync(id);
            if (calendar == null)
                throw new KeyNotFoundException("Calendar not found");

            await _calendarRepository.DeleteAsync(calendar);
        }

        public async Task ShareAsync(Guid calendarId, CalendarShareDto shareDto)
        {
            var calendar = await _calendarRepository.GetByIdAsync(calendarId);
            if (calendar == null)
                throw new KeyNotFoundException("Calendar not found");

            var user = await _userRepository.GetByEmailAsync(shareDto.SharedWithEmail);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            // TODO: Implement CalendarShare logic
            // This would involve creating a CalendarShare entity

            // Broadcast calendar sharing notification to calendar group
            var calendarDto = _mapper.Map<CalendarResponseDto>(calendar);
            await _hubContext.Clients.Group(calendarId.ToString()).SendAsync("CalendarShared", calendarDto, shareDto.SharedWithEmail);
        }
    }
}