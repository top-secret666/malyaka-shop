using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.Api.Mapping;
using Shop.Api.Security;
using Shop.Data;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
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

        /// <summary>List orders (newest first). Requires X-Api-Key.</summary>
        [HttpGet]
        [ApiKey]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
        {
            var orders = await _db.Order
                .Include(o => o.orderDetails)
                    .ThenInclude(d => d.painter)
                .OrderByDescending(o => o.orderTime)
                .ToListAsync();

            return Ok(orders.Select(ApiMapper.ToDto));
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

            var order = new Order
            {
                name = dto.Name,
                surname = dto.Surname,
                adress = dto.Address,
                phone = dto.Phone,
                email = dto.Email,
                orderTime = DateTime.UtcNow,
                orderDetails = new List<OrderDetail>()
            };

            foreach (var item in dto.Items)
            {
                var product = products[item.ProductId];
                for (var i = 0; i < item.Quantity; i++)
                {
                    order.orderDetails.Add(new OrderDetail
                    {
                        PainterID = product.id,
                        price = product.price,
                        painter = product
                    });
                }
            }

            _db.Order.Add(order);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.id }, ApiMapper.ToDto(order));
        }
    }
}
