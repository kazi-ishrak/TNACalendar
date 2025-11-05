using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test_Calendar.Services;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/export")]
    [Authorize]
    public class ExportController : ControllerBase
    {
        private readonly IEventService _eventService;

        public ExportController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet("calendar/{calendarId}/ics")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ExportCalendarToICS(Guid calendarId)
        {
            try
            {
                // Note: This would typically call a service method like ExportToICSAsync
                // For now, returning a placeholder response
                // In a real implementation, this would generate ICS content from events

                var events = await _eventService.GetByCalendarIdAsync(calendarId);

                if (!events.Any())
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "No events found",
                        Detail = "Calendar has no events to export",
                        Status = 404
                    });
                }

                // Placeholder ICS content - in real implementation, this would be generated properly
                var icsContent = GenerateICSContent(events);

                return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", $"calendar_{calendarId}.ics");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to export calendar",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpGet("event/{eventId}/ics")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ExportEventToICS(Guid eventId)
        {
            try
            {
                var eventDto = await _eventService.GetByIdAsync(eventId);

                if (eventDto == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Event not found",
                        Detail = $"Event with ID {eventId} was not found",
                        Status = 404
                    });
                }

                // Placeholder ICS content for single event
                var icsContent = GenerateICSContent(new[] { eventDto });

                return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", $"event_{eventId}.ics");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to export event",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        private string GenerateICSContent(IEnumerable<Test_Calendar.DTOs.EventResponseDto> events)
        {
            // This is a simplified ICS generator
            // In a real implementation, you'd use a proper ICS library
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("BEGIN:VCALENDAR");
            sb.AppendLine("VERSION:2.0");
            sb.AppendLine("PRODID:-//Test Calendar//EN");

            foreach (var eventDto in events)
            {
                sb.AppendLine("BEGIN:VEVENT");
                sb.AppendLine($"UID:{eventDto.Id}@test-calendar");
                sb.AppendLine($"SUMMARY:{eventDto.Title}");
                sb.AppendLine($"DESCRIPTION:{eventDto.Description}");
                sb.AppendLine($"DTSTART:{eventDto.StartDateTime:yyyyMMddTHHmmssZ}");
                sb.AppendLine($"DTEND:{eventDto.EndDateTime:yyyyMMddTHHmmssZ}");
                if (!string.IsNullOrEmpty(eventDto.Location))
                {
                    sb.AppendLine($"LOCATION:{eventDto.Location}");
                }
                sb.AppendLine("END:VEVENT");
            }

            sb.AppendLine("END:VCALENDAR");
            return sb.ToString();
        }
    }
}