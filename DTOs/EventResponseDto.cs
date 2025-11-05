using System;
using System.Collections.Generic;

namespace Test_Calendar.DTOs
{
    public class EventResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Location { get; set; }
        public bool IsAllDay { get; set; }
        public Guid CalendarId { get; set; }
        public string CalendarName { get; set; }
        public Guid? CreatedById { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public RecurrenceRuleDto RecurrenceRule { get; set; }
        public IEnumerable<AttendeeResponseDto> Attendees { get; set; }
    }
}