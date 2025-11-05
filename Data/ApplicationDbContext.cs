using Microsoft.EntityFrameworkCore;
using Test_Calendar.Models;

namespace Test_Calendar.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Calendar> Calendars { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<RecurrenceRule> RecurrenceRules { get; set; }
        public DbSet<CalendarShare> CalendarShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.OwnedCalendars)
                .WithOne(c => c.Owner)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasMany(u => u.CreatedEvents)
                .WithOne(e => e.CreatedBy)
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Attendances)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.SharedCalendars)
                .WithOne(cs => cs.SharedWithUser)
                .HasForeignKey(cs => cs.SharedWithUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Calendar relationships
            modelBuilder.Entity<Calendar>()
                .HasMany(c => c.Events)
                .WithOne(e => e.Calendar)
                .HasForeignKey(e => e.CalendarId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Calendar>()
                .HasMany(c => c.Shares)
                .WithOne(cs => cs.Calendar)
                .HasForeignKey(cs => cs.CalendarId)
                .OnDelete(DeleteBehavior.NoAction);

            // Event relationships
            modelBuilder.Entity<Event>()
                .HasOne(e => e.RecurrenceRule)
                .WithOne(rr => rr.Event)
                .HasForeignKey<RecurrenceRule>(rr => rr.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.Attendees)
                .WithOne(a => a.Event)
                .HasForeignKey(a => a.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<CalendarShare>()
                .HasIndex(cs => new { cs.CalendarId, cs.SharedWithUserId })
                .IsUnique();
        }
    }
}