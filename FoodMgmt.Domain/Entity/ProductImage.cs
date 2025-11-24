

using System.ComponentModel.DataAnnotations;

namespace FoodMgmt.Domain.Entity
{
    public class ProductImage
    {
        [Key]
        public int PImageId { get; set; }
        public int ProductId { get; set; }
        public string PImageName { get; set; }
        public string PImageDescription { get; set; }
        public Product Product { get; set; }
    }
}
