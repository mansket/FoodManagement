using FoodMgmt.Application.Interfaces;
using FoodMgmt.Domain.Entity;
using FoodMgmt.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace FoodMgmt.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDBContext _appDBContext;

        public ProductService(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        //public List<Product> GetProduct()
        //{
        //    var products = _appDBContext.Brand.ToList();
        //    return products;
        //}

        // Eager Loading using Include

        //public List<Product> GetProduct()
        //{
        //    var products = _appDBContext.Product.Include((p=>p.Brand)).ToList();
        //    return products;

        //}




        // Linq query to fetch products with brand details
        public List<Product> GetProduct()
        {
            var products = (from p in _appDBContext.Product
                            join b in _appDBContext.Brand
                            on p.BrandId equals b.BrandId
                            select new Product
                            {
                                ProductId = p.ProductId,
                                ProductName = p.ProductName,
                                ProductDescription = p.ProductDescription,
                                BrandId = b.BrandId,
                                Brand = b
                            }).ToList();

            return products;
        }

    }
}
