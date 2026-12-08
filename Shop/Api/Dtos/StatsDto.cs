using System.Collections.Generic;

namespace Shop.Api.Dtos
{
    public class StatsDto
    {
        public int ProductsTotal { get; set; }
        public int ProductsAvailable { get; set; }
        public int CategoriesTotal { get; set; }
        public int OrdersTotal { get; set; }
        public long OrdersRevenue { get; set; }
        public List<CategoryStatDto> ProductsByCategory { get; set; } = new List<CategoryStatDto>();
        public List<ProductDto> TopFavourites { get; set; } = new List<ProductDto>();
    }

    public class CategoryStatDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ProductsCount { get; set; }
    }
}
