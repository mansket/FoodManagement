using FoodMgmt.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private IProductImageServices _productimage;
        public ProductImageController(IProductImageServices productimage)
        {
            _productimage = productimage;
        }

        [HttpGet("GellAllProductImage")]
        public IActionResult GetProductImage()
        {
            return Ok(_productimage.GetProductImage());
        }
    }
}
