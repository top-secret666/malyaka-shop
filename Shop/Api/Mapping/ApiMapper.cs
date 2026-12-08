using Shop.Api.Dtos;
using Shop.Data.Models;
using System.Linq;

namespace Shop.Api.Mapping
{
    public static class ApiMapper
    {
        public static ProductDto ToDto(Painter p) => new ProductDto
        {
            Id = p.id,
            Name = p.name,
            ShortDescription = p.shortDesc,
            LongDescription = p.longDesc,
            ImageUrl = p.img,
            Price = p.price,
            IsFavourite = p.isFavourite,
            Available = p.available,
            CategoryId = p.categoryID,
            CategoryName = p.Category?.categoryName
        };

        public static CategoryDto ToDto(Category c, int productsCount = 0) => new CategoryDto
        {
            Id = c.id,
            Name = c.categoryName,
            Description = c.desc,
            ProductsCount = productsCount
        };

        public static OrderDto ToDto(Order o)
        {
            var items = (o.orderDetails ?? Enumerable.Empty<OrderDetail>())
                .Select(d => new OrderItemDto
                {
                    ProductId = d.PainterID,
                    ProductName = d.painter?.name,
                    UnitPrice = d.price,
                    Quantity = d.quantity < 1 ? 1 : d.quantity
                })
                .ToList();

            return new OrderDto
            {
                Id = o.id,
                Name = o.name,
                Surname = o.surname,
                Address = o.adress,
                Phone = o.phone,
                Email = o.email,
                OrderTime = o.orderTime,
                Total = items.Sum(i => i.LineTotal),
                Items = items
            };
        }
    }
}
