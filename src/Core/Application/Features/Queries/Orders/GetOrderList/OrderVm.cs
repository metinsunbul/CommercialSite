using CommonLibrary.Enums;

namespace Application.Features.Queries.Orders.GetOrderList;

public class OrderVm
{
    public Guid Id { get; set; }    
    public string UserName { get; set; }
    public decimal TotalPrice { get; set; }

    //BillingAddress
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string EmailAddress { get; set; }
    public string AddressLine { get; set; }
    public string Country { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }

    //Payment
    public string CardName { get; set; }
    public string CardNumber { get; set; }
    public string Expiration { get; set; }
    public string CVV { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
}




//namespace Application.Features.Queries.Orders.GetOrderList
//{
//    public class OrderVm
//    {
//        public Guid Id { get; set; }
//        public string UserName { get; set; } = string.Empty;
//        public decimal TotalPrice { get; set; }

//        // BillingAddress
//        public string FirstName { get; set; } = string.Empty;
//        public string LastName { get; set; } = string.Empty;
//        public string EmailAddress { get; set; } = string.Empty;
//        public string AddressLine { get; set; } = string.Empty;
//        public string Country { get; set; } = string.Empty;
//        public string State { get; set; } = string.Empty;
//        public string ZipCode { get; set; } = string.Empty;

//        // Payment
//        public string CardName { get; set; } = string.Empty;
//        public string MaskedCardNumber { get; set; } = string.Empty; // Örn: **** **** **** 1234
//        public int PaymentMethod { get; set; }
//    }
//}
