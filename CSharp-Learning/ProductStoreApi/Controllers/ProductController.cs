using Microsoft.AspNetCore.Mvc;
using ProductStoreApi.Models;
using ProductStoreApi.Services;

namespace ProductStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _service.GetById(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            var created = _service.Add(product);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product product)
        {
            var updated = _service.Update(id, product);

            if (!updated)
                return NotFound();

            return Ok("Updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);

            if (!deleted)
                return NotFound();

            return Ok("Deleted successfully");
        }
    }
}