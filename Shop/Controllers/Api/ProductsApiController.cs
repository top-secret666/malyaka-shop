using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.Api.Mapping;
using Shop.Api.Security;
using Shop.Data;
using Shop.Data.Models;
using Shop.Data.Sqlite;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers.Api
{
    [ApiController]
    [Route("api/products")]
    [EnableRateLimiting("api")]
    [Produces("application/json")]
    public class ProductsApiController : ControllerBase
    {
        private readonly AppDBContent _db;

        public ProductsApiController(AppDBContent db)
        {
            _db = db;
        }

        /// <summary>List products with search, filters, sorting and pagination.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] ProductQuery query)
        {
            query.Page = query.Page < 1 ? 1 : query.Page;
            query.PageSize = query.PageSize is < 1 or > 50 ? 10 : query.PageSize;

            var q = _db.Painter.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim().ToLowerInvariant();
                if (_db.Database.IsSqlite())
                {
                    // DB-side unicode-aware lower via custom SQLite function lower_u.
                    q = q.Where(p =>
                        SqliteFunctions.LowerU(p.name).Contains(s) ||
                        (p.shortDesc != null && SqliteFunctions.LowerU(p.shortDesc).Contains(s)) ||
                        (p.longDesc != null && SqliteFunctions.LowerU(p.longDesc).Contains(s)));
                }
                else
                {
                    q = q.Where(p =>
                        p.name.ToLower().Contains(s) ||
                        (p.shortDesc != null && p.shortDesc.ToLower().Contains(s)) ||
                        (p.longDesc != null && p.longDesc.ToLower().Contains(s)));
                }
            }

            if (query.CategoryId.HasValue)
                q = q.Where(p => p.categoryID == query.CategoryId.Value);

            if (query.Available.HasValue)
                q = q.Where(p => p.available == query.Available.Value);

            if (query.Favourite.HasValue)
                q = q.Where(p => p.isFavourite == query.Favourite.Value);

            if (query.MinPrice.HasValue)
                q = q.Where(p => p.price >= query.MinPrice.Value);

            if (query.MaxPrice.HasValue)
                q = q.Where(p => p.price <= query.MaxPrice.Value);

            var sortBy = (query.SortBy ?? "name").ToLowerInvariant();
            var desc = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

            q = sortBy switch
            {
                "price" => desc ? q.OrderByDescending(p => p.price) : q.OrderBy(p => p.price),
                "id" => desc ? q.OrderByDescending(p => p.id) : q.OrderBy(p => p.id),
                _ => desc ? q.OrderByDescending(p => p.name) : q.OrderBy(p => p.name)
            };

            var total = await q.CountAsync();
            var items = await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return Ok(new PagedResult<ProductDto>
            {
                Items = items.Select(ApiMapper.ToDto).ToList(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling(total / (double)query.PageSize)
            });
        }

        /// <summary>Get a single product by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _db.Painter.Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.id == id);

            if (product == null)
                return NotFound(new { error = $"Product {id} not found." });

            return Ok(ApiMapper.ToDto(product));
        }

        /// <summary>Create a product (requires X-Api-Key).</summary>
        [HttpPost]
        [ApiKey]
        public async Task<ActionResult<ProductDto>> Create([FromBody] ProductCreateUpdateDto dto)
        {
            if (!await _db.Category.AnyAsync(c => c.id == dto.CategoryId))
                return BadRequest(new { error = $"Category {dto.CategoryId} does not exist." });

            var entity = new Painter
            {
                name = dto.Name,
                shortDesc = dto.ShortDescription,
                longDesc = dto.LongDescription,
                img = dto.ImageUrl,
                price = (ushort)dto.Price,
                isFavourite = dto.IsFavourite,
                available = dto.Available,
                categoryID = dto.CategoryId
            };

            _db.Painter.Add(entity);
            await _db.SaveChangesAsync();

            await _db.Entry(entity).Reference(p => p.Category).LoadAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.id }, ApiMapper.ToDto(entity));
        }

        /// <summary>Update a product (requires X-Api-Key).</summary>
        [HttpPut("{id:int}")]
        [ApiKey]
        public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] ProductCreateUpdateDto dto)
        {
            var entity = await _db.Painter.Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.id == id);

            if (entity == null)
                return NotFound(new { error = $"Product {id} not found." });

            if (!await _db.Category.AnyAsync(c => c.id == dto.CategoryId))
                return BadRequest(new { error = $"Category {dto.CategoryId} does not exist." });

            entity.name = dto.Name;
            entity.shortDesc = dto.ShortDescription;
            entity.longDesc = dto.LongDescription;
            entity.img = dto.ImageUrl;
            entity.price = (ushort)dto.Price;
            entity.isFavourite = dto.IsFavourite;
            entity.available = dto.Available;
            entity.categoryID = dto.CategoryId;

            await _db.SaveChangesAsync();
            await _db.Entry(entity).Reference(p => p.Category).LoadAsync();
            return Ok(ApiMapper.ToDto(entity));
        }

        /// <summary>Delete a product (requires X-Api-Key).</summary>
        [HttpDelete("{id:int}")]
        [ApiKey]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Painter.FindAsync(id);
            if (entity == null)
                return NotFound(new { error = $"Product {id} not found." });

            _db.Painter.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
