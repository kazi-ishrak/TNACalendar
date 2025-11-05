using System.ComponentModel.DataAnnotations;
using Test_Calendar.Models;

namespace Test_Calendar.DTOs
{
    public class RsvpUpdateDto
    {
        [Required]
        public AttendeeStatus Status { get; set; }

        public string ResponseMessage { get; set; }
    }
}