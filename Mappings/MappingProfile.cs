using AutoMapper;
using Test_Calendar.DTOs;
using Test_Calendar.Models;

namespace Test_Calendar.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<UserCreateDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); // Handle in service
            CreateMap<User, UserResponseDto>();

            // Calendar mappings
            CreateMap<CalendarCreateDto, Calendar>();
            CreateMap<Calendar, CalendarResponseDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => $"{src.Owner.FirstName} {src.Owner.LastName}"));

            // Event mappings
            CreateMap<EventCreateDto, Event>();
            CreateMap<EventUpdateDto, Event>();
            CreateMap<Event, EventResponseDto>()
                .ForMember(dest => dest.CalendarName, opt => opt.MapFrom(src => src.Calendar.Name))
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy != null ? $"{src.CreatedBy.FirstName} {src.CreatedBy.LastName}" : null))
                .ForMember(dest => dest.RecurrenceRule, opt => opt.MapFrom(src => src.RecurrenceRule))
                .ForMember(dest => dest.Attendees, opt => opt.MapFrom(src => src.Attendees));

            // RecurrenceRule mappings
            CreateMap<RecurrenceRuleDto, RecurrenceRule>();
            CreateMap<RecurrenceRule, RecurrenceRuleDto>();

            // Attendee mappings
            CreateMap<AttendeeCreateDto, Attendee>();
            CreateMap<Attendee, AttendeeResponseDto>()
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"));
        }
    }
}