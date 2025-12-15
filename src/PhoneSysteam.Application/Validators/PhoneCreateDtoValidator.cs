using FluentValidation;
using PhoneSysteam.Application.DTOs.PhoneDtos;

namespace PhoneSysteam.Application.Validators;

public class PhoneCreateDtoValidator : AbstractValidator<PhoneCreateDto>
{
    public PhoneCreateDtoValidator()
    {
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model bo‘sh bo‘lishi mumkin emas");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name bo‘sh bo‘lishi mumkin emas");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User Id bo'sh bo'lishi mimkin emas");
    }
}