using System;
using Test_Calendar.Models;

namespace Test_Calendar.DTOs
{
    public class AttendeeResponseDto
    {
        public Guid Id { get; set; }
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public AttendeeStatus Status { get; set; }
        public string ResponseMessage { get; set; }
        public DateTime InvitedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}