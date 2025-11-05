using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Test_Calendar.Services;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/freebusy")]
    [Authorize]
    public class FreeBusyController : ControllerBase
    {
        private readonly IEventService _eventService;

        public FreeBusyController(IEventService eventService)
        {
            _eventService = eventService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetFreeBusy([FromQuery] Guid calendarId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                if (calendarId == Guid.Empty)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid request",
                        Detail = "CalendarId is required",
                        Status = 400
                    });
                }

                if (startDate >= endDate)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date range",
                        Detail = "Start date must be before end date",
                        Status = 400
                    });
                }

                var events = await _eventService.GetByDateRangeAsync(calendarId, startDate, endDate);

                var freeBusySlots = events.Select(e => new
                {
                    Start = e.StartDateTime,
                    End = e.EndDateTime,
                    Status = "Busy",
                    Title = e.Title
                });

                return Ok(freeBusySlots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve free/busy information",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }
    }
}