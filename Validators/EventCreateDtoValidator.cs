using FluentValidation;
using Test_Calendar.DTOs;

namespace Test_Calendar.Validators
{
    public class EventCreateDtoValidator : AbstractValidator<EventCreateDto>
    {
        public EventCreateDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Event title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.StartDateTime)
                .NotEmpty().WithMessage("Start date and time are required");

            RuleFor(x => x.EndDateTime)
                .NotEmpty().WithMessage("End date and time are required")
                .GreaterThan(x => x.StartDateTime).WithMessage("End date must be after start date");

            RuleFor(x => x.Location)
                .MaximumLength(200).WithMessage("Location cannot exceed 200 characters");

            RuleFor(x => x.CalendarId)
                .NotEmpty().WithMessage("Calendar ID is required");

            RuleFor(x => x.RecurrenceRule)
                .SetValidator(new RecurrenceRuleDtoValidator()).When(x => x.RecurrenceRule != null);
        }
    }
}