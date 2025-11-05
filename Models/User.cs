using System;
using System.ComponentModel.DataAnnotations;

namespace Test_Calendar.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Calendar> OwnedCalendars { get; set; }
        public ICollection<Event> CreatedEvents { get; set; }
        public ICollection<Attendee> Attendances { get; set; }
        public ICollection<CalendarShare> SharedCalendars { get; set; }
    }
}