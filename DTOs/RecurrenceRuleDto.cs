using System;
using System.ComponentModel.DataAnnotations;
using Test_Calendar.Models;

namespace Test_Calendar.DTOs
{
    public class RecurrenceRuleDto
    {
        [Required]
        public Frequency Frequency { get; set; }

        public int Interval { get; set; } = 1;

        public DateTime? EndDate { get; set; }

        public int? Count { get; set; }
    }
}