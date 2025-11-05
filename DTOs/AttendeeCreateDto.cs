using System;
using System.ComponentModel.DataAnnotations;

namespace Test_Calendar.DTOs
{
    public class AttendeeCreateDto
    {
        [Required]
        public Guid EventId { get; set; }

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }
    }
}