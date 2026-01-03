using System.ComponentModel.DataAnnotations.Schema;
using Sixteen_Clothing.Models.Base;

namespace Sixteen_Clothing.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public string Description { get; set; }

        [NotMapped]
        public IFormFile Photo { get; set; }
    }
}
