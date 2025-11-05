using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Test_Calendar.Data;
using Test_Calendar.Models;

namespace Test_Calendar.Services
{
    public class DbSeeder : IDbSeeder
    {
        private readonly ApplicationDbContext _context;

        public DbSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Check if data already exists to avoid duplicates
            if (await _context.Users.AnyAsync())
            {
                return;
            }

            // Create users
            var userA = new User
            {
                Id = Guid.NewGuid(),
                Email = "alice@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                FirstName = "Alice",
                LastName = "Johnson",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30)
            };

            var userB = new User
            {
                Id = Guid.NewGuid(),
                Email = "bob@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                FirstName = "Bob",
                LastName = "Smith",
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25)
            };

            var userC = new User
            {
                Id = Guid.NewGuid(),
                Email = "charlie@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                FirstName = "Charlie",
                LastName = "Brown",
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20)
            };

            await _context.Users.AddRangeAsync(userA, userB, userC);
            await _context.SaveChangesAsync();

            // Create calendars
            var personalCalendarA = new Calendar
            {
                Id = Guid.NewGuid(),
                Name = "Personal Calendar",
                Description = "Alice's personal events and appointments",
                OwnerId = userA.Id,
                IsPublic = false,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30)
            };

            var workCalendarA = new Calendar
            {
                Id = Guid.NewGuid(),
                Name = "Work Calendar",
                Description = "Alice's work meetings and deadlines",
                OwnerId = userA.Id,
                IsPublic = false,
                CreatedAt = DateTime.UtcNow.AddDays(-28),
                UpdatedAt = DateTime.UtcNow.AddDays(-28)
            };

            var familyCalendar = new Calendar
            {
                Id = Guid.NewGuid(),
                Name = "Family Calendar",
                Description = "Shared family events and activities",
                OwnerId = userB.Id,
                IsPublic = false,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-25)
            };

            var companyCalendar = new Calendar
            {
                Id = Guid.NewGuid(),
                Name = "Company Holidays",
                Description = "Official company holidays and events",
                OwnerId = userC.Id,
                IsPublic = true,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-20)
            };

            await _context.Calendars.AddRangeAsync(personalCalendarA, workCalendarA, familyCalendar, companyCalendar);
            await _context.SaveChangesAsync();

            // Share calendars
            var familyShareA = new CalendarShare
            {
                Id = Guid.NewGuid(),
                CalendarId = familyCalendar.Id,
                SharedWithUserId = userA.Id,
                Permission = Permission.Write,
                SharedAt = DateTime.UtcNow.AddDays(-25)
            };

            await _context.CalendarShares.AddAsync(familyShareA);
            await _context.SaveChangesAsync();

            // Create events
            var now = DateTime.UtcNow;
            var yesterday = now.AddDays(-1);
            var tomorrow = now.AddDays(1);
            var nextWeek = now.AddDays(7);
            var lastWeek = now.AddDays(-7);

            // Past events
            var pastMeeting = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Team Standup",
                Description = "Daily standup meeting",
                StartDateTime = lastWeek.AddHours(9),
                EndDateTime = lastWeek.AddHours(9.5),
                Location = "Conference Room A",
                IsAllDay = false,
                CalendarId = workCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = lastWeek.AddHours(8),
                UpdatedAt = lastWeek.AddHours(8)
            };

            var pastAppointment = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Doctor Appointment",
                Description = "Regular checkup",
                StartDateTime = lastWeek.AddHours(14),
                EndDateTime = lastWeek.AddHours(15),
                Location = "Medical Center",
                IsAllDay = false,
                CalendarId = personalCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = lastWeek.AddDays(-1),
                UpdatedAt = lastWeek.AddDays(-1)
            };

            // Upcoming events
            var upcomingMeeting = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Project Review",
                Description = "Quarterly project review meeting",
                StartDateTime = nextWeek.AddHours(10),
                EndDateTime = nextWeek.AddHours(12),
                Location = "Virtual",
                IsAllDay = false,
                CalendarId = workCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2)
            };

            var familyDinner = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Family Dinner",
                Description = "Weekly family dinner",
                StartDateTime = tomorrow.AddHours(18),
                EndDateTime = tomorrow.AddHours(20),
                Location = "Home",
                IsAllDay = false,
                CalendarId = familyCalendar.Id,
                CreatedById = userB.Id,
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1)
            };

            // All-day events
            var holiday = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Independence Day",
                Description = "National holiday",
                StartDateTime = nextWeek.Date,
                EndDateTime = nextWeek.Date.AddDays(1),
                Location = "Public Holiday",
                IsAllDay = true,
                CalendarId = companyCalendar.Id,
                CreatedById = userC.Id,
                CreatedAt = now.AddDays(-10),
                UpdatedAt = now.AddDays(-10)
            };

            var birthday = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Alice's Birthday",
                Description = "Birthday celebration",
                StartDateTime = now.AddMonths(1).Date,
                EndDateTime = now.AddMonths(1).Date.AddDays(1),
                Location = "Home",
                IsAllDay = true,
                CalendarId = personalCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5)
            };

            // Recurring events
            var dailyStandup = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Daily Standup",
                Description = "Team daily standup",
                StartDateTime = now.AddDays(-30).AddHours(9),
                EndDateTime = now.AddDays(-30).AddHours(9.5),
                Location = "Conference Room A",
                IsAllDay = false,
                CalendarId = workCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = now.AddDays(-30),
                UpdatedAt = now.AddDays(-30)
            };

            var weeklyMeeting = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Weekly Team Meeting",
                Description = "Weekly team sync",
                StartDateTime = now.AddDays(-14).AddHours(14),
                EndDateTime = now.AddDays(-14).AddHours(15),
                Location = "Virtual",
                IsAllDay = false,
                CalendarId = workCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = now.AddDays(-14),
                UpdatedAt = now.AddDays(-14)
            };

            var monthlyReview = new Event
            {
                Id = Guid.NewGuid(),
                Title = "Monthly Review",
                Description = "Monthly performance review",
                StartDateTime = now.AddMonths(-1).AddHours(10),
                EndDateTime = now.AddMonths(-1).AddHours(12),
                Location = "Board Room",
                IsAllDay = false,
                CalendarId = workCalendarA.Id,
                CreatedById = userA.Id,
                CreatedAt = now.AddMonths(-1),
                UpdatedAt = now.AddMonths(-1)
            };

            await _context.Events.AddRangeAsync(
                pastMeeting, pastAppointment, upcomingMeeting, familyDinner,
                holiday, birthday, dailyStandup, weeklyMeeting, monthlyReview
            );
            await _context.SaveChangesAsync();

            // Create recurrence rules
            var dailyStandupRule = new RecurrenceRule
            {
                Id = Guid.NewGuid(),
                EventId = dailyStandup.Id,
                Frequency = Frequency.Daily,
                Interval = 1,
                EndDate = now.AddDays(30)
            };

            var weeklyMeetingRule = new RecurrenceRule
            {
                Id = Guid.NewGuid(),
                EventId = weeklyMeeting.Id,
                Frequency = Frequency.Weekly,
                Interval = 1,
                Count = 4
            };

            var monthlyReviewRule = new RecurrenceRule
            {
                Id = Guid.NewGuid(),
                EventId = monthlyReview.Id,
                Frequency = Frequency.Monthly,
                Interval = 1,
                EndDate = now.AddMonths(6)
            };

            await _context.RecurrenceRules.AddRangeAsync(dailyStandupRule, weeklyMeetingRule, monthlyReviewRule);
            await _context.SaveChangesAsync();

            // Create attendees
            var attendees = new[]
            {
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = upcomingMeeting.Id,
                    UserId = userB.Id,
                    Status = AttendeeStatus.Accepted,
                    InvitedAt = now.AddDays(-2),
                    RespondedAt = now.AddDays(-1)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = upcomingMeeting.Id,
                    UserId = userC.Id,
                    Status = AttendeeStatus.Pending,
                    InvitedAt = now.AddDays(-2)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = familyDinner.Id,
                    UserId = userA.Id,
                    Status = AttendeeStatus.Accepted,
                    InvitedAt = now.AddDays(-1),
                    RespondedAt = now.AddDays(-1)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = familyDinner.Id,
                    UserId = userC.Id,
                    Status = AttendeeStatus.Declined,
                    ResponseMessage = "Have other plans",
                    InvitedAt = now.AddDays(-1),
                    RespondedAt = now.AddHours(-12)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = dailyStandup.Id,
                    UserId = userB.Id,
                    Status = AttendeeStatus.Accepted,
                    InvitedAt = now.AddDays(-30),
                    RespondedAt = now.AddDays(-29)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = weeklyMeeting.Id,
                    UserId = userB.Id,
                    Status = AttendeeStatus.Accepted,
                    InvitedAt = now.AddDays(-14),
                    RespondedAt = now.AddDays(-13)
                },
                new Attendee
                {
                    Id = Guid.NewGuid(),
                    EventId = monthlyReview.Id,
                    UserId = userB.Id,
                    Status = AttendeeStatus.Accepted,
                    InvitedAt = now.AddMonths(-1),
                    RespondedAt = now.AddMonths(-1).AddDays(1)
                }
            };

            await _context.Attendees.AddRangeAsync(attendees);
            await _context.SaveChangesAsync();
        }
    }
}