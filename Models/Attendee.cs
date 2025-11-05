using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test_Calendar.Models
{
    public enum AttendeeStatus
    {
        Pending,
        Accepted,
        Declined
    }

    public class Attendee
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EventId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        public AttendeeStatus Status { get; set; } = AttendeeStatus.Pending;

        public string ResponseMessage { get; set; }

        public DateTime InvitedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RespondedAt { get; set; }

        // Navigation properties
        [ForeignKey("EventId")]
        public Event Event { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}