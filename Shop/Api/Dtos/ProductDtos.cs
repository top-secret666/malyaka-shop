using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public string ImageUrl { get; set; }
        public int Price { get; set; }
        public bool IsFavourite { get; set; }
        public bool Available { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class ProductCreateUpdateDto
    {
        [Required, StringLength(120)]
        public string Name { get; set; }

        [StringLength(250)]
        public string ShortDescription { get; set; }

        [StringLength(2000)]
        public string LongDescription { get; set; }

        [StringLength(300)]
        public string ImageUrl { get; set; }

        [Range(0, 100000)]
        public int Price { get; set; }

        public bool IsFavourite { get; set; }
        public bool Available { get; set; } = true;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }

    public class ProductQuery
    {
        public string Search { get; set; }
        public int? CategoryId { get; set; }
        public bool? Available { get; set; }
        public bool? Favourite { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        /// <summary>name | price | id</summary>
        public string SortBy { get; set; } = "name";
        /// <summary>asc | desc</summary>
        public string SortDir { get; set; } = "asc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
