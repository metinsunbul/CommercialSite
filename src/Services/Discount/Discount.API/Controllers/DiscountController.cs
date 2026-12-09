using Discount.API.Entities;
using Discount.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Discount.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountRepository _repository;

        public DiscountController(IDiscountRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        [HttpGet("{productCode}", Name = "GetDiscount")]
        [ProducesResponseType(typeof(ProductDiscount), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ProductDiscount>> GetDiscount(string productCode)
        {
            var discount = await _repository.GetDiscount(productCode);
            return Ok(discount);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProductDiscount), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ProductDiscount>> CreateDiscount([FromBody]ProductDiscount discount)
        {
            await _repository.CreateDiscount(discount);
            return CreatedAtRoute("GetDiscount", new { productCode = discount.ProductName }, discount);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ProductDiscount), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ProductDiscount>> UpdateDiscount([FromBody] ProductDiscount discount)
        {
            return Ok(await _repository.UpdateDiscount(discount));
        }

        [HttpDelete("{productCode}", Name ="DeleteDiscount")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<bool>> DeleteDiscount(string productCode)
        {
            return Ok(await _repository.DeleteDiscount(productCode));
        }

    }
}
