using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Test_Calendar.DTOs;
using Test_Calendar.Services;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/events")]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EventResponseDto>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetEvents([FromQuery] Guid? calendarId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                if (calendarId.HasValue)
                {
                    if (startDate.HasValue && endDate.HasValue)
                    {
                        var events = await _eventService.GetByDateRangeAsync(calendarId.Value, startDate.Value, endDate.Value);
                        return Ok(events);
                    }
                    else
                    {
                        var events = await _eventService.GetByCalendarIdAsync(calendarId.Value);
                        return Ok(events);
                    }
                }
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid request",
                    Detail = "CalendarId is required",
                    Status = 400
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve events",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "CalendarAccess")]
        [ProducesResponseType(typeof(EventResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetEvent(Guid id)
        {
            try
            {
                var eventDto = await _eventService.GetByIdAsync(id);
                if (eventDto == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Event not found",
                        Detail = $"Event with ID {id} was not found",
                        Status = 404
                    });
                }
                return Ok(eventDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve event",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(EventResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateEvent([FromBody] EventCreateDto eventCreateDto)
        {
            try
            {
                var userId = GetUserId();
                var eventDto = await _eventService.CreateAsync(userId, eventCreateDto);
                return CreatedAtAction(nameof(GetEvent), new { id = eventDto.Id }, eventDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to create event",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "CalendarOwner")]
        [ProducesResponseType(typeof(EventResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] EventUpdateDto eventUpdateDto)
        {
            try
            {
                var eventDto = await _eventService.UpdateAsync(id, eventUpdateDto);
                return Ok(eventDto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to update event",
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
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            try
            {
                await _eventService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to delete event",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpPost("{id}/attendees")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AddAttendee(Guid id, [FromBody] AttendeeCreateDto attendeeCreateDto)
        {
            try
            {
                attendeeCreateDto.EventId = id;
                await _eventService.AddAttendeeAsync(id, attendeeCreateDto);
                return CreatedAtAction(nameof(AddAttendee), new { id = id });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Event not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to add attendee",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpDelete("{eventId}/attendees/{userId}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> RemoveAttendee(Guid eventId, Guid userId)
        {
            try
            {
                await _eventService.RemoveAttendeeAsync(eventId, userId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Attendee not found",
                    Detail = ex.Message,
                    Status = 404
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to remove attendee",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }
    }
}