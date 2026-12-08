using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.Api.Mapping;
using Shop.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers.Api
{
    [ApiController]
    [Route("api/stats")]
    [EnableRateLimiting("api")]
    [Produces("application/json")]
    public class StatsApiController : ControllerBase
    {
        private readonly AppDBContent _db;

        public StatsApiController(AppDBContent db)
        {
            _db = db;
        }

        /// <summary>Shop analytics: counts, revenue and favourites.</summary>
        [HttpGet]
        public async Task<ActionResult<StatsDto>> Get()
        {
            var productsTotal = await _db.Painter.CountAsync();
            var productsAvailable = await _db.Painter.CountAsync(p => p.available);
            var categoriesTotal = await _db.Category.CountAsync();
            var ordersTotal = await _db.Order.CountAsync();
            var revenue = await _db.OrderDetail.SumAsync(d => (long?)(d.price * d.quantity)) ?? 0;

            var byCategory = await _db.Category
                .Select(c => new CategoryStatDto
                {
                    CategoryId = c.id,
                    CategoryName = c.categoryName,
                    ProductsCount = _db.Painter.Count(p => p.categoryID == c.id)
                })
                .OrderByDescending(c => c.ProductsCount)
                .ToListAsync();

            var favourites = await _db.Painter
                .Include(p => p.Category)
                .Where(p => p.isFavourite)
                .OrderByDescending(p => p.price)
                .Take(5)
                .ToListAsync();

            return Ok(new StatsDto
            {
                ProductsTotal = productsTotal,
                ProductsAvailable = productsAvailable,
                CategoriesTotal = categoriesTotal,
                OrdersTotal = ordersTotal,
                OrdersRevenue = revenue,
                ProductsByCategory = byCategory,
                TopFavourites = favourites.Select(ApiMapper.ToDto).ToList()
            });
        }
    }
}
