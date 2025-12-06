using FluentValidation;
using OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.OrderCommands;

namespace ValidatorStructure.Validators.OrderValidators
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("Teslimat adresi boş olamaz.")
                .NotNull().WithMessage("Teslimat adresi gereklidir.")
                .MaximumLength(500).WithMessage("Teslimat adresi en fazla 500 karakter olabilir.");

            RuleFor(x => x.AppUserId)
                .GreaterThan(0).When(x => x.AppUserId.HasValue)
                .WithMessage("Kullanıcı Id 0'dan büyük olmalıdır.");
        }
    }
}

