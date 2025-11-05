using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test_Calendar.Models
{
    public enum Frequency
    {
        Daily,
        Weekly,
        Monthly
    }

    public class RecurrenceRule
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EventId { get; set; }

        [Required]
        public Frequency Frequency { get; set; }

        public int Interval { get; set; } = 1;

        public DateTime? EndDate { get; set; }

        public int? Count { get; set; }

        // Navigation property
        [ForeignKey("EventId")]
        public Event Event { get; set; }
    }
}