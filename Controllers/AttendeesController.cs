using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test_Calendar.DTOs;
using Test_Calendar.Services;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/attendees")]
    [Authorize]
    public class AttendeesController : ControllerBase
    {
        private readonly IAttendeeService _attendeeService;

        public AttendeesController(IAttendeeService attendeeService)
        {
            _attendeeService = attendeeService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AttendeeResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAttendee(Guid id)
        {
            try
            {
                var attendee = await _attendeeService.GetByIdAsync(id);
                if (attendee == null)
                {
                    return NotFound(new ProblemDetails
                    {
                        Title = "Attendee not found",
                        Detail = $"Attendee with ID {id} was not found",
                        Status = 404
                    });
                }
                return Ok(attendee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Failed to retrieve attendee",
                    Detail = ex.Message,
                    Status = 500
                });
            }
        }

        [HttpPut("{id}/rsvp")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateRsvp(Guid id, [FromBody] RsvpUpdateDto rsvpUpdateDto)
        {
            try
            {
                await _attendeeService.UpdateRsvpAsync(id, rsvpUpdateDto);
                return Ok(new { Message = "RSVP updated successfully" });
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
                return BadRequest(new ProblemDetails
                {
                    Title = "Failed to update RSVP",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }
    }
}