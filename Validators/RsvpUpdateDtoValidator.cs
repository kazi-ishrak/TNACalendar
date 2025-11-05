using FluentValidation;
using Test_Calendar.DTOs;

namespace Test_Calendar.Validators
{
    public class RsvpUpdateDtoValidator : AbstractValidator<RsvpUpdateDto>
    {
        public RsvpUpdateDtoValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid RSVP status");

            RuleFor(x => x.ResponseMessage)
                .MaximumLength(500).WithMessage("Response message cannot exceed 500 characters");
        }
    }
}