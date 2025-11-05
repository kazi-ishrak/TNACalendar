using FluentValidation;
using Test_Calendar.DTOs;

namespace Test_Calendar.Validators
{
    public class CalendarShareDtoValidator : AbstractValidator<CalendarShareDto>
    {
        public CalendarShareDtoValidator()
        {
            RuleFor(x => x.CalendarId)
                .NotEmpty().WithMessage("Calendar ID is required");

            RuleFor(x => x.SharedWithEmail)
                .NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Permission)
                .NotEmpty().WithMessage("Permission is required")
                .Must(p => p == "Read" || p == "Write").WithMessage("Permission must be 'Read' or 'Write'");
        }
    }
}