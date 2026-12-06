using AutoMapper;
using Catalog.API.Dtos;
using Catalog.API.Entities;
using Catalog.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<CatalogController> _logger;
        private readonly IMapper _mapper;

        public CatalogController(IProductRepository productRepository, ILogger<CatalogController> logger, IMapper mapper)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet(Name = "GetAllProduct")]
        [ProducesResponseType(typeof(IEnumerable<ProductReadDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetProducts() 
        {
            Console.WriteLine("--> Getting Products....");

            var products = await _productRepository.GetProducts();
            return  Ok(_mapper.Map<IEnumerable<ProductReadDto>>(products));    
        
        }


        [HttpGet("{id:length(24)}", Name = "GetProductById")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ProductReadDto), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ProductReadDto>> GetProductById(string id)
        {
            var product = await _productRepository.GetProductById(id);

            if (product == null)
            {
                _logger.LogError($"Product with id: {id}, not found. ");
                return NotFound();
            }
            else
            {
                return Ok(_mapper.Map<ProductReadDto>(product));
            }
        }


        [Route("[action]/{categoryName}", Name = "GetProductByCategoryName")]
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductReadDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetProductByCategoryName(string categoryName)
        {
            var productsbyCategoryName = await _productRepository.GetProductByCategoryName(categoryName);

            return Ok(_mapper.Map<IEnumerable<ProductReadDto>>(productsbyCategoryName));
        }


        [HttpPost]
        [ProducesResponseType(typeof(ProductWriteDto), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ProductWriteDto>> CreateProduct([FromBody] ProductWriteDto product)
        {
            await _productRepository.CreateProduct(_mapper.Map<Product>(product));

            return CreatedAtRoute("GetProductById", new { id = product.Id }, product);
        }


        /*In this action, IActionResult instead of ActionResult since there no result returning only status call 200 will be returned*/
        [HttpPut]
        [ProducesResponseType(typeof(ProductWriteDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductWriteDto product)
        {
            return Ok(await _productRepository.UpdateProduct(_mapper.Map<Product>(product)));
        }



        [HttpDelete("{id:length(24)}", Name ="DeleteProduct")]
        [ProducesResponseType(typeof(ProductReadDto), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            return Ok(await _productRepository.DeleteProduct(id));
        }



    }
}
