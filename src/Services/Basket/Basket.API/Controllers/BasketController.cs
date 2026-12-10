using Basket.API.Entities;
using Basket.API.GrpcServices;
using Basket.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Basket.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class BasketController : ControllerBase
    {
        private readonly IBasketRepository _repo;
        private readonly DiscountGrpcService _discountGrpcService;

        public BasketController(IBasketRepository repo, DiscountGrpcService discountGrpcService)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            //don't forget to register this gRPC client service(DiscountGrpcService) and proto class(DiscountProtoServiceClient) used in DiscountGrpcService in program.cs
            _discountGrpcService = discountGrpcService ?? throw new ArgumentNullException(nameof(discountGrpcService));
        }

        [HttpGet("{userName}", Name ="GetBasket" )]
        [ProducesResponseType(typeof(ShoppingCard), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ShoppingCard>> GetBasket(string userName)
        {
            var basket = await _repo.GetBasket(userName);
            
           return Ok(basket ?? new ShoppingCard(userName));
        }


        [HttpPost]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ShoppingCard>> UpdateBasket([FromBody] ShoppingCard basket)
        {
            //Note: Basket APı service is client of Discount Grpc service. To make this service a client add in this project Add -> Connected Service, from there use Service References(OpenAPI,gRPC,WCF Web Service)  
            // TODO: Communicate with Discount Grpc and
            // calculate latest price of each product in Shopping Card.
            //Consume discount gRPC, to call discount services method first create a class(DiscountGrpcService) which encapsulate gRPC generated classes, create an abstraction over generated class
            foreach (var item in basket.Items)
            {
                var productDiscountItem = await _discountGrpcService.GetDiscount(item.ProductName);
                item.Price -= productDiscountItem.Amount;
            }

            return Ok(await  _repo.UpdateBasket(basket));
        }


        [HttpDelete("{userName}", Name ="DeleteBasket")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteBasket(string userName)
        {
            await _repo.DeleteBasket(userName);
            return Ok();
        }



    }
}
