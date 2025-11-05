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
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<NotificationHub> _hubContext;

        public EventService(IEventRepository eventRepository, IAttendeeRepository attendeeRepository, IUserRepository userRepository, IMapper mapper, IHubContext<NotificationHub> hubContext)
        {
            _eventRepository = eventRepository;
            _attendeeRepository = attendeeRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<EventResponseDto> CreateAsync(Guid userId, EventCreateDto eventCreateDto)
        {
            var eventEntity = _mapper.Map<Event>(eventCreateDto);
            eventEntity.CreatedById = userId;
            eventEntity.UpdatedAt = DateTime.UtcNow;

            if (eventCreateDto.RecurrenceRule != null)
            {
                eventEntity.RecurrenceRule = _mapper.Map<RecurrenceRule>(eventCreateDto.RecurrenceRule);
            }

            await _eventRepository.AddAsync(eventEntity);

            // Add attendees
            foreach (var attendeeId in eventCreateDto.AttendeeIds)
            {
                var attendee = new Attendee
                {
                    EventId = eventEntity.Id,
                    UserId = attendeeId
                };
                await _attendeeRepository.AddAsync(attendee);
            }

            var createdEvent = await _eventRepository.GetByIdAsync(eventEntity.Id);
            var eventDto = _mapper.Map<EventResponseDto>(createdEvent);

            // Broadcast event creation to calendar group
            await _hubContext.Clients.Group(eventEntity.CalendarId.ToString()).SendAsync("EventUpdate", eventDto);

            return eventDto;
        }

        public async Task<EventResponseDto> GetByIdAsync(Guid id)
        {
            var eventEntity = await _eventRepository.GetByIdAsync(id);
            if (eventEntity == null)
                throw new KeyNotFoundException("Event not found");

            return _mapper.Map<EventResponseDto>(eventEntity);
        }

        public async Task<IEnumerable<EventResponseDto>> GetByCalendarIdAsync(Guid calendarId)
        {
            var events = await _eventRepository.GetEventsByCalendarIdAsync(calendarId);
            return _mapper.Map<IEnumerable<EventResponseDto>>(events);
        }

        public async Task<IEnumerable<EventResponseDto>> GetByDateRangeAsync(Guid calendarId, DateTime startDate, DateTime endDate)
        {
            var events = await _eventRepository.GetEventsByDateRangeAsync(calendarId, startDate, endDate);
            return _mapper.Map<IEnumerable<EventResponseDto>>(events);
        }

        public async Task<EventResponseDto> UpdateAsync(Guid id, EventUpdateDto eventUpdateDto)
        {
            var eventEntity = await _eventRepository.GetByIdAsync(id);
            if (eventEntity == null)
                throw new KeyNotFoundException("Event not found");

            _mapper.Map(eventUpdateDto, eventEntity);
            eventEntity.UpdatedAt = DateTime.UtcNow;

            if (eventUpdateDto.RecurrenceRule != null)
            {
                if (eventEntity.RecurrenceRule != null)
                {
                    _mapper.Map(eventUpdateDto.RecurrenceRule, eventEntity.RecurrenceRule);
                }
                else
                {
                    eventEntity.RecurrenceRule = _mapper.Map<RecurrenceRule>(eventUpdateDto.RecurrenceRule);
                }
            }

            await _eventRepository.UpdateAsync(eventEntity);

            var updatedEventDto = _mapper.Map<EventResponseDto>(eventEntity);

            // Broadcast event update to calendar group
            await _hubContext.Clients.Group(eventEntity.CalendarId.ToString()).SendAsync("EventUpdate", updatedEventDto);

            return updatedEventDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            var eventEntity = await _eventRepository.GetByIdAsync(id);
            if (eventEntity == null)
                throw new KeyNotFoundException("Event not found");

            var calendarId = eventEntity.CalendarId.ToString();
            await _eventRepository.DeleteAsync(eventEntity);

            // Broadcast event deletion to calendar group
            await _hubContext.Clients.Group(calendarId).SendAsync("EventDeleted", id);
        }

        public async Task AddAttendeeAsync(Guid eventId, AttendeeCreateDto attendeeCreateDto)
        {
            var user = await _userRepository.GetByEmailAsync(attendeeCreateDto.UserEmail);
            if (user == null)
                throw new KeyNotFoundException("User not found");

            var existingAttendee = await _attendeeRepository.GetAttendeeByEventAndUserIdAsync(eventId, user.Id);
            if (existingAttendee != null)
                throw new InvalidOperationException("User is already an attendee");

            var attendee = new Attendee
            {
                EventId = eventId,
                UserId = user.Id
            };

            await _attendeeRepository.AddAsync(attendee);
        }

        public async Task RemoveAttendeeAsync(Guid eventId, Guid userId)
        {
            var attendee = await _attendeeRepository.GetAttendeeByEventAndUserIdAsync(eventId, userId);
            if (attendee == null)
                throw new KeyNotFoundException("Attendee not found");

            await _attendeeRepository.DeleteAsync(attendee);
        }
    }
}