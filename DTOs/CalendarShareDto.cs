using System;
using System.ComponentModel.DataAnnotations;

namespace Test_Calendar.DTOs
{
    public class CalendarShareDto
    {
        [Required]
        public Guid CalendarId { get; set; }

        [Required]
        [EmailAddress]
        public string SharedWithEmail { get; set; }

        public string Permission { get; set; } = "Read"; // Read, Write
    }
}