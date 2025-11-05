using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Test_Calendar.DTOs;
using Test_Calendar.Services;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/calendars")]
    [Authorize]
    public class CalendarsController : ControllerBase
    {
        private readonly ICalendarService _calendarService;

        public CalendarsController(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CalendarResponseDto>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetCalendars()
        {
            try
            {
                var userId = GetUserId();
                var calendars = await _calendarService.GetByUserIdAsync(userId);
                return Ok(calendars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve calendars",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "CalendarAccess")]
        [ProducesResponseType(typeof(CalendarResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetCalendar(Guid id)
        {
            try
            {
                var calendar = await _calendarService.GetByIdAsync(id);
                if (calendar == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Calendar not found",
                        Detail = $"Calendar with ID {id} was not found",
                        Status = 404
                    });
                }
                return Ok(calendar);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve calendar",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(CalendarResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateCalendar([FromBody] CalendarCreateDto calendarCreateDto)
        {
            try
            {
                var userId = GetUserId();
                var calendar = await _calendarService.CreateAsync(userId, calendarCreateDto);
                return CreatedAtAction(nameof(GetCalendar), new { id = calendar.Id }, calendar);
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to create calendar",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "CalendarOwner")]
        [ProducesResponseType(typeof(CalendarResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateCalendar(Guid id, [FromBody] CalendarCreateDto calendarUpdateDto)
        {
            try
            {
                var calendar = await _calendarService.UpdateAsync(id, calendarUpdateDto);
                return Ok(calendar);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Calendar not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to update calendar",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "CalendarOwner")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteCalendar(Guid id)
        {
            try
            {
                await _calendarService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Calendar not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to delete calendar",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpPost("{id}/share")]
        [Authorize(Policy = "CalendarOwner")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ShareCalendar(Guid id, [FromBody] CalendarShareDto shareDto)
        {
            try
            {
                shareDto.CalendarId = id;
                await _calendarService.ShareAsync(id, shareDto);
                return Ok(new { Message = "Calendar shared successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Calendar not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to share calendar",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }
    }
}