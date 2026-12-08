using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public long UnitPrice { get; set; }
        public int Quantity { get; set; }
        public long LineTotal => UnitPrice * Quantity;
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime OrderTime { get; set; }
        public long Total { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }

    public class OrderCreateDto
    {
        [Required, StringLength(25)]
        public string Name { get; set; }

        [Required, StringLength(25)]
        public string Surname { get; set; }

        [Required, StringLength(35)]
        public string Address { get; set; }

        [Required, StringLength(20)]
        public string Phone { get; set; }

        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; }

        [Required, MinLength(1)]
        public List<OrderItemCreateDto> Items { get; set; }
    }

    public class OrderQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
