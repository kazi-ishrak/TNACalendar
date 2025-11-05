using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Test_Calendar.DTOs;
using Test_Calendar.Hubs;
using Test_Calendar.Models;
using Test_Calendar.Repositories;

namespace Test_Calendar.Services
{
    public class AttendeeService : IAttendeeService
    {
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext;

        public AttendeeService(IAttendeeRepository attendeeRepository, IMapper mapper, IHubContext<NotificationHub> hubContext)
        {
            _attendeeRepository = attendeeRepository;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<AttendeeResponseDto> GetByIdAsync(Guid id)
        {
            var attendee = await _attendeeRepository.GetByIdAsync(id);
            if (attendee == null)
                throw new KeyNotFoundException("Attendee not found");

            return _mapper.Map<AttendeeResponseDto>(attendee);
        }

        public async Task UpdateRsvpAsync(Guid attendeeId, RsvpUpdateDto rsvpUpdateDto)
        {
            var attendee = await _attendeeRepository.GetByIdAsync(attendeeId);
            if (attendee == null)
                throw new KeyNotFoundException("Attendee not found");

            attendee.Status = rsvpUpdateDto.Status;
            attendee.ResponseMessage = rsvpUpdateDto.ResponseMessage;
            attendee.RespondedAt = DateTime.UtcNow;

            await _attendeeRepository.UpdateAsync(attendee);

            var attendeeDto = _mapper.Map<AttendeeResponseDto>(attendee);

            // Broadcast RSVP update to calendar group
            await _hubContext.Clients.Group(attendee.Event?.CalendarId.ToString() ?? "").SendAsync("AttendeeUpdate", attendeeDto);
        }
    }
}