using api.Dto.Products;
using api.Infrastructure.Interfaces;
using api.Infrastructure.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAllProducts([FromQuery] ProductQueryDto dto)
        {
            var data = _repository.GetAllProducts(dto);
            return Ok(data);
        }

        [HttpGet("{productId:int}")]
        public IActionResult GetProduct([FromRoute] int productId)
        {
            var data = _repository.GetProduct(productId);
            if(data == null)
            {
                return NotFound("Product not found");
            }
            return Ok(data);
        }

        [HttpPost("create-product")]
        public IActionResult CreateProduct([FromBody] CreateProductDto dto)
        {
            _repository.CreateProduct(dto);
            return Created(); 
        }

        [HttpPatch("update-product")]
        public IActionResult UpdateProduct([FromBody] UpdateProductDto dto)
        {
            if(
                string.IsNullOrWhiteSpace(dto.Name) && 
                string.IsNullOrWhiteSpace(dto.Description) &&
                string.IsNullOrWhiteSpace(dto.Image) &&
                !dto.Price.HasValue &&
                !dto.Quantity.HasValue &&
                !dto.CategoryId.HasValue
            )
            {
                return BadRequest("Atleast 1 property must have a value.");
            }
            
            var data = _repository.UpdateProduct(dto);

            if(!data) 
            {
                return NotFound("Product not found");
            }

            return Ok("Product updated successfully");
        }

        [HttpDelete("delete-product/{productId:int}")]
        public IActionResult DeleteProduct([FromRoute] int productId)
        {
            if(_repository.DeleteProduct(productId))
            {
                return Ok("Product deleted successfully");
            }
            return NotFound("Product does not exists");
        }
    }
}
