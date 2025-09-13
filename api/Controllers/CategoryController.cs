using api.Dto.Category;
using api.Infrastructure.Interfaces;
using api.Infrastructure.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repository;

        public CategoryController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetAllCategorys([FromQuery] CategoryQueryDto dto)
        {
            var data = _repository.GetAllCategory(dto);
            return Ok(data);
        }

        [HttpGet("{categoryId:int}")]
        public IActionResult GetCategory([FromRoute] int categoryId)
        {
            var data = _repository.GetCategory(categoryId);
            if(data == null)
            {
                return NotFound("Category not found");
            }
            return Ok(data);
        }

        [HttpPost("create-category")]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto dto)
        {
            _repository.CreateCategory(dto);
            return Created(); 
        }

        [HttpPatch("update-category")]
        public IActionResult UpdateCategory([FromBody] UpdateCategoryDto dto)
        {
            if(
                string.IsNullOrWhiteSpace(dto.Name) && 
                string.IsNullOrWhiteSpace(dto.Description) &&
                !dto.NumberOfProducts.HasValue
            )
            {
                return BadRequest("Atleast 1 property must have a value.");
            }

            var data = _repository.UpdateCategory(dto);
            
            if(!data) 
            {
                return NotFound("Category not found");
            }

            return Ok("Category updated successfully");
        }

        [HttpDelete("delete-category/{categoryId:int}")]
        public IActionResult DeleteCategory([FromRoute] int categoryId)
        {
            if(_repository.DeleteCategory(categoryId))
            {
                return Ok("Category deleted successfully");
            }
            return NotFound("Category does not exists");
        }
    }
}
