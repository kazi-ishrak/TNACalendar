using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test_Calendar.Models
{
    public class Event
    {
        [Key]
        public Guid Id { get; set; }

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

        public Guid? CreatedById { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CalendarId")]
        public Calendar Calendar { get; set; }

        [ForeignKey("CreatedById")]
        public User CreatedBy { get; set; }

        public RecurrenceRule RecurrenceRule { get; set; }
        public ICollection<Attendee> Attendees { get; set; }
    }
}