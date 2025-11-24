
using FoodMgmt.Domain.Entity;

namespace FoodMgmt.Application.Interfaces
{
    public interface IBrandService
    {

        //Task<List<Brand>> GetBrandAsync();
        List<Brand> GetBrands();
        int Create(Brand brand);
        public Brand GetById(int BrandId);
        int Update(Brand brandDto);



    }
}
