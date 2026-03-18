using Microsoft.AspNetCore.Mvc;
using ProductMangement1.Model;
using ProductMangement1.Services;

namespace ProductMangement1.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : Controller
    {
        private readonly IService service;

        public ProductController(IService service)
        {
            this.service = service;
        }


        [HttpGet]
        public IActionResult GetAllProduct()
        {
            var product = service.GetAllProducts();
            return Ok(product);
        }
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id) {
            var product = service.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            service.AddProduct(product);
            return Ok(product);
        }

        [HttpPut]
        public IActionResult UpdateProduct(Product product)
        {
            service.UpdateProduct(product);
            return Ok(product);
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            service.DeleteProduct(id);
            return Ok();
        }

    }
}
