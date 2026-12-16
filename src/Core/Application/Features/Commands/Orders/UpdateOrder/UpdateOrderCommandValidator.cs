using FluentValidation;

namespace Application.Features.Commands.Orders.UpdateOrder
{
    public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            //id -> Guid
            //Guid tipleri için GreaterThan(0) satırını kaldırmanız yeterlidir. .NotEmpty() kuralı tek başına Guid.Empty(00000000 - 0000 - 0000 - 0000 - 000000000000) değerini otomatik olarak yakalar ve engeller.
            //(İsteğe bağlı olarak Guid.Empty kontrolünü daha açık belirtmek isterseniz .NotEqual(Guid.Empty) kuralını da ekleyebilirsiniz, ancak .NotEmpty() zaten aynı işi yapar.)
            RuleFor(p => p.Id)
                .NotEmpty().WithMessage("{Id} is required.");
                //.GreaterThan(0).WithMessage("{PropertyName} 0'dan büyük olmalıdır.");

            RuleFor(p => p.UserName)
                .NotEmpty().WithMessage("{UserName} is required.")
                .MaximumLength(50).WithMessage("{UserName} must not exceed 50 characters.");

            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("{Email Address} is required.")
                .EmailAddress().WithMessage("Please enter an valid Email.");

            RuleFor(p => p.TotalPrice)
                .NotEmpty().WithMessage("{TotalPrice} is required.")
                .GreaterThan(0).WithMessage("{TotalPrice} must be greater than 0.");
        }
    }
}