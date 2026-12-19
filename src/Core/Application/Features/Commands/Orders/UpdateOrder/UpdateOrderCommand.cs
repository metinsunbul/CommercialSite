using CommonLibrary.Enums;
using MediatR;

namespace Application.Features.Commands.Orders.UpdateOrder
{
    public class UpdateOrderCommand : IRequest
    {

        public Guid Id { get; set; }
        public required string UserName { get; init; }
        public decimal TotalPrice { get; init; }

        // BillingAddress
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string EmailAddress { get; init; }
        public required string AddressLine { get; init; }
        public required string Country { get; init; }
        //public required string State { get; init; }
        //public required string ZipCode { get; init; }
        public  string? State { get; set; }
        public  string? ZipCode { get; set; }

        // Payment
        public required string CardName { get; init; }
        public required string CardNumber { get; init; }
        public required string Expiration { get; init; }
        //public required string CVV { get; init; }
        public string? CVV { get; set; }
        public PaymentMethod PaymentMethod { get; init; }
    }
}
