using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.AppUserProfileCommands;

namespace ValidatorStructure.Validators.AppUserProfileValidators
{
    public class UpdateAppUserProfileCommandValidator : AbstractValidator<UpdateAppUserProfileCommand>
    {
        public UpdateAppUserProfileCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id 0'dan büyük olmalıdır.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad boş olamaz.")
                .NotNull().WithMessage("Ad gereklidir.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş olamaz.")
                .NotNull().WithMessage("Soyad gereklidir.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.AppUserId)
                .GreaterThan(0).WithMessage("Kullanıcı Id 0'dan büyük olmalıdır.");
        }
    }
}

