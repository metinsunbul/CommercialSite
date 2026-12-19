using CommonLibrary.Enums;
using FluentValidation;

namespace Application.Features.Commands.Orders.CheckoutOrder
{
    public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
    {
        public CheckoutOrderCommandValidator()
        {
            // Genel Sipariş Bilgileri
            RuleFor(p => p.UserName)
                .NotEmpty().WithMessage("{UserName} is required.")
                .MaximumLength(50).WithMessage("{UserName} must not exceed 50 characters.");

            RuleFor(p => p.TotalPrice)
                .GreaterThan(0).WithMessage("{TotalPrice} must be greater than Zero.");

            // Fatura Adresi Doğrulamaları
            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("Ad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

            RuleFor(p => p.LastName)
                .NotEmpty().WithMessage("Soyad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("{EmailAddress} is required.")
                .EmailAddress().WithMessage("Enter an valid Email address please.");

            RuleFor(p => p.AddressLine)
                .NotEmpty().WithMessage("Adres satırı zorunludur.")
                .MaximumLength(250).WithMessage("Adres en fazla 250 karakter olabilir.");

            RuleFor(p => p.Country)
                .NotEmpty().WithMessage("Ülke seçimi zorunludur.");

            //RuleFor(p => p.ZipCode)
            //    .NotEmpty().WithMessage("Posta kodu zorunludur.")
            //    .MaximumLength(10).WithMessage("Posta kodu en fazla 10 karakter olabilir.");

            // Ödeme Yöntemi Doğrulaması
            RuleFor(p => p.PaymentMethod)
                .IsInEnum().WithMessage("Geçersiz bir ödeme yöntemi seçildi.");

            // Sadece Kredi Kartı veya Banka Kartı seçildiğinde çalışacak kurallar
            When(p => p.PaymentMethod == PaymentMethod.CreditCard || p.PaymentMethod == PaymentMethod.DebitCard, () =>
            {
                RuleFor(p => p.CardName)
                    .NotEmpty().WithMessage("Kart üzerindeki isim zorunludur.");

                RuleFor(p => p.CardNumber)
                    .NotEmpty().WithMessage("Kart numarası zorunludur.")
                    .CreditCard().WithMessage("Geçerli bir kart numarası giriniz.");

                RuleFor(p => p.Expiration)
                    .NotEmpty().WithMessage("Son kullanma tarihi zorunludur.")
                    .Matches(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$")
                    .WithMessage("Son kullanma tarihi AA/YY formatında olmalıdır.");

                RuleFor(p => p.CVV)
                    .NotEmpty().WithMessage("CVV kodu zorunludur.")
                    .Matches(@"^[0-9]{3,4}$").WithMessage("CVV 3 veya 4 haneli rakamlardan oluşmalıdır.");
            });
        }
    }
}



//--------------------------------what does it mean Matches(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$")--------------------------------------------------

//Matches(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$") is a validation rule(typically used in C# with libraries like FluentValidation) that checks if a text string is a valid month and two-digit year—most commonly used for credit card expiration dates.
//It accepts formats like 05 / 28 or 0528.

//How the Pattern Breaks Down

//• ^and $. These mark the strict start and end of the string, ensuring no extra characters or spaces are allowed before or after the date.
//• (0[1 - 9] | 1[0 - 2]).This matches a valid two - digit month(01 through 12).It allows 0 followed by 1–9, or 1 followed by 0–2.
//• \/?.This matches an optional forward slash(/).Because of the ?, the user can either type the slash(08 / 29) or leave it out (0829).
//• ([0 - 9]{ 2}). This matches any two digits (00 through 99) to represent the year.

//Examples

//• Valid: 01 / 26, 12 / 30, 0927
//• Invalid: 13 / 26(month is over 12), 5 / 26(missing leading zero on the month), 05 / 2026(four - digit year instead of two)
//(Note: While this checks that the format looks like a valid date, it does not check whether the expiration date has already passed.)
//Are you trying to modify this rule (for example, to allow single-digit months or 4-digit years) or check if a date is expired? Let me know what behavior you need so I can adjust the pattern for you.

//    --------------------------.Matches(@"^[0-9]{3,4}$")------------------------------------
//.Matches(@"^[0-9]{3,4}$") is a validation rule that checks if a string consists strictly of 3 or 4 digits—most commonly used for credit card security codes (CVV/CVC).
//In the context of payment forms (paired with your previous expiration date check), 3 digits cover standard cards like Visa and Mastercard, while 4 digits cover American Express.

//How the Pattern Breaks Down

//• ^ and $. Marks the exact start and end of the string, preventing any spaces, letters, or extra symbols before or after the numbers.
//• [0 - 9].Matches any single digit from 0 to 9.
//• {3,4}. Specifies the exact length—the preceding digit pattern must repeat at least 3 times and at most 4 times.

//Examples

//• Valid: 123, 007, 4829
//• Invalid: 12(too short), 12345(too long), 12a(contains a letter),  123(contains a space)
//Are you building a complete credit card validator? If you share the other fields you need to validate (like card numbers or cardholder names), I can provide the matching rules for those too.

