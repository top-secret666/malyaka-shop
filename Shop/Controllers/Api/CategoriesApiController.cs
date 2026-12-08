using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.Api.Mapping;
using Shop.Api.Security;
using Shop.Data;
using Shop.Data.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers.Api
{
    [ApiController]
    [Route("api/categories")]
    [EnableRateLimiting("api")]
    [Produces("application/json")]
    public class CategoriesApiController : ControllerBase
    {
        private readonly AppDBContent _db;

        public CategoriesApiController(AppDBContent db)
        {
            _db = db;
        }

        /// <summary>List all categories with product counts.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _db.Category
                .Select(c => new CategoryDto
                {
                    Id = c.id,
                    Name = c.categoryName,
                    Description = c.desc,
                    ProductsCount = _db.Painter.Count(p => p.categoryID == c.id)
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Ok(categories);
        }

        /// <summary>Get category by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _db.Category.FirstOrDefaultAsync(c => c.id == id);
            if (category == null)
                return NotFound(new { error = $"Category {id} not found." });

            var count = await _db.Painter.CountAsync(p => p.categoryID == id);
            return Ok(ApiMapper.ToDto(category, count));
        }

        /// <summary>Get products in a category.</summary>
        [HttpGet("{id:int}/products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(int id)
        {
            if (!await _db.Category.AnyAsync(c => c.id == id))
                return NotFound(new { error = $"Category {id} not found." });

            var products = await _db.Painter
                .Include(p => p.Category)
                .Where(p => p.categoryID == id)
                .OrderBy(p => p.name)
                .ToListAsync();

            return Ok(products.Select(ApiMapper.ToDto));
        }

        /// <summary>Create a category (requires X-Api-Key).</summary>
        [HttpPost]
        [ApiKey]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryCreateUpdateDto dto)
        {
            var entity = new Category
            {
                categoryName = dto.Name,
                desc = dto.Description
            };

            _db.Category.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.id }, ApiMapper.ToDto(entity));
        }

        /// <summary>Update a category (requires X-Api-Key).</summary>
        [HttpPut("{id:int}")]
        [ApiKey]
        public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryCreateUpdateDto dto)
        {
            var entity = await _db.Category.FindAsync(id);
            if (entity == null)
                return NotFound(new { error = $"Category {id} not found." });

            entity.categoryName = dto.Name;
            entity.desc = dto.Description;
            await _db.SaveChangesAsync();

            var count = await _db.Painter.CountAsync(p => p.categoryID == id);
            return Ok(ApiMapper.ToDto(entity, count));
        }
    }
}
