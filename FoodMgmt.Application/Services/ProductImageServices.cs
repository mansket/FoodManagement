using FoodMgmt.Application.Interfaces;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodMgmt.Application.Services
{
    public class ProductImageServices : IProductImageServices
    {
        private readonly AppDBContext _appDBContext;

        public ProductImageServices(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        public List<ProductImage> GetProductImage()
        {
            var productImage = _appDBContext.ProductImage.Include(pi => pi.Product).ThenInclude(b => b.Brand).ToList();
            return productImage;
        }
    }
}
