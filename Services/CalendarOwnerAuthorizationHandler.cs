using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Test_Calendar.Repositories;

namespace Test_Calendar.Services
{
    public class CalendarOwnerAuthorizationHandler : AuthorizationHandler<CalendarOwnerRequirement>
    {
        private readonly ICalendarRepository _calendarRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CalendarOwnerAuthorizationHandler(ICalendarRepository calendarRepository, IHttpContextAccessor httpContextAccessor)
        {
            _calendarRepository = calendarRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CalendarOwnerRequirement requirement)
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
            if (calendar == null || calendar.OwnerId != userId)
            {
                context.Fail();
                return;
            }

            context.Succeed(requirement);
        }
    }
}