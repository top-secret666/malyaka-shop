using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.Api.Mapping;
using Shop.Api.Security;
using Shop.Data;
using Shop.Data.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers.Api
{
    [ApiController]
    [Route("api/orders")]
    [EnableRateLimiting("api")]
    [Produces("application/json")]
    public class OrdersApiController : ControllerBase
    {
        private readonly AppDBContent _db;

        public OrdersApiController(AppDBContent db)
        {
            _db = db;
        }

        /// <summary>List orders with pagination (newest first). Requires X-Api-Key.</summary>
        [HttpGet]
        [ApiKey]
        public async Task<ActionResult<PagedResult<OrderDto>>> GetAll([FromQuery] OrderQuery query)
        {
            query.Page = query.Page < 1 ? 1 : query.Page;
            query.PageSize = query.PageSize is < 1 or > 50 ? 10 : query.PageSize;

            var q = _db.Order
                .Include(o => o.orderDetails)
                    .ThenInclude(d => d.painter)
                .OrderByDescending(o => o.orderTime);

            var total = await q.CountAsync();
            var orders = await q
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return Ok(new PagedResult<OrderDto>
            {
                Items = orders.Select(ApiMapper.ToDto).ToList(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling(total / (double)query.PageSize)
            });
        }

        /// <summary>Get order by id with line items. Requires X-Api-Key.</summary>
        [HttpGet("{id:int}")]
        [ApiKey]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _db.Order
                .Include(o => o.orderDetails)
                    .ThenInclude(d => d.painter)
                .FirstOrDefaultAsync(o => o.id == id);

            if (order == null)
                return NotFound(new { error = $"Order {id} not found." });

            return Ok(ApiMapper.ToDto(order));
        }

        /// <summary>Create an order with product lines (requires X-Api-Key).</summary>
        [HttpPost]
        [ApiKey]
        public async Task<ActionResult<OrderDto>> Create([FromBody] OrderCreateDto dto)
        {
            var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _db.Painter
                .Where(p => productIds.Contains(p.id))
                .ToDictionaryAsync(p => p.id);

            if (products.Count != productIds.Count)
            {
                var missing = productIds.Where(id => !products.ContainsKey(id));
                return BadRequest(new { error = "Some products were not found.", missingProductIds = missing });
            }

            var unavailable = products.Values.Where(p => !p.available).Select(p => p.id).ToList();
            if (unavailable.Count > 0)
                return BadRequest(new { error = "Some products are unavailable.", unavailableProductIds = unavailable });

            // Merge duplicate product lines from the request into one row each.
            var lines = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var order = new Order
            {
                name = dto.Name,
                surname = dto.Surname,
                adress = dto.Address,
                phone = dto.Phone,
                email = dto.Email,
                orderTime = DateTime.UtcNow,
                orderDetails = lines.Select(line =>
                {
                    var product = products[line.ProductId];
                    return new OrderDetail
                    {
                        PainterID = product.id,
                        price = product.price,
                        quantity = line.Quantity,
                        painter = product
                    };
                }).ToList()
            };

            _db.Order.Add(order);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.id }, ApiMapper.ToDto(order));
        }
    }
}
