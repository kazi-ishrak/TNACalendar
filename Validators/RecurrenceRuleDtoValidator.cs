using FluentValidation;
using Test_Calendar.DTOs;

namespace Test_Calendar.Validators
{
    public class RecurrenceRuleDtoValidator : AbstractValidator<RecurrenceRuleDto>
    {
        public RecurrenceRuleDtoValidator()
        {
            RuleFor(x => x.Frequency)
                .IsInEnum().WithMessage("Invalid frequency value");

            RuleFor(x => x.Interval)
                .GreaterThan(0).WithMessage("Interval must be greater than 0");

            RuleFor(x => x.EndDate)
                .GreaterThan(DateTime.UtcNow).When(x => x.EndDate.HasValue)
                .WithMessage("End date must be in the future");

            RuleFor(x => x.Count)
                .GreaterThan(0).When(x => x.Count.HasValue)
                .WithMessage("Count must be greater than 0");
        }
    }
}