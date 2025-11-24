
namespace FoodMgmt.Domain.Entity
{
    public class Brand :BaseAuditEntity
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = null;
        public string DisokayName { get; set; } = null;
        public string Description { get; set; }
        //public ICollection<Product> Product { get; set; }

    }
}
