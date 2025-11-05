using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Test_Calendar.Repositories;

namespace Test_Calendar.Services
{
    public class CalendarAccessAuthorizationHandler : AuthorizationHandler<CalendarAccessRequirement>
    {
        private readonly ICalendarRepository _calendarRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CalendarAccessAuthorizationHandler(ICalendarRepository calendarRepository, IHttpContextAccessor httpContextAccessor)
        {
            _calendarRepository = calendarRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CalendarAccessRequirement requirement)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                context.Fail();
                return;
            }

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
            {
                context.Fail();
                return;
            }

            var routeData = _httpContextAccessor.HttpContext?.GetRouteData();
            var calendarIdValue = routeData?.Values["id"]?.ToString();
            if (string.IsNullOrEmpty(calendarIdValue) || !Guid.TryParse(calendarIdValue, out var calendarId))
            {
                context.Fail();
                return;
            }

            var calendar = await _calendarRepository.GetByIdAsync(calendarId);
            if (calendar == null)
            {
                context.Fail();
                return;
            }

            // Check if user is the owner
            if (calendar.OwnerId == userId)
            {
                context.Succeed(requirement);
                return;
            }

            // Check if calendar is shared with the user
            var isShared = await _calendarRepository.IsCalendarSharedWithUserAsync(calendarId, userId);
            if (isShared)
            {
                context.Succeed(requirement);
                return;
            }

            context.Fail();
        }
    }
}