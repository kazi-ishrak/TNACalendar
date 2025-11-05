using FluentValidation;
using Test_Calendar.DTOs;

namespace Test_Calendar.Validators
{
    public class CalendarCreateDtoValidator : AbstractValidator<CalendarCreateDto>
    {
        public CalendarCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Calendar name is required")
                .MaximumLength(100).WithMessage("Calendar name cannot exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");
        }
    }
}