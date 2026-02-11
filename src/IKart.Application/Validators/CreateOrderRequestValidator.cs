using FluentValidation;
using IKart.Application.DTOs;

namespace IKart.Application.Validators;

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).Must(x => x.Quantity > 0).WithMessage("Quantity must be positive");
    }
}
