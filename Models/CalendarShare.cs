using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test_Calendar.Models
{
    public enum Permission
    {
        Read,
        Write
    }

    public class CalendarShare
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid CalendarId { get; set; }

        [Required]
        public Guid SharedWithUserId { get; set; }

        [Required]
        public Permission Permission { get; set; }

        public DateTime SharedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CalendarId")]
        public Calendar Calendar { get; set; }

        [ForeignKey("SharedWithUserId")]
        public User SharedWithUser { get; set; }
    }
}