using FluentValidation;
using PhoneSysteam.Application.DTOs.PhoneDtos;

namespace PhoneSysteam.Application.Validators;

public class PhoneUpdateDtoValidator : AbstractValidator<PhoneUpdateDto>
{
    public PhoneUpdateDtoValidator()
    {
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model bo‘sh bo‘lishi mumkin emas");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name bo‘sh bo‘lishi mumkin emas");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Color bo‘sh bo‘lishi mumkin emas");

        RuleFor(x => x.CountryMadeIn)
            .NotEmpty().WithMessage("CountryMadeIn bo‘sh bo‘lishi mumkin emas");
    }
}