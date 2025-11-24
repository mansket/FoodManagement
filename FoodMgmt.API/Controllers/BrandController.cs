using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FoodMgmt.Application.Interfaces;
using FoodMgmt.Domain.Entity;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {

        private readonly IBrandService _brandServices;

        public BrandController(IBrandService brandService)
        {
            _brandServices = brandService;
        }


        [HttpGet("GetAllBrands")]
        public IActionResult GetBrands()
        {
            return Ok(_brandServices.GetBrands());
        }

        [HttpPost]
        public IActionResult CreateBrand(Brand brand)
        {
            return Ok(_brandServices.Create(brand));
        }

        [HttpGet("GetById/{brandId}")]
        public IActionResult GetById(int brandId)
        {
            return Ok(_brandServices.GetById(brandId));
        }

        [HttpPut]
        public IActionResult UpdateBrand(Brand brand)
        {
            return Ok(_brandServices.Update(brand));
        }
    }
}
