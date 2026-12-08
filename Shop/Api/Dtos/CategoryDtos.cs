using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProductsCount { get; set; }
    }

    public class CategoryCreateUpdateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}
