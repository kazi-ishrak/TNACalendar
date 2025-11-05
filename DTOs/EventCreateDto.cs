using System;
using System.ComponentModel.DataAnnotations;

namespace Test_Calendar.DTOs
{
    public class EventCreateDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        public string Location { get; set; }

        public bool IsAllDay { get; set; } = false;

        [Required]
        public Guid CalendarId { get; set; }

        public RecurrenceRuleDto RecurrenceRule { get; set; }

        public Guid[] AttendeeIds { get; set; } = Array.Empty<Guid>();
    }
}